<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[which-windows](../README.md) › [Manual](README.md) › Messages

# Messages

What `which-windows` says when it finds no setup, or setup that can't be read, or that won't work. Lines starting with
`!` in a report are problems with that `sources` folder.

## No setup

| | |
|---|---|
| **There's no Windows setup on any drive here.** | With nothing named, no drive has a `sources` folder with setup in it. Plug in the drive, wait for Windows to give it a letter, and try again, or name it |
| **No Windows setup here: there's no sources folder with an install.wim, install.esd or boot.wim in it.** | The drive or folder named has none. A drive made by a tool that boots its own way (some multi-boot tools keep their ISOs as files) needs the ISO itself mounted |
| **There's no drive, folder or file called ...** | The name doesn't exist. A drive letter is written `E:` |
| **... is an ISO: open it in Explorer to mount it as a drive, then name its drive letter** | An ISO isn't read as a file: mount it and name its drive |
| **No install.wim or install.esd: only Windows PE or Windows Setup itself is here, without Windows to install.** | There's a `boot.wim` but nothing to install: a recovery or Windows PE drive, or setup media with its install file missing |

## Setup that can't be read

| | |
|---|---|
| **... isn't a WIM or ESD file.** | The file doesn't start the way every WIM does: it's damaged, or not a WIM at all |
| **... is too short to be a WIM file.** | It's empty, or nearly |
| **... has no list of images that can be read: it may be cut short, or still being copied.** | The list of images is at the end of the file, and the file ends before it. Copy it again |
| **The list of images in ... can't be read: the file may be encrypted, as some early ESD downloads were.** | Some ESD files Windows Update downloaded in 2015 and 2016 were encrypted. Get the media again |
| **The list of images in ... isn't valid XML** | The list is there, but damaged |
| **... keeps its list of images compressed, which no Windows setup file does.** | Something other than Windows made this WIM |

## Setup that won't work

| | |
|---|---|
| **install.wim is exactly 4 GB less a byte: it was cut short when copied to a FAT32 drive, and Setup will fail when it gets there.** | FAT32 can't hold a file bigger than 4 GB, and some ways of copying cut the file there rather than refuse. The drive starts Setup but fails when it installs. Make the drive again with the Media Creation Tool, which keeps the file small as an ESD, or with a tool that splits `install.wim` into `install.swm` files |
| **It's split in ... parts and ... is missing: Setup will fail when it gets there.** | The first part of a split set says how many parts there are, and one of them isn't beside it. Copy it again, or make the drive again |

## About and updates

| | |
|---|---|
| **GitHub has had too many questions from this address for now. Try again in an hour.** | GitHub lets each address ask only so often without signing in |
| **GitHub took too long to answer.** | No answer within 20 seconds |
| **This program can't be replaced from here: ... needs an administrator to change it.** | The program's folder is one only an administrator can change, such as Program Files. Download it by hand from the releases page it gives, or move it to a folder of your own |
| **The download of ... doesn't match the release's SHA256SUMS, so nothing was changed.** | The download was damaged on the way. Try again |
| **--update asks before it changes anything; pass --yes when nobody is there to answer.** | `--update` was run with nobody to answer its question, as in a script |

← [Releases and builds](releases.md) · [Contents](README.md) · [JSON](json.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <b>Which Windows</b> · <a href="https://github.com/strongthium/word-link">Word Link</a><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
