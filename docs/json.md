<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[which-windows](../README.md) › [Manual](README.md) › JSON

# JSON

`which-windows --json` writes everything it found as JSON: a list with a drive (or a folder, or a file) in each. Fields
it has nothing for are left out. Times are UTC, in ISO 8601.

```
which-windows E: --json > usb.json
```

## A drive

| Field | |
|---|---|
| `root` | The drive, folder or file looked at: `F:\` |
| `label` | The drive's label: `ESD-USB` |
| `fileSystem` | `FAT32`, `NTFS`, `exFAT`, `UDF`... |
| `driveType` | `USB drive`, `DVD or mounted ISO`, `disk`, `RAM disk` |
| `driveSize` | Its size, in bytes |
| `sources` | Each `sources` folder on it, as below. Empty when there's no setup |

## A sources folder

| Field | |
|---|---|
| `folder` | `sources`, `x64\sources`, `x86\sources`, `arm64\sources`, or the folder or file named |
| `setup` | `setup.exe`'s version |
| `buildInfo` | Every line of `idwbinfo.txt`: `BuildArch`, `BuildBranch`, `BuildLab`, `BuildLabEx`... |
| `eiEdition` | The edition `ei.cfg` picks, if it has one |
| `hasProductKeyFile` | Whether there's a `pid.txt` |
| `install` | The install file, as below |
| `boot` | `boot.wim`, as below |
| `problems` | The [messages](messages.md) about it, as text |

## A WIM file

| Field | |
|---|---|
| `path` | Where it is |
| `length` | Its size, in bytes |
| `fileDate` | The file's date on the drive |
| `formatVersion` | The WIM format's version: 3584 (0xE00) for an ESD, 68864 (0x10D00) for other WIMs |
| `compression` | `LZMS`, `LZX`, `XPRESS`, `XPRESS Huffman` or `none` |
| `esd` | Whether it's an ESD: solid LZMS |
| `part`, `parts` | Which part it is of a split set (`install.swm`, `install2.swm`...), and how many there are |
| `partFiles`, `totalLength` | A split set's parts that are there, by name, and the size of them all. Only for a split set read from its folder |
| `images` | Its images, as below |

## An image

| Field | |
|---|---|
| `index` | Its number in the file |
| `name`, `displayName`, `description` | As the file gives them. Setup shows `displayName` |
| `release` | The release, as [Releases and builds](releases.md) names it: `Windows 11, version 24H2` |
| `releaseDate` | The day that version came out, for Windows 10 and 11 |
| `editionId` | `Core`, `Professional`, `EnterpriseS`, `ServerDatacenter`... |
| `installationType` | `Client`, `Server`, `Server Core`, `WindowsPE` |
| `architecture` | `x86`, `x64`, `ARM`, `ARM64` |
| `version` | `10.0.26100.4349` |
| `languages`, `defaultLanguage` | Language codes: `en-US` |
| `created`, `modified` | When the image was made, and last changed |
| `totalBytes` | Its size once installed, in bytes |
| `fileCount` | How many files it has |

← [Messages](messages.md) · [Contents](README.md)

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <b>Which Windows</b> · <a href="https://github.com/strongthium/word-link">Word Link</a><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
