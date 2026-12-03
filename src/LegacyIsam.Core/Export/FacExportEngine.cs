using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Decoding;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Files;
using Microsoft.Extensions.Logging;

namespace LegacyIsam.Core.Export;

public sealed class FacExportEngine
{
    private readonly ILogger<FacExportEngine>? _logger;

    public FacExportEngine(ILogger<FacExportEngine>? logger = null)
    {
        _logger = logger;
    }

    public IEnumerable<DecodedRecord> ReadFile(
        string facPath,
        TableDefinition table,
        string? period,
        DateOnly? periodDate,
        LegacyIsamSettings settings,
        FacScanStatistics stats,
        List<RejectEntry> rejects,
        CancellationToken cancellationToken)
    {
        var decodeOptions = new DecodeOptions
        {
            EncodingCodePage = settings.Origen.Encoding,
            ExcludeFillers = settings.Filtro.ExcluirFillers,
            Tipo1ComoTexto = settings.Opciones.Tipo1ComoTexto,
            Estricto = settings.Opciones.Estricto
        };
        var fieldDecoder = new FieldDecoder(decodeOptions);
        var recordDecoder = new RecordDecoder(fieldDecoder, new VariantSelector(fieldDecoder, _logger != null ? null : null), decodeOptions);

        using var stream = LegacySourceStream.OpenRead(facPath, settings.Origen.CopiarATemp, cancellationToken);
        var fileName = Path.GetFileName(facPath);
        var indexed = new IndexedFacReader();

        if (table.Organization == FileOrganization.IndexedMicroFocus)
        {
            if (!indexed.IsIndexedFile(stream))
            {
                rejects.Add(new RejectEntry(fileName, 0, "No es archivo indexado MF", ""));
                yield break;
            }

            var header = indexed.ReadHeader(stream);
            if (header.MaxRecordLength < (uint)table.MaxVariantLength)
            {
                _logger?.LogWarning("maxlen del archivo ({Max}) < layout diccionario ({Layout}) en {File}", header.MaxRecordLength, table.MaxVariantLength, fileName);
            }

            foreach (var physical in indexed.EnumerateRecords(stream, header, stats))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!physical.IsExportable)
                {
                    continue;
                }

                var (decoded, reason) = recordDecoder.Decode(table, physical, fileName, period, periodDate);
                if (decoded == null)
                {
                    rejects.Add(new RejectEntry(fileName, physical.Offset, reason ?? "rechazo", Convert.ToHexString(physical.Payload)));
                    continue;
                }

                yield return decoded;
            }
        }
        else
        {
            var layoutLen = table.Variants.Max(v => v.RecordLength);
            stream.Position = 0;
            var seq = new SequentialFacReader();
            IEnumerable<PhysicalRecord> physicalRecords;
            try
            {
                physicalRecords = seq.EnumerateRecords(stream, layoutLen, validateCrlf: settings.Opciones.Estricto, stats).ToList();
            }
            catch (InvalidDataException ex)
            {
                rejects.Add(new RejectEntry(fileName, 0, ex.Message, ""));
                yield break;
            }

            foreach (var physical in physicalRecords)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!physical.IsExportable)
                {
                    continue;
                }

                var (decoded, reason) = recordDecoder.Decode(table, physical, fileName, period, periodDate);
                if (decoded == null)
                {
                    rejects.Add(new RejectEntry(fileName, physical.Offset, reason ?? "rechazo", Convert.ToHexString(physical.Payload)));
                    continue;
                }

                yield return decoded;
            }
        }
    }
}

public sealed record RejectEntry(string Archivo, long Offset, string Motivo, string Hex);