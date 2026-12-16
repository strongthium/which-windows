namespace Strongthium.WhichWindows;

/// <summary>A Windows release, as people know it: Windows 11, version 24H2.</summary>
public sealed record WindowsRelease(string Product, string? Version, DateOnly? Released = null)
{
    /// <summary>"Windows 11, version 24H2", "Windows Server 2022", "Windows 10 Enterprise LTSC 2021".</summary>
    public string Name => Version is null ? Product : $"{Product}, version {Version}";
}

/// <summary>
/// Which release a build number is. Every release of Windows has its own build number (26100 is 24H2), and the number
/// after it, the revision, is how far it's been updated (26100.4349). The dates are when each version of Windows 10 and
/// 11 came out for everyone.
/// </summary>
public static class Releases
{
    private static readonly Dictionary<int, (string Version, DateOnly? Released)> Windows11 = new()
    {
        [22000] = ("21H2", new DateOnly(2021, 10, 5)),
        [22621] = ("22H2", new DateOnly(2022, 9, 20)),
        [22631] = ("23H2", new DateOnly(2023, 10, 31)),
        [26100] = ("24H2", new DateOnly(2024, 10, 1)),
        [26200] = ("25H2", new DateOnly(2025, 9, 30)),
        // Only for the new devices it came out on.
        [28000] = ("26H1", null),
    };

    private static readonly Dictionary<int, (string Version, DateOnly? Released)> Windows10 = new()
    {
        [10240] = ("1507", new DateOnly(2015, 7, 29)),
        [10586] = ("1511", new DateOnly(2015, 11, 10)),
        [14393] = ("1607", new DateOnly(2016, 8, 2)),
        [15063] = ("1703", new DateOnly(2017, 4, 5)),
        [16299] = ("1709", new DateOnly(2017, 10, 17)),
        [17134] = ("1803", new DateOnly(2018, 4, 30)),
        [17763] = ("1809", new DateOnly(2018, 10, 2)),
        [18362] = ("1903", new DateOnly(2019, 5, 21)),
        [18363] = ("1909", new DateOnly(2019, 11, 12)),
        [19041] = ("2004", new DateOnly(2020, 5, 27)),
        [19042] = ("20H2", new DateOnly(2020, 10, 20)),
        [19043] = ("21H1", new DateOnly(2021, 5, 18)),
        [19044] = ("21H2", new DateOnly(2021, 11, 16)),
        [19045] = ("22H2", new DateOnly(2022, 10, 18)),
    };

    /// <summary>The long-term editions of Windows 10 and 11 (EnterpriseS and IoTEnterpriseS), which are named by year.</summary>
    private static readonly Dictionary<int, string> LongTerm = new()
    {
        [10240] = "Enterprise LTSB 2015",
        [14393] = "Enterprise LTSB 2016",
        [17763] = "Enterprise LTSC 2019",
        [19044] = "Enterprise LTSC 2021",
        [26100] = "Enterprise LTSC 2024",
    };

    private static readonly Dictionary<int, string> Server = new()
    {
        [6001] = "Windows Server 2008",
        [6002] = "Windows Server 2008",
        [6003] = "Windows Server 2008",
        [7600] = "Windows Server 2008 R2",
        [7601] = "Windows Server 2008 R2",
        [9200] = "Windows Server 2012",
        [9600] = "Windows Server 2012 R2",
        [14393] = "Windows Server 2016",
        [17763] = "Windows Server 2019",
        [20348] = "Windows Server 2022",
        [26100] = "Windows Server 2025",
    };

    /// <summary>Windows Server's semi-annual and annual releases, which have a version instead of a year.</summary>
    private static readonly Dictionary<int, string> ServerVersions = new()
    {
        [16299] = "1709",
        [17134] = "1803",
        [18362] = "1903",
        [18363] = "1909",
        [19041] = "2004",
        [19042] = "20H2",
        [25398] = "23H2",
    };

    private static readonly Dictionary<int, string> Older = new()
    {
        [6000] = "Windows Vista",
        [6001] = "Windows Vista SP1",
        [6002] = "Windows Vista SP2",
        [7600] = "Windows 7",
        [7601] = "Windows 7 SP1",
        [9200] = "Windows 8",
        [9600] = "Windows 8.1",
    };

    /// <summary>The release an image is, from its build number and whether it's a server or a long-term edition.</summary>
    public static WindowsRelease Identify(WimImage image)
    {
        var build = image.Version?.Build ?? 0;
        var edition = image.EditionId ?? "";
        var server = (image.InstallationType ?? "").Contains("Server", StringComparison.OrdinalIgnoreCase)
            || (image.ProductType ?? "").Equals("ServerNT", StringComparison.OrdinalIgnoreCase)
            || edition.StartsWith("Server", StringComparison.OrdinalIgnoreCase);
        if ((image.InstallationType ?? "").Equals("WindowsPE", StringComparison.OrdinalIgnoreCase))
            return new WindowsRelease("Windows PE", BuildName(build));
        if (server) return IdentifyServer(build);

        var product = build >= 22000 ? "Windows 11" : build >= 10240 ? "Windows 10" : null;
        if (product is null) return new WindowsRelease(Older.GetValueOrDefault(build, build > 0 ? $"Windows build {build}" : "Windows"), null);

        if (edition.EndsWith("EnterpriseS", StringComparison.OrdinalIgnoreCase) && LongTerm.TryGetValue(build, out var longTerm))
        {
            var iot = edition.StartsWith("IoT", StringComparison.OrdinalIgnoreCase) ? "IoT " : "";
            return new WindowsRelease($"{product} {iot}{longTerm}", null);
        }

        var table = product == "Windows 11" ? Windows11 : Windows10;
        if (table.TryGetValue(build, out var known)) return new WindowsRelease(product, known.Version, known.Released);
        // Any other build is an Insider Preview, or a version newer than this program.
        return new WindowsRelease($"{product} Insider Preview build {build}", null);
    }

    private static WindowsRelease IdentifyServer(int build)
    {
        if (Server.TryGetValue(build, out var name)) return new WindowsRelease(name, null);
        if (ServerVersions.TryGetValue(build, out var version)) return new WindowsRelease("Windows Server", version);
        return new WindowsRelease(build > 0 ? $"Windows Server build {build}" : "Windows Server", null);
    }

    private static string? BuildName(int build) => build >= 22000 && Windows11.TryGetValue(build, out var eleven) ? eleven.Version
        : Windows10.TryGetValue(build, out var ten) ? ten.Version : null;
}
