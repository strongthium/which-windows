using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Strongthium.WhichWindows;

/// <summary>What's found, as text for people or as JSON for scripts.</summary>
public static class Report
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static string ToText(IEnumerable<MediaReport> reports)
    {
        var text = new StringBuilder();
        foreach (var report in reports)
        {
            if (text.Length > 0) text.AppendLine();
            Write(text, report);
        }
        return text.ToString();
    }

    private static void Write(StringBuilder text, MediaReport media)
    {
        var drive = new List<string>();
        if (media.Label is not null) drive.Add($"\"{media.Label}\"");
        if (media.DriveType is not null) drive.Add(media.DriveType);
        if (media.FileSystem is not null) drive.Add(media.FileSystem);
        if (media.DriveSize is { } size) drive.Add(Size(size));
        text.AppendLine(drive.Count == 0 ? media.Root : $"{media.Root}  {string.Join(", ", drive)}");

        if (!media.Found)
        {
            text.AppendLine("  No Windows setup here: there's no sources folder with an install.wim, install.esd or boot.wim in it.");
            return;
        }
        foreach (var source in media.Sources) WriteSource(text, media, source);
    }

    private static void WriteSource(StringBuilder text, MediaReport media, SetupSource source)
    {
        text.AppendLine();
        var images = source.Install?.Images ?? [];
        var details = new List<(string Label, string Value)>();

        if (images.Count > 0)
        {
            foreach (var group in images.GroupBy(image => (Releases.Identify(image).Name, image.Architecture)))
            {
                text.AppendLine($"  {group.Key.Name}{(group.Key.Architecture is { } arch ? $", {arch}" : "")}");
            }

            var builds = images.Select(image => image.Version).OfType<Version>().Distinct().Order().ToList();
            if (builds.Count > 0)
            {
                var released = images.Select(Releases.Identify).Select(release => release.Released).OfType<DateOnly>().Distinct().ToList();
                var versions = images.Select(Releases.Identify).Select(release => release.Version).OfType<string>().Distinct().ToList();
                var when = released.Count == 1 && versions.Count == 1 ? $" ({versions[0]} came out {released[0]:yyyy-MM-dd})" : "";
                details.Add(("Build", string.Join(" and ", builds.Select(build => build.ToString(4))) + when));
            }

            var dates = images.Select(image => image.Modified ?? image.Created).OfType<DateTime>().ToList();
            if (dates.Count > 0)
            {
                var first = dates.Min().ToLocalTime().Date;
                var last = dates.Max().ToLocalTime().Date;
                details.Add(("Images dated", first == last ? Day(last) : $"{Day(first)} to {Day(last)}"));
            }

            var languages = images.SelectMany(image => image.Languages).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (languages.Count > 0) details.Add((languages.Count == 1 ? "Language" : "Languages", string.Join("; ", languages.Select(Language))));
            details.Add(("Editions", images.Count == 1 ? "1" : $"{images.Count}"));
        }
        else
        {
            text.AppendLine(source.Boot is not null
                ? "  No install.wim or install.esd: only Windows PE or Windows Setup itself is here, without Windows to install."
                : "  Windows setup, but its install file can't be read.");
        }

        if (source.SetupVersion is not null || source.BuildInfo.Count > 0)
        {
            var setup = new List<string>();
            if (source.SetupVersion is not null) setup.Add(source.SetupVersion);
            if (BuildLab(source.BuildInfo) is { } lab)
            {
                setup.Add($"from {lab.Branch}");
                if (lab.Compiled is { } compiled) setup.Add($"compiled {Day(compiled)}");
            }
            details.Add(("Setup", string.Join(", ", setup)));
        }

        if (source.Boot?.Images.LastOrDefault(image => image.Version is not null) is { } bootImage)
            details.Add(("boot.wim", $"{bootImage.Title}, {bootImage.Version!.ToString(4)}"));

        if (source.Install is { } install)
        {
            var file = new List<string>();
            if (install.PartFiles.Count > 1)
            {
                file.Add(RelativeTo(media.Root, install.Path) + string.Concat(install.PartFiles.Skip(1).Select(part => $" + {part}")));
                file.Add($"{Size(install.TotalLength)} in {install.Parts} parts");
            }
            else
            {
                file.Add(RelativeTo(media.Root, install.Path));
                file.Add(Size(install.Length));
                if (install.Parts > 1) file.Add($"part {install.Part} of {install.Parts}");
            }
            file.Add(install.Solid ? $"ESD ({install.Compression}, solid)" : $"WIM ({install.Compression})");
            if (install.FileDate != default) file.Add($"file dated {Day(install.FileDate.ToLocalTime())}");
            details.Add(("File", string.Join(", ", file)));
        }
        if (source.EiEdition is not null) details.Add(("ei.cfg", $"installs {source.EiEdition} without asking"));
        if (source.HasProductKeyFile) details.Add(("pid.txt", "has a product key in it, which Setup uses"));

        var width = details.Count == 0 ? 0 : details.Max(detail => detail.Label.Length);
        foreach (var (label, value) in details) text.AppendLine($"    {label.PadRight(width)}  {value}");
        foreach (var problem in source.Problems) text.AppendLine($"  ! {problem}");

        if (images.Count > 0)
        {
            text.AppendLine();
            var rows = images.Select(image => new[]
            {
                image.Index.ToString(Invariant),
                image.Title,
                image.EditionId ?? "",
                image.Version is { } version ? $"{version.Build}.{version.Revision}" : "",
                image.Modified is { } modified ? Day(modified.ToLocalTime()) : image.Created is { } created ? Day(created.ToLocalTime()) : "",
                image.TotalBytes is { } bytes ? Size(bytes) : "",
            }).ToList();
            rows.Insert(0, ["#", "Edition", "Edition ID", "Build", "Dated", "Installed"]);
            var widths = Enumerable.Range(0, rows[0].Length).Select(column => rows.Max(row => row[column].Length)).ToArray();
            foreach (var row in rows)
            {
                var line = new StringBuilder("  ");
                for (var column = 0; column < row.Length; column++)
                {
                    var cell = column is 0 or 5 ? row[column].PadLeft(widths[column]) : row[column].PadRight(widths[column]);
                    line.Append(cell).Append(column < row.Length - 1 ? "  " : "");
                }
                text.AppendLine(line.ToString().TrimEnd());
            }
        }
    }

    /// <summary>The branch and the time of the build, from idwbinfo.txt's BuildLabEx: 26100.1.amd64fre.ge_release.240331-1435.</summary>
    public static (string Branch, DateTime? Compiled)? BuildLab(IReadOnlyDictionary<string, string> info)
    {
        var lab = info.GetValueOrDefault("BuildLabEx") ?? info.GetValueOrDefault("BuildLab");
        if (lab is null) return info.GetValueOrDefault("BuildBranch") is { } branch ? (branch, null) : null;
        var parts = lab.Split('.');
        if (parts.Length < 3) return null;
        DateTime? compiled = DateTime.TryParseExact(parts[^1], "yyMMdd-HHmm", Invariant, DateTimeStyles.None, out var time) ? time : null;
        return (parts[^2], compiled);
    }

    public static string ToJson(IEnumerable<MediaReport> reports)
    {
        var shaped = reports.Select(media => new
        {
            media.Root,
            media.Label,
            media.FileSystem,
            media.DriveType,
            media.DriveSize,
            Sources = media.Sources.Select(source => new
            {
                source.Folder,
                Setup = source.SetupVersion,
                source.BuildInfo,
                source.EiEdition,
                source.HasProductKeyFile,
                Install = Shape(source.Install),
                Boot = Shape(source.Boot),
                source.Problems,
            }),
        });
        return JsonSerializer.Serialize(shaped, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        });
    }

    private static object? Shape(WimFile? wim) => wim is null ? null : new
    {
        wim.Path,
        wim.Length,
        wim.FileDate,
        wim.FormatVersion,
        wim.Compression,
        Esd = wim.Solid,
        wim.Part,
        wim.Parts,
        PartFiles = wim.PartFiles.Count > 1 ? wim.PartFiles : null,
        TotalLength = wim.PartFiles.Count > 1 ? wim.TotalLength : (long?)null,
        Images = wim.Images.Select(image => new
        {
            image.Index,
            image.Name,
            image.DisplayName,
            image.Description,
            Release = Releases.Identify(image).Name,
            ReleaseDate = Releases.Identify(image).Released,
            image.EditionId,
            image.InstallationType,
            image.Architecture,
            Version = image.Version?.ToString(4),
            image.Languages,
            image.DefaultLanguage,
            image.Created,
            image.Modified,
            image.TotalBytes,
            image.FileCount,
        }),
    };

    private static string Language(string code)
    {
        try
        {
            var culture = CultureInfo.GetCultureInfo(code);
            return culture.EnglishName.StartsWith("Unknown", StringComparison.Ordinal) ? code : $"{culture.EnglishName}, {code}";
        }
        catch (CultureNotFoundException)
        {
            return code;
        }
    }

    private static string RelativeTo(string root, string path)
    {
        var relative = Path.GetRelativePath(root, path);
        return relative.StartsWith("..", StringComparison.Ordinal) || relative == "." ? Path.GetFileName(path) : relative;
    }

    private static string Day(DateTime time) => time.ToString("yyyy-MM-dd", Invariant);

    public static string Size(long bytes) => bytes switch
    {
        >= 1L << 30 => (bytes / (double)(1L << 30)).ToString("0.0", Invariant) + " GB",
        >= 1L << 20 => (bytes / (double)(1L << 20)).ToString("0", Invariant) + " MB",
        >= 1L << 10 => (bytes / 1024.0).ToString("0", Invariant) + " KB",
        _ => bytes.ToString(Invariant) + " bytes",
    };
}
