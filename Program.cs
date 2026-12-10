using System;
using System.Collections.Generic;
using System.Linq;

namespace ducksidemenu;

public static class BuildInfo
{
    public const string Version = "qfjg-a0e56c";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// xtcq-b70b
