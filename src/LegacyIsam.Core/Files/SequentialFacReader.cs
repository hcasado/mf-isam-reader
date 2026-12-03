using Microsoft.Extensions.Logging;

namespace LegacyIsam.Core.Files;

public sealed class SequentialFacReader
{
    private readonly ILogger<SequentialFacReader>? _logger;

    public SequentialFacReader(ILogger<SequentialFacReader>? logger = null)
    {
        _logger = logger;
    }

    public IEnumerable<PhysicalRecord> EnumerateRecords(Stream stream, int recordDataLength, bool validateCrlf, FacScanStatistics? stats = null)
    {
        stats ??= new FacScanStatistics();
        var step = recordDataLength + 2;
        var buffer = new byte[step];
        var recordIndex = 0;

        while (stream.Position + step <= stream.Length)
        {
            var offset = stream.Position;
            var read = stream.Read(buffer, 0, step);
            if (read < step)
            {
                yield break;
            }

            recordIndex++;
            if (validateCrlf && (buffer[recordDataLength] != 0x0D || buffer[recordDataLength + 1] != 0x0A))
            {
                _logger?.LogError("CRLF inválido en offset {Offset} registro #{Index}", offset, recordIndex);
                throw new InvalidDataException($"CRLF inválido en offset {offset}.");
            }

            var payload = buffer.AsSpan(0, recordDataLength).ToArray();
            if (recordIndex == 1)
            {
                stats.System++;
                yield return new PhysicalRecord(offset, state: 3, payload, isExportable: false);
                continue;
            }

            stats.Normal++;
            yield return new PhysicalRecord(offset, state: 4, payload, isExportable: true);
        }
    }
}