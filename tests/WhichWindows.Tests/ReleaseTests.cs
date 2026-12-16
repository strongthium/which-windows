namespace Strongthium.WhichWindows.Tests;

/// <summary>Build numbers, and the releases people know them by.</summary>
public sealed class ReleaseTests
{
    private static string Name(int build, string edition = "Professional", string type = "Client") => Releases.Identify(new WimImage
    {
        Version = new Version(10, 0, build, 1),
        EditionId = edition,
        InstallationType = type,
    }).Name;

    [Theory]
    [InlineData(22000, "Windows 11, version 21H2")]
    [InlineData(22621, "Windows 11, version 22H2")]
    [InlineData(22631, "Windows 11, version 23H2")]
    [InlineData(26100, "Windows 11, version 24H2")]
    [InlineData(26200, "Windows 11, version 25H2")]
    [InlineData(28000, "Windows 11, version 26H1")]
    [InlineData(10240, "Windows 10, version 1507")]
    [InlineData(17763, "Windows 10, version 1809")]
    [InlineData(19041, "Windows 10, version 2004")]
    [InlineData(19045, "Windows 10, version 22H2")]
    [InlineData(27950, "Windows 11 Insider Preview build 27950")]
    public void Windows_10_and_11(int build, string name) => Assert.Equal(name, Name(build));

    [Theory]
    [InlineData(19044, "EnterpriseS", "Windows 10 Enterprise LTSC 2021")]
    [InlineData(19044, "IoTEnterpriseS", "Windows 10 IoT Enterprise LTSC 2021")]
    [InlineData(26100, "EnterpriseS", "Windows 11 Enterprise LTSC 2024")]
    [InlineData(17763, "EnterpriseS", "Windows 10 Enterprise LTSC 2019")]
    public void Long_term_editions_go_by_year(int build, string edition, string name) => Assert.Equal(name, Name(build, edition));

    [Theory]
    [InlineData(14393, "Windows Server 2016")]
    [InlineData(17763, "Windows Server 2019")]
    [InlineData(20348, "Windows Server 2022")]
    [InlineData(26100, "Windows Server 2025")]
    [InlineData(25398, "Windows Server, version 23H2")]
    public void Windows_Server(int build, string name) => Assert.Equal(name, Name(build, "ServerStandard", "Server Core"));

    [Theory]
    [InlineData(7601, "Windows 7 SP1")]
    [InlineData(9600, "Windows 8.1")]
    public void Older_windows(int build, string name) => Assert.Equal(name, Name(build));

    [Fact]
    public void The_date_a_version_came_out()
    {
        var release = Releases.Identify(new WimImage { Version = new Version(10, 0, 26100, 4349), EditionId = "Core", InstallationType = "Client" });
        Assert.Equal(new DateOnly(2024, 10, 1), release.Released);
    }

    [Fact]
    public void The_build_lab_gives_the_branch_and_when_it_was_compiled()
    {
        var lab = Report.BuildLab(new Dictionary<string, string> { ["BuildLabEx"] = "22621.1.amd64fre.ni_release.220506-1250" });
        Assert.Equal("ni_release", lab!.Value.Branch);
        Assert.Equal(new DateTime(2022, 5, 6, 12, 50, 0), lab.Value.Compiled);
    }
}
