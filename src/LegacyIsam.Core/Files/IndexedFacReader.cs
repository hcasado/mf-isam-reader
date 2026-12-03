using Microsoft.Extensions.Logging;

namespace LegacyIsam.Core.Files;

public sealed class IndexedFacReader
{
    private readonly ILogger<IndexedFacReader>? _logger;

    public IndexedFacReader(ILogger<IndexedFacReader>? logger = null)
    {
        _logger = logger;
    }

    public bool IsIndexedFile(Stream stream)
    {
        Span<byte> magic = stackalloc byte[2];
        stream.Position = 0;
        if (stream.Read(magic) < 2)
        {
            return false;
        }

        stream.Position = 0;
        return RecordHeaderParser.IsIndexedMagic(magic);
    }

    public FacIndexedHeader ReadHeader(Stream stream)
    {
        stream.Position = 0;
        var headerBuf = new byte[128];
        var read = stream.Read(headerBuf, 0, headerBuf.Length);
        if (read < 128 || !RecordHeaderParser.IsIndexedMagic(headerBuf))
        {
            throw new InvalidDataException("No es un archivo indexado MF (se esperaba 30 7E).");
        }

        var parsed = RecordHeaderParser.Parse(headerBuf.AsSpan(0, 2), declaredMaxRecordLength: 4095);
        var fileHeader = FacIndexedHeader.TryReadFromBuffer(headerBuf.AsSpan(0, read))
            ?? throw new InvalidDataException("Cabecera indexada inválida.");
        return fileHeader;
    }

  public IEnumerable<PhysicalRecord> EnumerateRecords(Stream stream, FacIndexedHeader fileHeader, FacScanStatistics? stats = null)
    {
        stats ??= new FacScanStatistics();
        stream.Position = 0x80;
        var maxLen = (int)fileHeader.MaxRecordLength;
        var headerScratch = maxLen >= 4096 ? new byte[4] : new byte[2];
        var payloadScratch = new byte[maxLen];

        while (stream.Position < stream.Length)
        {
            var offset = stream.Position;
            if (stream.Read(headerScratch, 0, headerScratch.Length) < headerScratch.Length)
            {
                yield break;
            }

            var header = RecordHeaderParser.Parse(headerScratch, maxLen);
            if (header.IsFreeSlot)
            {
                stats.FreeSlots++;
                stream.Position = offset + 4;
                continue;
            }

            var state = header.State;
            var length = header.Length;
            if (length < 0)
            {
                yield break;
            }

            if (length > payloadScratch.Length)
            {
                if (length > 1024 * 1024)
                {
                    _logger?.LogWarning("Registro en {Offset} demasiado grande ({Length})", offset, length);
                    yield break;
                }

                payloadScratch = new byte[length];
            }

            if (length > 0)
            {
                var got = stream.Read(payloadScratch, 0, length);
                if (got < length)
                {
                    yield break;
                }
            }

            var next = RecordHeaderParser.AlignNextOffset(offset, header.HeaderSize, length);
            stream.Position = next;

            switch (state)
            {
                case 3:
                    stats.Filler++;
                    continue;
                case 2:
                    stats.Deleted++;
                    continue;
                case 1:
                    stats.System++;
                    continue;
                case 6:
                case 7:
                case 8:
                    stats.PointerLike++;
                    _logger?.LogDebug("Registro puntero/ref estado {State} en {Offset}", state, offset);
                    continue;
                case 5:
                    stats.Reduced++;
                    _logger?.LogInformation("Registro reducido (estado 5) en {Offset}", offset);
                    break;
                case 4:
                    stats.Normal++;
                    break;
                default:
                    _logger?.LogWarning("Estado de registro desconocido {State} en {Offset}", state, offset);
                    continue;
            }

            var payload = length == 0 ? Array.Empty<byte>() : payloadScratch.AsSpan(0, length).ToArray();
            var exportable = state is 4 or 5;
            yield return new PhysicalRecord(offset, state, payload, exportable);
        }
    }
}