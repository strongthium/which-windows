<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[which-windows](../README.md) › [Manual](README.md) › The command line

# The command line

```
which-windows [drive, folder or file] [options]
```

## What to point it at

| | |
|---|---|
| nothing | Every drive that has Windows setup on it: USB drives, DVDs, mounted ISOs and other disks. Network drives are left out. Drives without setup aren't mentioned |
| `E:` | That drive. `E`, `E:` and `E:\` are the same |
| `D:\Win11` | A folder holding a `sources` folder, as an ISO's files copied out |
| `D:\Win11\sources` | A folder holding an `install.wim`, `install.esd`, `install.swm` or `boot.wim` itself |
| `install.esd` | One file: `install.wim`, `install.esd`, the first `install.swm` of a split set, or `boot.wim`. Any name will do, as long as it's a WIM |

More than one can be named: `which-windows E: F:` shows both.

A drive is looked at in `sources`, and in `x64\sources`, `x86\sources` and `arm64\sources`, where the Media Creation
Tool puts each one when it's asked for both architectures. Each is shown on its own.

An `.iso` isn't read: open it in Explorer to mount it, then name its drive letter.

## Options

| | |
|---|---|
| `--json` | Everything found, as [JSON](json.md), rather than the report |
| `--sample` | A made-up USB drive, as it would be shown. The pictures in this manual are of it |
| `--about` | Who makes it, the version, and whether there's a newer one: GitHub is asked |
| `--update` | Installs the newer version, if there is one. It asks first |
| `--yes`, `-y` | With `--update`: installs without asking |
| `--help`, `-h`, `/?` | What's on this page, in short |

## When it waits for a key

Started by a double-click, it would close its window as soon as it had written to it. So when its window is its own,
it ends with **Press any key to close.** Started from a command prompt, from PowerShell, or with its output sent to a
file or another program, it doesn't wait.

## Exit codes

| | |
|---|---|
| `0` | Windows setup was found everywhere it was asked to look |
| `1` | A drive or a folder named has no Windows setup on it, a name doesn't exist, or, with nothing named, no drive has setup on it. Also when `--about` or `--update` can't reach GitHub or can't install |
| `2` | An option it doesn't know |

A drive with setup on it whose files can't be read still counts as found: the report says what's wrong with it.

← [Installing and updating](installing.md) · [Contents](README.md) · [The report](the-report.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <b>Which Windows</b> · <a href="https://github.com/strongthium/word-link">Word Link</a><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
