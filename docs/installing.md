<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[which-windows](../README.md) › [Manual](README.md) › Installing and updating

# Installing and updating

`which-windows` is one file with nothing to install, for Windows 10 and 11 on x64 PCs.

## The file

Download `which-windows-<version>-win-x64-needs-dotnet.zip` from
[Releases](https://github.com/strongthium/which-windows/releases/latest), or take `which-windows.exe` straight from
[`public/`](../public), which always holds the latest build. Each release has a `SHA256SUMS` file with the zip's
checksum.

| File | What it is | Needs |
|---|---|---|
| `which-windows.exe` | The command line, about 300 KB | The [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) or a later one. The .NET Desktop Runtime has it too |

Put it wherever you like. A folder you can change without an administrator, such as one in your own user folder, lets
it update itself. It needs no administrator to run: reading a USB drive or a mounted ISO is allowed to everyone.

## The first look

Plug in the USB drive, and double-click `which-windows.exe`. It looks at every drive, shows each one that has Windows
setup on it, and waits for a key before its window closes. Or, in a command prompt:

```
which-windows E:
```

An ISO needs mounting first: open it in Explorer (or right-click it and choose **Mount**), and it gets a drive letter
of its own. **Eject** in Explorer takes it away again.

## Updating

`which-windows --about` asks GitHub whether there's a newer version, and says so. `which-windows --update` installs it:

```
Asking GitHub for the latest version...
Version 1.0.0.1 is out. You have 1.0.0.0. What's new: https://github.com/strongthium/which-windows/releases/tag/v1.0.0.1
Update to 1.0.0.1 now? It's checked against the release's checksums first. [y/N]
```

It downloads the zip, checks it against the release's `SHA256SUMS`, and puts the new program in the place of the old
one, which steps aside as `which-windows.exe.old` and is deleted the next time it starts. `--yes` installs without
asking, for a script. If the program's folder needs an administrator to change, it says so, and gives the releases'
page to download from by hand.

The checksums come with the release, so they catch a damaged download, not a tampered release. GitHub is asked only
by `--about` and `--update`: `api.github.com` sees that the question came from your address, and which program and
version asked.

[Contents](README.md) · [The command line](command-line.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <b>Which Windows</b> · <a href="https://github.com/strongthium/word-link">Word Link</a><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
