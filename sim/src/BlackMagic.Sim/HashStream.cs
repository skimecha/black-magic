namespace BlackMagic.Sim;

/// <summary>Utilities for per-tick hash logs: the "tick&lt;TAB&gt;hash" format and divergence reporting.</summary>
public static class HashStream
{
    /// <summary>
    /// Index of the first differing entry, or -1 if the streams are identical.
    /// A length mismatch counts as a divergence at the shorter stream's length.
    /// </summary>
    public static int FirstDivergence(IReadOnlyList<string> a, IReadOnlyList<string> b)
    {
        var shared = System.Math.Min(a.Count, b.Count);
        for (var i = 0; i < shared; i++)
            if (!string.Equals(a[i], b[i], StringComparison.Ordinal))
                return i;
        return a.Count == b.Count ? -1 : shared;
    }

    /// <summary>Format one hash-log line. Line index == tick number.</summary>
    public static string FormatLine(long tick, string hashHex) => $"{tick}\t{hashHex}";

    /// <summary>Parse a hash log written with <see cref="FormatLine"/> back to the bare hash stream.</summary>
    public static IReadOnlyList<string> ReadLog(IEnumerable<string> lines)
    {
        var hashes = new List<string>();
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var tab = line.IndexOf('\t');
            hashes.Add(tab >= 0 ? line[(tab + 1)..] : line);
        }
        return hashes;
    }
}
