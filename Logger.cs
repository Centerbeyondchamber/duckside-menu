using System;
using System.Collections.Generic;
using System.Linq;

namespace ducksidemenu;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "qfjg-a0e56c";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// b5j3-174d
