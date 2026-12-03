using System.Text.RegularExpressions;

namespace LegacyIsam.Core.Dictionary;

public static class FileNameMatcher
{
    private static readonly Dictionary<string, Regex> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static bool Matches(string pattern, string physicalName)
    {
        var regex = GetRegex(pattern);
        return regex.IsMatch(physicalName);
    }

    public static (string? period, DateOnly? periodDate) ExtractPeriod(string pattern, string physicalName)
    {
        if (!Matches(pattern, physicalName))
        {
            return (null, null);
        }

        var regex = GetRegex(pattern);
        var m = regex.Match(physicalName);
        if (!m.Success)
        {
            return (null, null);
        }

        var digits = new string(physicalName.Where(char.IsDigit).ToArray());
        var hashCount = pattern.Count(c => c == '#');
        if (hashCount == 0 || digits.Length < hashCount)
        {
            return (null, null);
        }

        var period = digits[^Math.Min(hashCount, digits.Length)..];
        if (period.Length == 4 && int.TryParse(period.AsSpan(0, 2), out var mm) && int.TryParse(period.AsSpan(2, 2), out var yy))
        {
            var year = yy >= 50 ? 1900 + yy : 2000 + yy;
            if (mm is >= 1 and <= 12)
            {
                return (period, new DateOnly(year, mm, 1));
            }
        }

        return (period, null);
    }

    private static Regex GetRegex(string pattern)
    {
        lock (Cache)
        {
            if (Cache.TryGetValue(pattern, out var cached))
            {
                return cached;
            }

            var sb = new System.Text.StringBuilder("^");
            foreach (var ch in pattern.ToLowerInvariant())
            {
                if (ch == '#')
                {
                    sb.Append("\\d");
                }
                else
                {
                    sb.Append(Regex.Escape(ch.ToString()));
                }
            }

            sb.Append('$');
            var regex = new Regex(sb.ToString(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            Cache[pattern] = regex;
            return regex;
        }
    }
}