using BlackMagic.Sim;

// Determinism harness CLI (issue #4).
//
//   run [--seed S] [--ticks N] [--out FILE]   run the canonical scenario, emit "tick<TAB>hash" per tick
//   compare FILE1 FILE2                       compare two hash logs; exit 0 if identical,
//                                             exit 1 and report the first differing tick otherwise

return args switch
{
    ["run", .. var rest] => Run(rest),
    ["compare", var a, var b] => Compare(a, b),
    _ => Usage(),
};

static int Run(string[] options)
{
    ulong seed = 42;
    long ticks = 600;
    string? outPath = null;

    for (var i = 0; i < options.Length - 1; i += 2)
    {
        switch (options[i])
        {
            case "--seed": seed = ulong.Parse(options[i + 1]); break;
            case "--ticks": ticks = long.Parse(options[i + 1]); break;
            case "--out": outPath = options[i + 1]; break;
            default: return Usage();
        }
    }

    var hashes = DeterminismHarness.Run(seed, ticks);
    var lines = new string[hashes.Count];
    for (var t = 0; t < hashes.Count; t++)
        lines[t] = HashStream.FormatLine(t, hashes[t]);

    if (outPath is not null)
    {
        File.WriteAllLines(outPath, lines);
        Console.WriteLine($"seed={seed} ticks={ticks} -> {outPath} ({lines.Length} hashes)");
    }
    else
    {
        foreach (var line in lines)
            Console.WriteLine(line);
    }
    return 0;
}

static int Compare(string pathA, string pathB)
{
    var a = HashStream.ReadLog(File.ReadAllLines(pathA));
    var b = HashStream.ReadLog(File.ReadAllLines(pathB));
    var divergence = HashStream.FirstDivergence(a, b);

    if (divergence == -1)
    {
        Console.WriteLine($"IDENTICAL: {a.Count} ticks, hash streams match exactly.");
        return 0;
    }

    Console.WriteLine($"DIVERGED at tick {divergence}:");
    Console.WriteLine($"  {pathA}: {(divergence < a.Count ? a[divergence] : "<missing>")}");
    Console.WriteLine($"  {pathB}: {(divergence < b.Count ? b[divergence] : "<missing>")}");
    return 1;
}

static int Usage()
{
    Console.Error.WriteLine("usage: harness run [--seed S] [--ticks N] [--out FILE]");
    Console.Error.WriteLine("       harness compare FILE1 FILE2");
    return 2;
}
