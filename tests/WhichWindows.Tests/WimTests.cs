using System.Text;

namespace Strongthium.WhichWindows.Tests;

/// <summary>WIM and ESD files made here byte by byte: a header and the XML that lists the images, as Windows writes them.</summary>
public sealed class WimTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("which-windows-tests-").FullName;

    public void Dispose() => Directory.Delete(folder, recursive: true);

    internal static string ImageXml(int index, string name, string editionId, int build, int revision, int arch = 9,
        string type = "Client", string language = "en-US", long modified = 0x01DBD9F3_5A6C8E00) => $"""
        <IMAGE INDEX="{index}">
          <DIRCOUNT>24310</DIRCOUNT><FILECOUNT>112040</FILECOUNT><TOTALBYTES>19380981221</TOTALBYTES>
          <CREATIONTIME><HIGHPART>0x01DBD9E1</HIGHPART><LOWPART>0x00000000</LOWPART></CREATIONTIME>
          <LASTMODIFICATIONTIME><HIGHPART>0x{modified >> 32:X8}</HIGHPART><LOWPART>0x{modified & 0xFFFFFFFF:X8}</LOWPART></LASTMODIFICATIONTIME>
          <WINDOWS>
            <ARCH>{arch}</ARCH><PRODUCTNAME>Microsoft® Windows® Operating System</PRODUCTNAME>
            <EDITIONID>{editionId}</EDITIONID><INSTALLATIONTYPE>{type}</INSTALLATIONTYPE>
            <PRODUCTTYPE>{(type.StartsWith("Server") ? "ServerNT" : "WinNT")}</PRODUCTTYPE>
            <LANGUAGES><LANGUAGE>{language}</LANGUAGE><DEFAULT>{language}</DEFAULT></LANGUAGES>
            <VERSION><MAJOR>10</MAJOR><MINOR>0</MINOR><BUILD>{build}</BUILD><SPBUILD>{revision}</SPBUILD><SPLEVEL>0</SPLEVEL></VERSION>
            <SYSTEMROOT>WINDOWS</SYSTEMROOT>
          </WINDOWS>
          <NAME>{name}</NAME><DESCRIPTION>{name}</DESCRIPTION><FLAGS>{editionId}</FLAGS>
          <DISPLAYNAME>{name}</DISPLAYNAME><DISPLAYDESCRIPTION>{name}</DISPLAYDESCRIPTION>
        </IMAGE>
        """;

    /// <summary>A WIM file: the 208-byte header, some bytes standing in for the files, then the XML, in UTF-16.</summary>
    internal static byte[] MakeWim(string images, uint version = 0x10D00, uint flags = 0x00040002, ushort part = 1, ushort parts = 1, byte xmlFlags = 0)
    {
        var xml = Encoding.Unicode.GetPreamble().Concat(Encoding.Unicode.GetBytes($"<WIM><TOTALBYTES>123</TOTALBYTES>{images}</WIM>")).ToArray();
        var header = new byte[208];
        Encoding.ASCII.GetBytes("MSWIM\0\0\0").CopyTo(header, 0);
        BitConverter.GetBytes(208u).CopyTo(header, 8);
        BitConverter.GetBytes(version).CopyTo(header, 12);
        BitConverter.GetBytes(flags).CopyTo(header, 16);
        BitConverter.GetBytes(32768u).CopyTo(header, 20);
        BitConverter.GetBytes(part).CopyTo(header, 40);
        BitConverter.GetBytes(parts).CopyTo(header, 42);
        BitConverter.GetBytes(1u).CopyTo(header, 44);
        var body = new byte[4096];
        long offset = header.Length + body.Length;
        BitConverter.GetBytes((uint)xml.Length | ((ulong)xmlFlags << 56)).CopyTo(header, 72);
        BitConverter.GetBytes(offset).CopyTo(header, 80);
        BitConverter.GetBytes((long)xml.Length).CopyTo(header, 88);
        return [.. header, .. body, .. xml];
    }

    private string Save(string relative, byte[] bytes)
    {
        var path = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    [Fact]
    public void Reads_every_image_of_an_esd()
    {
        var path = Save("install.esd", MakeWim(
            ImageXml(1, "Windows 11 Home", "Core", 26100, 4349) + ImageXml(2, "Windows 11 Pro", "Professional", 26100, 4349),
            version: 0x0E00, flags: 0x00080002));

        var wim = Wim.Read(path);

        Assert.True(wim.Solid);
        Assert.Equal("LZMS", wim.Compression);
        Assert.Equal(2, wim.Images.Count);
        var pro = wim.Images[1];
        Assert.Equal(2, pro.Index);
        Assert.Equal("Windows 11 Pro", pro.Title);
        Assert.Equal("Professional", pro.EditionId);
        Assert.Equal("x64", pro.Architecture);
        Assert.Equal(new Version(10, 0, 26100, 4349), pro.Version);
        Assert.Equal(["en-US"], pro.Languages);
        Assert.Equal(19380981221, pro.TotalBytes);
        Assert.Equal(DateTime.FromFileTimeUtc(0x01DBD9F3_5A6C8E00), pro.Modified);
        Assert.Equal(DateTimeKind.Utc, pro.Created!.Value.Kind);
    }

    [Fact]
    public void A_plain_wim_is_not_an_esd()
    {
        var wim = Wim.Read(Save("install.wim", MakeWim(ImageXml(1, "Windows 10 Pro", "Professional", 19045, 2965))));
        Assert.False(wim.Solid);
        Assert.Equal("LZX", wim.Compression);
    }

    [Fact]
    public void A_split_wim_says_which_part_it_is()
    {
        var wim = Wim.Read(Save("install.swm", MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 26100, 1), flags: 0x00040002 | 0x8, part: 1, parts: 3)));
        Assert.Equal(1, wim.Part);
        Assert.Equal(3, wim.Parts);
    }

    [Fact]
    public void A_split_esd_is_shown_with_every_part()
    {
        var image = ImageXml(1, "Windows 11 Pro", "Professional", 26200, 7623);
        var first = Save(@"sources\install.swm", MakeWim(image, version: 0x0E00, flags: 0x00080002 | 0x8, part: 1, parts: 2));
        var second = Save(@"sources\install2.swm", MakeWim(image, version: 0x0E00, flags: 0x00080002 | 0x8, part: 2, parts: 2));

        var report = Media.Inspect(folder);

        var install = Assert.Single(report.Sources).Install!;
        Assert.Equal(["install.swm", "install2.swm"], install.PartFiles);
        Assert.Equal(new FileInfo(first).Length + new FileInfo(second).Length, install.TotalLength);
        Assert.Empty(report.Sources[0].Problems);
        var text = Report.ToText([report]);
        Assert.Contains(@"sources\install.swm + install2.swm, ", text);
        Assert.Contains(" in 2 parts, ESD (LZMS, solid)", text);
    }

    [Fact]
    public void A_missing_part_is_a_problem()
    {
        Save(@"sources\install.swm", MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 26200, 7623), flags: 0x00040002 | 0x8, part: 1, parts: 3));
        Save(@"sources\install2.swm", MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 26200, 7623), flags: 0x00040002 | 0x8, part: 2, parts: 3));

        var problem = Assert.Single(Assert.Single(Media.Inspect(folder).Sources).Problems);
        Assert.Contains("install3.swm is missing", problem);
    }

    [Fact]
    public void A_file_cut_short_is_said_to_be()
    {
        var whole = MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 26100, 1));
        var path = Save("install.wim", whole[..(whole.Length - 100)]);
        var problem = Assert.Throws<InvalidDataException>(() => Wim.Read(path));
        Assert.Contains("cut short", problem.Message);
    }

    [Fact]
    public void Something_that_is_not_a_wim_is_refused()
    {
        var path = Save("install.wim", Encoding.ASCII.GetBytes(new string('x', 400)));
        Assert.Contains("isn't a WIM", Assert.Throws<InvalidDataException>(() => Wim.Read(path)).Message);
    }

    [Fact]
    public void A_compressed_list_of_images_is_refused()
    {
        var path = Save("install.wim", MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 26100, 1), xmlFlags: 0x04));
        Assert.Contains("compressed", Assert.Throws<InvalidDataException>(() => Wim.Read(path)).Message);
    }

    [Fact]
    public void An_encrypted_list_of_images_is_said_to_be_unreadable()
    {
        var problem = Assert.Throws<InvalidDataException>(() => Wim.ParseXml([0x13, 0x37, 0x42, 0x99], "install.esd"));
        Assert.Contains("encrypted", problem.Message);
    }

    [Fact]
    public void A_drive_is_read_from_its_sources_folder()
    {
        Save(@"sources\install.esd", MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 26200, 6584), version: 0x0E00, flags: 0x00080002));
        Save(@"sources\boot.wim", MakeWim(
            ImageXml(1, "Microsoft Windows PE (amd64)", "WindowsPE", 26100, 1, type: "WindowsPE")
            + ImageXml(2, "Microsoft Windows Setup (amd64)", "WindowsPE", 26100, 6584, type: "WindowsPE")));
        File.WriteAllText(Path.Combine(folder, @"sources\idwbinfo.txt"), """
            [BUILDINFO]
            BuildArch=amd64
            BuildBranch=ge_release
            BuildLabEx=26100.1.amd64fre.ge_release.240331-1435
            """);
        File.WriteAllText(Path.Combine(folder, @"sources\ei.cfg"), "[EditionID]\r\nProfessional\r\n[Channel]\r\nRetail\r\n");

        var report = Media.Inspect(folder);

        var source = Assert.Single(report.Sources);
        Assert.Equal("sources", source.Folder);
        Assert.Equal("Professional", source.EiEdition);
        Assert.Equal(2, source.Boot!.Images.Count);
        Assert.Equal("Windows 11, version 25H2", Releases.Identify(source.Install!.Images[0]).Name);

        var text = Report.ToText([report]);
        Assert.Contains("Windows 11, version 25H2, x64", text);
        Assert.Contains("10.0.26200.6584 (25H2 came out 2025-09-30)", text);
        Assert.Contains("from ge_release, compiled 2024-03-31", text);
        Assert.Contains("installs Professional without asking", text);
        Assert.Contains("Microsoft Windows Setup (amd64), 10.0.26100.6584", text);
        Assert.Contains("English (United States), en-US", text);
    }

    [Fact]
    public void Both_architectures_are_read()
    {
        Save(@"x64\sources\install.esd", MakeWim(ImageXml(1, "Windows 10 Pro", "Professional", 19045, 2965), version: 0x0E00, flags: 0x00080002));
        Save(@"x86\sources\install.esd", MakeWim(ImageXml(1, "Windows 10 Pro", "Professional", 19045, 2965, arch: 0), version: 0x0E00, flags: 0x00080002));

        var report = Media.Inspect(folder);

        Assert.Equal([@"x64\sources", @"x86\sources"], report.Sources.Select(source => source.Folder));
        var text = Report.ToText([report]);
        Assert.Contains("Windows 10, version 22H2, x64", text);
        Assert.Contains("Windows 10, version 22H2, x86", text);
    }

    [Fact]
    public void A_folder_without_setup_is_not_media()
    {
        Directory.CreateDirectory(Path.Combine(folder, "photos"));
        Assert.False(Media.Inspect(folder).Found);
    }

    [Fact]
    public void One_file_can_be_named()
    {
        var path = Save("anything.wim", MakeWim(ImageXml(1, "Windows Server 2022 Datacenter", "ServerDatacenter", 20348, 2700, type: "Server")));
        var source = Assert.Single(Media.Inspect(path).Sources);
        Assert.Equal("Windows Server 2022", Releases.Identify(source.Install!.Images[0]).Name);
    }

    [Fact]
    public void An_iso_is_sent_to_explorer_to_mount()
    {
        var path = Save("Win11.iso", new byte[10]);
        Assert.Contains("mount", Assert.Throws<InvalidDataException>(() => Media.Inspect(path)).Message);
    }

    [Fact]
    public void The_json_has_the_release_of_each_image()
    {
        Save(@"sources\install.wim", MakeWim(ImageXml(1, "Windows 11 Pro", "Professional", 22631, 2861)));
        var json = Report.ToJson([Media.Inspect(folder)]);
        Assert.Contains("\"release\": \"Windows 11, version 23H2\"", json);
        Assert.Contains("\"version\": \"10.0.22631.2861\"", json);
    }

    [Fact]
    public void The_sample_is_shown_whole()
    {
        var text = Report.ToText([Sample.Drive()]);
        Assert.Contains("F:\\  \"ESD-USB\", USB drive, FAT32, 28.8 GB", text);
        Assert.Contains("Windows 11 Pro N for Workstations", text);
        Assert.Contains("10.0.26100.4349 (24H2 came out 2024-10-01)", text);
    }
}
