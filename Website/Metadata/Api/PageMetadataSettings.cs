namespace Website.Metadata.Api;

using System.Collections.Generic;
using System.Reflection;

public class PageMetadataSettings
{
    public IEnumerable<Assembly> PageAssemblyList { get; }
    public IDictionary<string, float> FolderOrders { get; }
    public IDictionary<string, string> FolderTitles { get; }
    public ISet<string> ExpandedFolders { get; }

    public PageMetadataSettings(IEnumerable<Assembly> pageAssemblyList)
    {
        PageAssemblyList = pageAssemblyList;
        FolderOrders = GlobalPageConfig.PageOrders;
        FolderTitles = GlobalPageConfig.FolderTitles;
        ExpandedFolders = GlobalPageConfig.ExpandedFolders;
    }
}
