<div align="center">

# 🎧 Now Playing Spotify Plus – Spotify Taskbar Widget for Windows 11

### Your music. Your taskbar. Your rules.

A free, open-source Spotify taskbar widget for Windows 11.
Control your music, browse playlists and enjoy a customizable player without leaving your desktop.

[![Download](https://img.shields.io/badge/DOWNLOAD-Spotify%20Plus-1ED760?style=for-the-badge&logo=github&logoColor=white)](https://github.com/Alexo77747/NowPlaying-Spotify-Plus/releases)

![Windows](https://img.shields.io/badge/Windows-11-0078D4?logo=windows)
![License](https://img.shields.io/badge/License-MIT-blue)
![Release](https://img.shields.io/github/v/release/Alexo77747/NowPlaying-Spotify-Plus?include_prereleases)
![Downloads](https://img.shields.io/github/downloads/Alexo77747/NowPlaying-Spotify-Plus/total)
![Stars](https://img.shields.io/github/stars/Alexo77747/NowPlaying-Spotify-Plus)

[Features](#features) · [Installation](#installation) · [Spotify Setup](#spotify-setup) · [Soloist](#background-playback-with-soloist)

<img src="docs/images/taskbar-player.png" alt="Taskbar playback controls" width="456">

</div>

## Why Spotify Plus?

Why switch windows just to change a song? Keep your music within reach while gaming, working or browsing.

No Windhawk required.

## Screenshots

<div align="center">
<img src="docs/images/favorite-artists.png" alt="Favorite artists" width="300">
<img src="docs/images/recent-tracks.png" alt="Recently played tracks" width="300">
</div>

*Screenshots from earlier development builds. The latest releases include an updated navigation layout and integrated Soloist controls.*

## Features

- 🎵 Play, pause, skip, shuffle, repeat, volume and seek controls.
- 🔍 Live search, playlists, liked songs and playback queue.
- 📚 Favorite artists, recently played tracks and listening statistics.
- 📌 Playlist management and pinned playlists.
- 🎨 Dynamic artwork colors, custom accents and compact mode.
- 🎚️ Optional system audio level visualizer.
- ⌨️ Global shortcuts, sleep timer and optional notifications.
- 🎧 Integrated Spotify Soloist background playback.
- 🔄 Windows startup and GitHub update checks.
- 🌍 English and Polish support.

## Installation

1. Install the [.NET 8 SDK (Windows x64)](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Open [GitHub Releases](https://github.com/Alexo77747/NowPlaying-Spotify-Plus/releases).
3. Download the EXE launcher.
4. Close any previous version and run the launcher.
5. The launcher builds the widget locally on first startup; an internet connection is required.
### ⚠️ Windows SmartScreen

Windows may display a **"Windows protected your PC"** warning when launching the widget because the executable is not digitally signed.

If you downloaded the application from the official GitHub Releases page and trust the file:

1. Click **More info** (Więcej informacji).
2. Click **Run anyway** (Uruchom mimo to).
3. The application should start normally.

You do not need to disable Windows Defender or SmartScreen. Always download the application from the official repository and verify the file before running it.
**Requirements:** Windows 11 x64, .NET 8 SDK for current launcher-based releases, internet access and Spotify Premium for API playback controls.

## Spotify Setup

1. Open the [Spotify Developer Dashboard](https://developer.spotify.com/dashboard).
2. Sign in and create a Web API application.
3. Set the redirect URI to `http://127.0.0.1:8888/callback`.
4. Save the app and copy its Client ID.
5. Open widget settings, paste the Client ID and select **Log in**.
6. Authorize the app in your browser.

Availability depends on Spotify API access and account permissions.

## Background Playback with Soloist

Soloist is optional and lets you play music without keeping Spotify Desktop open.

1. Download Soloist using the [official setup guide](https://developer.spotify.com/personal/documentation/soloist/tutorials/getting-started).
2. Extract it and obtain your personal Soloist API key.
3. In widget settings, select `soloist.exe`, save your API key and enable background mode.
4. Start Soloist and select **Spotify Widget** in Spotify Connect.

The widget supports automatic startup and optional restart after failure.

Spotify Premium is required. Never share your API key.

## Troubleshooting

If the widget fails to start, check the installed SDK and the build log.

If playback fails, refresh the device list and check the selected Spotify Connect device.

For login issues, verify your Client ID and redirect URI.

[Report a bug or suggest a feature](https://github.com/Alexo77747/NowPlaying-Spotify-Plus/issues).

## Development Status

The project is under active development. Experimental releases may contain bugs and require further Windows testing.

## Support the Project

If you enjoy the widget, star the repository or share it with friends!

[![Ko-fi](https://img.shields.io/badge/Support%20on-Ko--fi-FF5E5B?style=for-the-badge&logo=kofi&logoColor=white)](https://ko-fi.com/alexo_77747)

## Credits & License

Developed by **Alexo_77747**.

Based on [MechanicWB's Now Playing Taskbar Widget](https://github.com/mechanicwb2-hub/now-playing-taskbar-widget).

Licensed under MIT. Original copyright and license notices are preserved.

This is an independent project and is not affiliated with Spotify AB.

---

<div align="center">

**Made for music lovers. Built for Windows. 💚**

</div>
