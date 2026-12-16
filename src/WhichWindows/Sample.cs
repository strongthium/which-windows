namespace Strongthium.WhichWindows;

/// <summary>A made-up USB drive, as the Media Creation Tool makes them, for <c>--sample</c> and the pictures of it.</summary>
public static class Sample
{
    public static MediaReport Drive()
    {
        var made = new DateTime(2025, 6, 10, 9, 41, 0, DateTimeKind.Utc);
        (string Name, string Id, long Gb)[] editions =
        [
            ("Windows 11 Home", "Core", 18),
            ("Windows 11 Home N", "CoreN", 17),
            ("Windows 11 Home Single Language", "CoreSingleLanguage", 18),
            ("Windows 11 Education", "Education", 18),
            ("Windows 11 Education N", "EducationN", 17),
            ("Windows 11 Pro", "Professional", 18),
            ("Windows 11 Pro N", "ProfessionalN", 17),
            ("Windows 11 Pro Education", "ProfessionalEducation", 18),
            ("Windows 11 Pro Education N", "ProfessionalEducationN", 17),
            ("Windows 11 Pro for Workstations", "ProfessionalWorkstation", 18),
            ("Windows 11 Pro N for Workstations", "ProfessionalWorkstationN", 17),
        ];
        var images = editions.Select((edition, i) => new WimImage
        {
            Index = i + 1,
            Name = edition.Name,
            DisplayName = edition.Name,
            Description = edition.Name,
            EditionId = edition.Id,
            InstallationType = "Client",
            ProductType = "WinNT",
            Architecture = "x64",
            Version = new Version(10, 0, 26100, 4349),
            Languages = ["en-US"],
            DefaultLanguage = "en-US",
            Created = made.AddMinutes(-90 + i * 3),
            Modified = made.AddMinutes(i * 4),
            TotalBytes = edition.Gb * 1024L * 1024 * 1024 + i * 37_000_000L,
            FileCount = 112_000 + i * 310,
        }).ToList();

        return new MediaReport
        {
            Root = @"F:\",
            Label = "ESD-USB",
            DriveType = "USB drive",
            FileSystem = "FAT32",
            DriveSize = 30_943_995_904,
            Sources =
            [
                new SetupSource
                {
                    Folder = "sources",
                    Install = new WimFile
                    {
                        Path = @"F:\sources\install.esd",
                        Length = 6_118_213_632,
                        FileDate = new DateTime(2025, 6, 21, 14, 2, 0, DateTimeKind.Utc),
                        FormatVersion = 0x0E00,
                        Compression = "LZMS",
                        Solid = true,
                        Images = images,
                    },
                    Boot = new WimFile
                    {
                        Path = @"F:\sources\boot.wim",
                        Images =
                        [
                            new WimImage { Index = 1, Name = "Microsoft Windows PE (amd64)", InstallationType = "WindowsPE", Version = new Version(10, 0, 26100, 4349) },
                            new WimImage { Index = 2, Name = "Microsoft Windows Setup (amd64)", InstallationType = "WindowsPE", Version = new Version(10, 0, 26100, 4349) },
                        ],
                    },
                    BuildInfo = new Dictionary<string, string>
                    {
                        ["BuildArch"] = "amd64",
                        ["BuildBranch"] = "ge_release",
                        ["BuildLab"] = "26100.ge_release.240331-1435",
                        ["BuildLabEx"] = "26100.1.amd64fre.ge_release.240331-1435",
                    },
                    SetupVersion = "10.0.26100.1",
                },
            ],
        };
    }
}
