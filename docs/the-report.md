<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[which-windows](../README.md) › [Manual](README.md) › The report

# The report

![The report of a Windows 11 24H2 USB drive](sample.png)

A drive, then each `sources` folder on it, each with its release, its details and the table of its editions.

## The drive

```
F:\  "ESD-USB", USB drive, FAT32, 28.8 GB
```

The drive, its label, what kind of drive it is (**USB drive**, **DVD or mounted ISO**, **disk**), its file system and
its size. A folder or a file named on its own has only its path.

The Media Creation Tool labels every USB drive it makes `ESD-USB`, whichever Windows is on it, which is why this
program is needed.

## The release

```
  Windows 11, version 24H2, x64
```

Which Windows this is, worked out from the images' build number (see [Releases and builds](releases.md)), and the
processor it's for: x64, x86 or ARM64. When the editions on one drive aren't all the same release or the same
processor, as on a drive put together by hand, there's a line for each.

## The details

| | |
|---|---|
| **Build** | The full version of the images, major.minor.build.revision: 10.0.26100.4349. The revision, after the build, says which month's update is in them. With the date that version came out, for Windows 10 and 11. When the editions differ, every build is listed |
| **Images dated** | When the images were last changed, which is about when the update was put into them. A range, when the editions differ |
| **Language**, **Languages** | Each language the images have, by its English name and its code |
| **Editions** | How many there are to choose from |
| **Setup** | `setup.exe`'s version, and, from `sources\idwbinfo.txt`, the branch it was built from (`ge_release` is 24H2's) and the day it was compiled. Setup's own file stays at the version's first build (26100.1) while the images are updated |
| **boot.wim** | The last image in `boot.wim`, which is Windows Setup itself, and its build. Setup that has been updated shows the same revision as the images |
| **File** | The install file, its size, whether it's an ESD (solid LZMS, as the Media Creation Tool and Microsoft's downloads make them) or a WIM (LZX or XPRESS, as on Microsoft's ISOs), and the date of the file on the drive, which is usually when the drive was made. The Media Creation Tool splits its ESD in parts to keep each under FAT32's 4 GB: then every part is listed, `install.swm + install2.swm`, with the size of them all |
| **ei.cfg** | Shown only when there is one: the edition it makes Setup install without asking which |
| **pid.txt** | Shown only when there is one: a product key for Setup to use. The key itself isn't shown |

Lines starting with `!` are problems: see [Messages](messages.md).

## The editions

```
   #  Edition                Edition ID    Build       Dated       Installed
   6  Windows 11 Pro         Professional  26100.4349  2025-06-10    18.2 GB
```

| | |
|---|---|
| **#** | The image's index, as `dism /Get-ImageInfo` and an unattended setup's `/IMAGE/INDEX` number them |
| **Edition** | The name Setup shows for it |
| **Edition ID** | Windows' own name for the edition: `Core` is Home, `Professional` is Pro, `EnterpriseS` is Enterprise LTSC |
| **Build** | The build and revision |
| **Dated** | When the image was last changed |
| **Installed** | How much space it takes once installed, before Windows makes its page file and the like |

← [The command line](command-line.md) · [Contents](README.md) · [Releases and builds](releases.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <b>Which Windows</b> · <a href="https://github.com/strongthium/word-link">Word Link</a><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
