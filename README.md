# Live Video Wallpaper for Windows

A lightweight native **Windows 10 / 11** system-tray app written in **C# (.NET 8 WPF + Win32 `WorkerW`)** that loops any custom **MP4 / MOV / WMV** video (up to 4K) seamlessly behind your desktop icons across all monitors.

> **Interactive Tutorial Page:** https://adityatiwari-codes.github.io/windows-live-video-wallpaper/  
> **Direct Download (`.exe`):** https://github.com/adityatiwari-codes/windows-live-video-wallpaper/releases/latest

## Features

- **Single-File `.exe` — No Install Needed** — self-contained Windows x64 executable built automatically via GitHub Actions.
- **Custom Video Wallpaper** — pick any local `.mp4`, `.mov`, `.m4v`, `.wmv`, or `.avi` file and loop it seamlessly behind your desktop icons.
- **Multi-Monitor Support** — automatically spans all connected displays and adapts when monitor settings change.
- **Sleep / Wake Aware** — automatically pauses when your PC suspends and resumes cleanly on wake.
- **Clean System Tray Controls** — runs quietly in the bottom-right notification tray (no taskbar clutter):
  - Choose Video File… (or double-click tray icon)
  - Pause / Resume Wallpaper
  - Mute / Unmute Video Audio (muted by default)
  - Launch at Startup toggle
  - Quit Live Wallpaper

## Quick Install (Recommended — No Coding Needed)

1. Go to [**Releases**](https://github.com/adityatiwari-codes/windows-live-video-wallpaper/releases/latest) and download **`LiveVideoWallpaper.exe`**.
2. Move it wherever you like (e.g., `C:\Tools\LiveVideoWallpaper.exe`) and double-click to run.
   *(If Windows SmartScreen shows a prompt for an unsigned app, click **More info** → **Run anyway**.)*
3. Pick any MP4/MOV video in the file picker — it immediately starts looping behind your desktop icons!

## Build from Source (Optional)

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) on Windows:

```powershell
git clone https://github.com/adityatiwari-codes/windows-live-video-wallpaper.git
cd windows-live-video-wallpaper
.\build.ps1
.\publish\LiveVideoWallpaper.exe
```

## Usage

### 1. From the System Tray
Right-click the **Live Video Wallpaper** icon in your bottom-right Windows system tray:
- **Choose Video File…** — pick any local video; remembered automatically across restarts.
- **Pause / Resume Wallpaper** — pause or resume playback anytime.
- **Unmute / Mute Video Audio** — muted by default; toggle audio with one click.
- **Launch at Startup** — adds/removes a standard user startup entry in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.

### 2. Launch with a Specific Video via PowerShell / CMD
```powershell
.\LiveVideoWallpaper.exe --video "C:\Users\You\Videos\my-4k-wallpaper.mp4"
```

## Tips for Best 4K Results

### Converting VP9 / WebM / MKV Videos to Standard 4K H.264 MP4
Windows Media Foundation plays **H.264 (`.mp4`)** natively with hardware acceleration on every Windows 10/11 PC. If a downloaded 4K video uses VP9/AV1 and doesn't play, convert it with `ffmpeg`:

```powershell
winget install Gyan.FFmpeg
ffmpeg -i input.mp4 -c:v libx264 -crf 18 -pix_fmt yuv420p -c:a aac -b:a 192k -movflags +faststart output_4k.mp4
```

### Optional: Hide Desktop Icons for a Clean Look
Right-click anywhere on your Windows Desktop → **View** → uncheck **Show desktop icons** (no files are deleted; check it again anytime to bring them back).

## Uninstall

1. Right-click the tray icon → uncheck **Launch at Startup** → **Quit Live Wallpaper**.
2. Delete `LiveVideoWallpaper.exe`.

## License

MIT — see [LICENSE](LICENSE).
