namespace Website;

using System.Collections.Generic;

public static class GlobalPageConfig
{
    public static readonly IDictionary<string, float> PageOrders = new Dictionary<string, float>()
    {
        ["games"] = -1000,
        ["game-development-platform"] = 1000,
        ["landing"] = float.MaxValue,
    };

    public static readonly IDictionary<string, string> FolderTitles = new Dictionary<
        string,
        string
    >()
    {
        ["landing"] = "Apps",
    };

    public static readonly ISet<string> ExpandedFolders = new HashSet<string>() { "landing" };

    public static readonly string GameDevelopmentPlatformLink =
        "https://cloud-sandbox.sandbox.ehzgames.studio/";
}
