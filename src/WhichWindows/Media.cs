using System.Diagnostics;

namespace Strongthium.WhichWindows;

/// <summary>One sources folder of a setup drive: most have one, and the Media Creation Tool's "both" has x86 and x64.</summary>
public sealed record SetupSource
{
    /// <summary>The folder, as sources, x64\sources...</summary>
    public string Folder { get; init; } = "";
    public WimFile? Install { get; init; }
    public WimFile? Boot { get; init; }
    /// <summary>idwbinfo.txt: the branch and lab of the build the media was made from.</summary>
    public IReadOnlyDictionary<string, string> BuildInfo { get; init; } = new Dictionary<string, string>();
    /// <summary>setup.exe's own version.</summary>
    public string? SetupVersion { get; init; }
    /// <summary>The edition ei.cfg tells Setup to install without asking, if it has one.</summary>
    public string? EiEdition { get; init; }
    public bool HasProductKeyFile { get; init; }
    public IReadOnlyList<string> Problems { get; init; } = [];
}

/// <summary>Windows setup media, as found on a drive, in a folder, or as one WIM or ESD file.</summary>
public sealed record MediaReport
{
    public string Root { get; init; } = "";
    public string? Label { get; init; }
    public string? FileSystem { get; init; }
    public string? DriveType { get; init; }
    public long? DriveSize { get; init; }
    public IReadOnlyList<SetupSource> Sources { get; init; } = [];

    public bool Found => Sources.Count > 0;
}

public static class Media
{
    private static readonly string[] SourceFolders = ["sources", @"x64\sources", @"x86\sources", @"arm64\sources"];
    private static readonly string[] InstallFiles = ["install.wim", "install.esd", "install.swm"];
    private const long Fat32Limit = 4L * 1024 * 1024 * 1024 - 1;

    /// <summary>Every ready drive with Windows setup on it: USB sticks, DVDs and mounted ISOs, other disks too.</summary>
    public static List<MediaReport> FindAll()
    {
        var found = new List<MediaReport>();
        foreach (var drive in DriveInfo.GetDrives())
        {
            if (drive.DriveType is System.IO.DriveType.Network or System.IO.DriveType.NoRootDirectory or System.IO.DriveType.Unknown) continue;
            try
            {
                if (!drive.IsReady || !SourceFolders.Any(folder => Directory.Exists(Path.Combine(drive.RootDirectory.FullName, folder)))) continue;
                var report = Inspect(drive.RootDirectory.FullName);
                if (report.Found) found.Add(report);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // A drive that went away, or that can't be read: not setup media to report.
            }
        }
        return found;
    }

    /// <summary>A drive (E: or E:\), a folder, or one install.wim, install.esd, install.swm or boot.wim.</summary>
    public static MediaReport Inspect(string target)
    {
        if (target.Length == 1 && char.IsLetter(target[0])) target += ":";
        if (target.Length == 2 && target[1] == ':') target += "\\";

        if (File.Exists(target))
        {
            var extension = Path.GetExtension(target).ToLowerInvariant();
            if (extension == ".iso")
                throw new InvalidDataException($"{target} is an ISO: open it in Explorer to mount it as a drive, then name its drive letter, as which-windows F:");
            var single = ReadWim(target, out var problem);
            var isBoot = single?.Images.All(image => (image.InstallationType ?? "").Equals("WindowsPE", StringComparison.OrdinalIgnoreCase)) == true && single.Images.Count > 0;
            return new MediaReport
            {
                Root = Path.GetFullPath(target),
                Sources = [new SetupSource
                {
                    Folder = Path.GetFileName(target),
                    Install = isBoot ? null : single,
                    Boot = isBoot ? single : null,
                    Problems = problem is null ? [] : [problem],
                }],
            };
        }
        if (!Directory.Exists(target)) throw new DirectoryNotFoundException($"There's no drive, folder or file called {target}.");

        var root = Path.GetFullPath(target);
        var report = new MediaReport { Root = root };
        var drivePath = Path.GetPathRoot(root);
        if (drivePath is not null && drivePath.Equals(root, StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var drive = new DriveInfo(drivePath);
                report = report with
                {
                    Label = drive.VolumeLabel is { Length: > 0 } label ? label : null,
                    FileSystem = drive.DriveFormat,
                    DriveType = drive.DriveType switch
                    {
                        System.IO.DriveType.Removable => "USB drive",
                        System.IO.DriveType.CDRom => "DVD or mounted ISO",
                        System.IO.DriveType.Fixed => "disk",
                        System.IO.DriveType.Network => "network drive",
                        System.IO.DriveType.Ram => "RAM disk",
                        _ => null,
                    },
                    DriveSize = drive.TotalSize,
                };
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
            {
                // Without its label it's still worth reading.
            }
        }

        // Pointed at the sources folder itself, read it as it is.
        var folders = SourceFolders.Where(folder => Directory.Exists(Path.Combine(root, folder))).ToList();
        if (folders.Count == 0 && InstallFiles.Append("boot.wim").Any(name => File.Exists(Path.Combine(root, name)))) folders.Add(".");
        var sources = folders.Select(folder => ReadSource(root, folder, report.FileSystem)).Where(source => source.Install is not null || source.Boot is not null || source.Problems.Count > 0).ToList();
        return report with { Sources = sources };
    }

    private static SetupSource ReadSource(string root, string folder, string? fileSystem)
    {
        var path = folder == "." ? root : Path.Combine(root, folder);
        var problems = new List<string>();

        WimFile? install = null;
        foreach (var name in InstallFiles)
        {
            var file = Path.Combine(path, name);
            if (!File.Exists(file)) continue;
            if (fileSystem is "FAT32" or "FAT" && new FileInfo(file).Length == Fat32Limit)
                problems.Add($"{name} is exactly 4 GB less a byte: it was cut short when copied to a FAT32 drive, and Setup will fail when it gets there.");
            install = ReadWim(file, out var problem);
            if (problem is not null) problems.Add(problem);
            if (install is { Parts: > 1 }) install = WithParts(install, problems);
            break;
        }

        var bootFile = Path.Combine(path, "boot.wim");
        string? bootProblem = null;
        var boot = File.Exists(bootFile) ? ReadWim(bootFile, out bootProblem) : null;
        if (File.Exists(bootFile) && boot is null && install is null) problems.Add(bootProblem ?? "boot.wim can't be read.");

        // setup.exe is at the top of the drive, and in sources too.
        var top = folder.Contains('\\') ? Path.Combine(root, folder.Split('\\')[0]) : root;
        string? setupVersion = null;
        foreach (var setup in new[] { Path.Combine(top, "setup.exe"), Path.Combine(path, "setup.exe") })
        {
            if (!File.Exists(setup)) continue;
            var version = FileVersionInfo.GetVersionInfo(setup);
            setupVersion = version.ProductVersion is { Length: > 0 } product ? product : version.FileVersion;
            break;
        }

        return new SetupSource
        {
            Folder = folder == "." ? Path.GetFileName(root.TrimEnd('\\')) : folder,
            Install = install,
            Boot = boot,
            BuildInfo = ReadIni(Path.Combine(path, "idwbinfo.txt")),
            SetupVersion = setupVersion,
            EiEdition = ReadIni(Path.Combine(path, "ei.cfg"), keepSections: true).GetValueOrDefault("[EditionID]"),
            HasProductKeyFile = File.Exists(Path.Combine(path, "pid.txt")),
            Problems = problems,
        };
    }

    /// <summary>A split WIM's other parts, which Setup looks for beside the first as install2.swm, install3.swm...
    /// The Media Creation Tool splits its ESD so, to keep each part under FAT32's 4 GB.</summary>
    internal static WimFile WithParts(WimFile first, List<string> problems)
    {
        var folder = Path.GetDirectoryName(first.Path) ?? "";
        var stem = Path.GetFileNameWithoutExtension(first.Path);
        var extension = Path.GetExtension(first.Path);
        var names = new List<string> { Path.GetFileName(first.Path) };
        var total = first.Length;
        var missing = new List<string>();
        for (var part = 2; part <= first.Parts; part++)
        {
            var name = $"{stem}{part}{extension}";
            var path = Path.Combine(folder, name);
            if (File.Exists(path))
            {
                names.Add(name);
                total += new FileInfo(path).Length;
            }
            else missing.Add(name);
        }
        if (missing.Count > 0)
            problems.Add($"It's split in {first.Parts} parts and {string.Join(" and ", missing)} {(missing.Count == 1 ? "is" : "are")} missing: Setup will fail when it gets there.");
        return first with { PartFiles = names, TotalLength = total };
    }

    private static WimFile? ReadWim(string file, out string? problem)
    {
        problem = null;
        try
        {
            return Wim.Read(file);
        }
        catch (Exception exception) when (exception is InvalidDataException or IOException or UnauthorizedAccessException or EndOfStreamException)
        {
            problem = exception.Message;
            return null;
        }
    }

    /// <summary>Key=value lines. ei.cfg has a section's value on the line after it, so with keepSections a section's
    /// name is the key of the line that follows it.</summary>
    internal static Dictionary<string, string> ReadIni(string file, bool keepSections = false)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(file)) return values;
        string? section = null;
        foreach (var raw in File.ReadLines(file))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith(';')) continue;
            if (line.StartsWith('['))
            {
                section = line;
                continue;
            }
            var equals = line.IndexOf('=');
            if (equals > 0) values[line[..equals].Trim()] = line[(equals + 1)..].Trim();
            else if (keepSections && section is not null) values.TryAdd(section, line);
        }
        return values;
    }
}
