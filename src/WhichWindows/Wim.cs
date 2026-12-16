using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace Strongthium.WhichWindows;

/// <summary>One Windows image in an install.wim, install.esd or install.swm: what Windows Setup lists to choose from.</summary>
public sealed record WimImage
{
    public int Index { get; init; }
    public string Name { get; init; } = "";
    public string? Description { get; init; }
    public string? DisplayName { get; init; }
    /// <summary>The edition, as the image's FLAGS or EDITIONID give it: Professional, Core, EnterpriseS...</summary>
    public string? EditionId { get; init; }
    /// <summary>Client, Server, Server Core, WindowsPE...</summary>
    public string? InstallationType { get; init; }
    public string? ProductType { get; init; }
    public string? Architecture { get; init; }
    /// <summary>Major.minor.build.revision, as 10.0.26100.4349.</summary>
    public Version? Version { get; init; }
    public IReadOnlyList<string> Languages { get; init; } = [];
    public string? DefaultLanguage { get; init; }
    public DateTime? Created { get; init; }
    public DateTime? Modified { get; init; }
    /// <summary>How big it is once installed, in bytes.</summary>
    public long? TotalBytes { get; init; }
    public long? FileCount { get; init; }

    /// <summary>The name it's shown by in Windows Setup.</summary>
    public string Title => DisplayName is { Length: > 0 } shown ? shown : Name;
}

/// <summary>What's in a WIM file's header and its XML: the images, and how the file itself is made.</summary>
public sealed record WimFile
{
    public string Path { get; init; } = "";
    public long Length { get; init; }
    public DateTime FileDate { get; init; }
    public int FormatVersion { get; init; }
    public string Compression { get; init; } = "";
    /// <summary>Whether it's an ESD: solid LZMS, the way Microsoft's downloads and the Media Creation Tool make them.</summary>
    public bool Solid { get; init; }
    public int Part { get; init; } = 1;
    public int Parts { get; init; } = 1;
    /// <summary>A split WIM's parts that are there, beside this one, by file name: install.swm, install2.swm...</summary>
    public IReadOnlyList<string> PartFiles { get; init; } = [];
    /// <summary>The size of all of them together.</summary>
    public long TotalLength { get; init; }
    public int BootIndex { get; init; }
    public IReadOnlyList<WimImage> Images { get; init; } = [];
}

/// <summary>
/// Reads a WIM file's header and the XML that describes its images, which every WIM, ESD and SWM keeps uncompressed:
/// nothing is unpacked or mounted, and only the header and the XML are read, a few kilobytes of a file of gigabytes.
/// </summary>
public static class Wim
{
    private const int HeaderSize = 208;
    private const long MostXml = 64L * 1024 * 1024;

    private const uint FlagCompressed = 0x00000002;
    private const uint FlagSpanned = 0x00000008;
    private const uint FlagXpress = 0x00020000;
    private const uint FlagLzx = 0x00040000;
    private const uint FlagLzms = 0x00080000;
    private const uint FlagXpressHuffman = 0x00200000;
    private const byte ResourceCompressed = 0x04;
    private const byte ResourceSolid = 0x10;

    public static WimFile Read(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 4096, FileOptions.RandomAccess);
        var info = new FileInfo(path);
        return Read(stream, path) with { Length = info.Length, FileDate = info.LastWriteTimeUtc };
    }

    public static WimFile Read(Stream stream, string path)
    {
        var header = new byte[HeaderSize];
        stream.Position = 0;
        if (stream.ReadAtLeast(header, HeaderSize, throwOnEndOfStream: false) < HeaderSize)
            throw new InvalidDataException($"{path} is too short to be a WIM file.");
        var tag = Encoding.ASCII.GetString(header, 0, 8);
        if (tag != "MSWIM\0\0\0" && tag != "WLPWM\0\0\0")
            throw new InvalidDataException($"{path} isn't a WIM or ESD file.");

        var span = header.AsSpan();
        var version = (int)BitConverter.ToUInt32(span[12..]);
        var flags = BitConverter.ToUInt32(span[16..]);
        var part = BitConverter.ToUInt16(span[40..]);
        var parts = BitConverter.ToUInt16(span[42..]);
        var bootIndex = (int)BitConverter.ToUInt32(span[120..]);

        // The XML's resource header: 7 bytes of size and a byte of flags, where it starts, and its size unpacked.
        var xmlSize = (long)(BitConverter.ToUInt64(span[72..]) & 0x00FF_FFFF_FFFF_FFFF);
        var xmlFlags = header[79];
        var xmlOffset = BitConverter.ToInt64(span[80..]);
        if ((xmlFlags & (ResourceCompressed | ResourceSolid)) != 0)
            throw new InvalidDataException($"{path} keeps its list of images compressed, which no Windows setup file does.");
        if (xmlSize <= 2 || xmlSize > MostXml || xmlOffset < HeaderSize || xmlOffset + xmlSize > stream.Length)
            throw new InvalidDataException($"{path} has no list of images that can be read: it may be cut short, or still being copied.");

        var xml = new byte[xmlSize];
        stream.Position = xmlOffset;
        stream.ReadExactly(xml);

        var compression = (flags & FlagCompressed) == 0 ? "none"
            : (flags & FlagLzms) != 0 ? "LZMS"
            : (flags & FlagLzx) != 0 ? "LZX"
            : (flags & FlagXpressHuffman) != 0 ? "XPRESS Huffman"
            : (flags & FlagXpress) != 0 ? "XPRESS"
            : "unknown";

        return new WimFile
        {
            Path = path,
            Length = stream.Length,
            FormatVersion = version,
            Compression = compression,
            // A WIM of solid resources says so by its version, 0xE00, where other WIMs have 0x10D00.
            Solid = version == 0x0E00,
            Part = Math.Max((int)part, 1),
            Parts = (flags & FlagSpanned) != 0 ? Math.Max((int)parts, 1) : 1,
            BootIndex = bootIndex,
            Images = ParseXml(xml, path),
        };
    }

    /// <summary>The images in a WIM's XML, which is UTF-16 with a byte order mark.</summary>
    public static IReadOnlyList<WimImage> ParseXml(byte[] xml, string path = "")
    {
        string text;
        if (xml.Length >= 2 && xml[0] == 0xFF && xml[1] == 0xFE) text = Encoding.Unicode.GetString(xml, 2, xml.Length - 2);
        else if (xml.Length >= 2 && xml[0] == '<' && xml[1] == 0) text = Encoding.Unicode.GetString(xml);
        else throw new InvalidDataException($"The list of images in {path} can't be read: the file may be encrypted, as some early ESD downloads were.");

        XDocument document;
        try
        {
            document = XDocument.Parse(text.TrimEnd('\0'));
        }
        catch (System.Xml.XmlException exception)
        {
            throw new InvalidDataException($"The list of images in {path} isn't valid XML: {exception.Message}");
        }

        var images = new List<WimImage>();
        foreach (var image in document.Root?.Elements("IMAGE") ?? [])
        {
            var windows = image.Element("WINDOWS");
            var languages = windows?.Element("LANGUAGES");
            var versionElement = windows?.Element("VERSION");
            Version? version = null;
            if (versionElement is not null && Number(versionElement.Element("MAJOR")) is { } major && Number(versionElement.Element("MINOR")) is { } minor)
            {
                version = new Version((int)major, (int)minor, (int)(Number(versionElement.Element("BUILD")) ?? 0), (int)(Number(versionElement.Element("SPBUILD")) ?? 0));
            }

            images.Add(new WimImage
            {
                Index = int.TryParse((string?)image.Attribute("INDEX"), out var index) ? index : images.Count + 1,
                Name = Text(image.Element("NAME")) ?? $"Image {images.Count + 1}",
                Description = Text(image.Element("DESCRIPTION")),
                DisplayName = Text(image.Element("DISPLAYNAME")),
                EditionId = Text(windows?.Element("EDITIONID")) ?? Text(image.Element("FLAGS")),
                InstallationType = Text(windows?.Element("INSTALLATIONTYPE")),
                ProductType = Text(windows?.Element("PRODUCTTYPE")),
                Architecture = Number(windows?.Element("ARCH")) is { } arch ? ArchitectureName((int)arch) : null,
                Version = version,
                Languages = languages?.Elements("LANGUAGE").Select(Text).OfType<string>().ToList() ?? [],
                DefaultLanguage = Text(languages?.Element("DEFAULT")),
                Created = Time(image.Element("CREATIONTIME")),
                Modified = Time(image.Element("LASTMODIFICATIONTIME")),
                TotalBytes = Number(image.Element("TOTALBYTES")),
                FileCount = Number(image.Element("FILECOUNT")),
            });
        }
        return images;
    }

    /// <summary>The processor an image is for, from its ARCH number (the PROCESSOR_ARCHITECTURE_ values).</summary>
    public static string ArchitectureName(int arch) => arch switch
    {
        0 => "x86",
        5 => "ARM",
        6 => "Itanium",
        9 => "x64",
        12 => "ARM64",
        _ => $"architecture {arch}",
    };

    private static string? Text(XElement? element) => element?.Value.Trim() is { Length: > 0 } value ? value : null;

    /// <summary>A number, written in decimal or, as the times are, in hexadecimal with 0x.</summary>
    private static long? Number(XElement? element)
    {
        var text = Text(element);
        if (text is null) return null;
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return long.TryParse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex) ? hex : null;
        return long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>A time, as a FILETIME in two halves.</summary>
    private static DateTime? Time(XElement? element)
    {
        if (element is null || Number(element.Element("HIGHPART")) is not { } high || Number(element.Element("LOWPART")) is not { } low) return null;
        var ticks = (high << 32) | (low & 0xFFFF_FFFF);
        if (ticks <= 0 || ticks > DateTime.MaxValue.ToFileTimeUtc()) return null;
        return DateTime.FromFileTimeUtc(ticks);
    }
}
