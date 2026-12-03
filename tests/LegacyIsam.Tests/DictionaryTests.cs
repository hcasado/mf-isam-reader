using FluentAssertions;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Tests;

public class DictionaryTests
{
    private static string SamplesDir => Path.Combine(AppContext.BaseDirectory, "Samples");

    [Fact]
    public void LoadDictionary_FromSamples_Ac1hV2Length255()
    {
        if (!Directory.Exists(SamplesDir))
        {
            return;
        }

        var loader = new DictionaryLoader();
        var dict = loader.Load(SamplesDir);
        var ac1h = dict.TablesByName["AC1H####"];
        var v2 = ac1h.Variants.First(v => v.Variant == 2);
        v2.RecordLength.Should().Be(255);
    }

    [Fact]
    public void LoadDictionary_ActivTable_Exists()
    {
        if (!Directory.Exists(SamplesDir))
        {
            return;
        }

        var dict = new DictionaryLoader().Load(SamplesDir);
        dict.TablesByName.Should().ContainKey("ACTIV");
        dict.TablesByName["ACTIV"].Variants[0].RecordLength.Should().Be(36);
    }
}