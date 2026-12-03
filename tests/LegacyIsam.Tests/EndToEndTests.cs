using FluentAssertions;
using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Export;
using LegacyIsam.Core.Files;

namespace LegacyIsam.Tests;

public class EndToEndTests
{
    private static string SamplesDir => Path.Combine(AppContext.BaseDirectory, "Samples");

    [Fact]
    public void Activ_OneNormalRecord()
    {
        if (!Directory.Exists(SamplesDir))
        {
            return;
        }

        var fac = Path.Combine(SamplesDir, "activ.fac");
        using var stream = LegacySourceStream.OpenRead(fac, copyToTemp: false);
        var reader = new IndexedFacReader();
        var header = reader.ReadHeader(stream);
        var exportable = reader.EnumerateRecords(stream, header).Where(r => r.IsExportable).ToList();
        exportable.Should().HaveCount(1);
        exportable[0].Offset.Should().Be(0xA8);
    }

    [Fact]
    public void Ac1h0126_NormalRecordCount()
    {
        if (!Directory.Exists(SamplesDir))
        {
            return;
        }

        var fac = Path.Combine(SamplesDir, "ac1h0126.fac");
        using var stream = LegacySourceStream.OpenRead(fac, copyToTemp: false);
        var reader = new IndexedFacReader();
        var header = reader.ReadHeader(stream);
        var stats = new FacScanStatistics();
        var exportable = reader.EnumerateRecords(stream, header, stats).Where(r => r.IsExportable).ToList();
        exportable.Should().HaveCount(128);
        stats.System.Should().Be(128);
    }

    [Fact]
    public void Ac1d0126_SequentialCounts()
    {
        if (!Directory.Exists(SamplesDir))
        {
            return;
        }

        var dict = new DictionaryLoader().Load(SamplesDir);
        var table = dict.TablesByName["AC1D####"];
        var layoutLen = table.Variants.Max(v => v.RecordLength);
        var fac = Path.Combine(SamplesDir, "ac1d0126.fac");
        using var stream = LegacySourceStream.OpenRead(fac, copyToTemp: false);
        var seq = new SequentialFacReader();
        var stats = new FacScanStatistics();
        var records = seq.EnumerateRecords(stream, layoutLen, validateCrlf: false, stats).ToList();
        records.Count(r => r.IsExportable).Should().Be(573);
        stats.System.Should().Be(1);
    }

    [Fact]
    public void ReadOnly_DoesNotChangeMtime()
    {
        if (!Directory.Exists(SamplesDir))
        {
            return;
        }

        var fac = Path.Combine(SamplesDir, "activ.fac");
        var before = File.GetLastWriteTimeUtc(fac);
        using (var stream = LegacySourceStream.OpenRead(fac, copyToTemp: false))
        {
            stream.Read(new byte[16], 0, 16);
        }

        File.SetAttributes(fac, FileAttributes.ReadOnly);
        try
        {
            using var stream2 = LegacySourceStream.OpenRead(fac, copyToTemp: false);
            stream2.Read(new byte[128], 0, 128);
            File.GetLastWriteTimeUtc(fac).Should().Be(before);
        }
        finally
        {
            File.SetAttributes(fac, FileAttributes.Normal);
        }
    }
}