using System.Xml.Linq;
using Folderite.Targets.ThirdParty;

namespace Folderite.Tests;

public sealed class DopusAdapterTests
{
    // Two dual-pane listers with the same background tabs on the right, as a saved layout gives them.
    // Only the tab in front on each side has active_tab.
    private const string Listers = """
        <?xml version="1.0"?>
        <results command="paths" result="1">
            <path active_lister="1" active_tab="1" lister="0x100" side="1" tab="0x101" tab_state="1">C:\Work\Reports</path>
            <path active_lister="1" lister="0x100" side="2" tab="0x102">C:\Projects</path>
            <path active_lister="1" active_tab="2" lister="0x100" side="2" tab="0x103" tab_state="2">C:\Temp</path>
            <path active_lister="0" active_tab="1" lister="0x200" side="1" tab="0x201" tab_state="1">C:\Work\Specs</path>
            <path active_lister="0" lister="0x200" side="2" tab="0x202">C:\Projects</path>
            <path active_lister="0" active_tab="2" lister="0x200" side="2" tab="0x203" tab_state="2">c:\temp</path>
        </results>
        """;

    [Fact]
    public void ParsePaths_ReadsEveryTab()
    {
        var entries = DopusAdapter.ParsePaths(XDocument.Parse(Listers));

        Assert.Equal(6, entries.Count);
        Assert.Equal(new DopusAdapter.PathEntry(@"C:\Temp", 0x100, 0x103, 2, 2, true, true), entries[2]);
        Assert.False(entries[1].ActiveTab);
    }

    [Fact]
    public void FrontTabPaths_LeavesOutBackgroundTabsAndDuplicates()
    {
        var entries = DopusAdapter.ParsePaths(XDocument.Parse(Listers));

        Assert.Equal(new[] { @"C:\Work\Reports", @"C:\Temp", @"C:\Work\Specs" }, DopusAdapter.FrontTabPaths(entries));
    }
}
