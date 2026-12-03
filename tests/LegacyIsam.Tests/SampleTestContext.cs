using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Decoding;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Export;
using LegacyIsam.Core.Files;

namespace LegacyIsam.Tests;

internal static class SampleTestContext
{
    public static string SamplesDir => Path.Combine(AppContext.BaseDirectory, "Samples");

    public static bool HasSamples => Directory.Exists(SamplesDir) && File.Exists(Path.Combine(SamplesDir, "zdtabla.dat"));

    public static LegacyIsamSettings DefaultSettings { get; } = new()
    {
        Origen = { Encoding = 850 }
    };

    public static LegacyDictionary LoadDictionary() => new DictionaryLoader().Load(SamplesDir);

    public static IReadOnlyList<DecodedRecord> ReadFac(
        LegacyDictionary dict,
        string tableName,
        string facFileName,
        string? period = null,
        DateOnly? periodDate = null)
    {
        var table = dict.TablesByName[tableName];
        var stats = new FacScanStatistics();
        var rejects = new List<RejectEntry>();
        var path = Path.Combine(SamplesDir, facFileName);
        var engine = new FacExportEngine();
        return engine.ReadFile(path, table, period, periodDate, DefaultSettings, stats, rejects, CancellationToken.None).ToList();
    }
}