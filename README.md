# 🟢 Now Playing Spotify Plus

**Your music. Your taskbar. Full control.**

![Platform](https://img.shields.io/badge/Platform-Windows%2011-0078D4?style=for-the-badge&logo=windows)
![Version](https://img.shields.io/badge/Version-1.8.6-1ED760?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)
![Spotify](https://img.shields.io/badge/Spotify-Integration-1ED760?style=for-the-badge&logo=spotify)

## 📖 About

Now Playing Spotify Plus is a modern, open-source Spotify companion widget designed for the Windows taskbar.

Access your favorite music, browse playlists, search for songs and control playback directly from your desktop without constantly switching between applications.

The widget combines a Spotify-inspired interface with customizable taskbar integration, providing convenient access to your music.

## ✨ Features

### 🎵 Music controls

- Play and pause music
- Skip to the next or previous track
- Shuffle and repeat controls
- Add tracks to favorites
- Add songs to the playback queue
- Adjustable volume slider
- Interactive playback progress bar
- Track title and artist information
- Album artwork

### 🔎 Music discovery

- Search for songs and artists
- Search for Spotify playlists
- Browse your personal playlist library
- Display playlist and album covers
- Play tracks directly from search results
- Add individual tracks to your queue
- Browse music without opening Spotify Desktop

### 🎨 Modern interface

- Spotify-inspired dark design
- Official-style Spotify iconography
- Green accent colors
- Rounded interface elements
- Custom green scrollbars
- Automatically expanding playlist panel
- Smooth hover effects
- Dedicated settings button
- Compact taskbar layout

### ⚙️ Customization

- Automatic taskbar positioning
- Manual widget positioning
- Adjustable widget size
- Adjustable brightness and opacity
- Customizable playback buttons
- Optional playback progress bar
- Multiple monitor support
- Automatic startup with Windows
- Polish and English language support
- Automatic language detection

### 🔐 Spotify integration

- Spotify Web API integration
- OAuth 2.0 authorization with PKCE
- No Client Secret required
- Locally stored, Windows-protected authentication tokens
- Spotify Connect device selection
- Spotify Web Player support

## 📥 Download

Download the latest available release:

**[Download Now Playing Spotify Plus](https://github.com/Alexo77747/NowPlaying-Spotify-Plus/releases/latest)**

## 💻 System requirements

| Requirement | Details |
|---|---|
| Operating system | Windows 11 |
| Architecture | x64 |
| Framework | .NET 8 SDK |
| Internet connection | Required for Spotify API features |
| Spotify account | Required for account integration |
| Spotify Premium | Required for personal API integration and API playback controls |
| Client ID | Required for Spotify API access |
| Windhawk | Not required |

## 🚀 Installation

1. Download and install the [.NET 8 SDK for Windows x64](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).
2. Open the [Releases page](https://github.com/Alexo77747/NowPlaying-Spotify-Plus/releases).
3. Download the latest launcher EXE.
4. Close any previous version of the widget.
5. Run the downloaded launcher.
6. Wait for the initial compilation to finish.
7. The widget should appear on your Windows taskbar.

**Note:** The current launcher compiles the application locally on first launch. This is an experimental release.

.NET 8 is the framework targeted by this version, but it has reached end of support. Migration to a supported .NET version is recommended for future releases.

## 🔑 Spotify account setup

1. Open the [Spotify Developer Dashboard](https://developer.spotify.com/dashboard).
2. Sign in to your Spotify account.
3. Select **Create app**.
4. Enter the following information:

| Field | Value |
|---|---|
| App name | Now Playing Spotify Plus |
| App description | Spotify Taskbar Widget for Windows |
| Redirect URI | `http://127.0.0.1:8888/callback` |
| API / SDK | Web API |

5. Save your application.
6. Open the application settings.
7. Copy your Client ID.
8. Open the widget settings.
9. Paste your Client ID.
10. Click **Log in**.
11. Authorize the application in your browser.

Your Spotify password is not required inside the widget.

## 🎧 Playback without Spotify Desktop

The widget allows you to browse your library and search for music without running the Spotify desktop application.

For actual music playback, an available Spotify Connect playback device is required.

Supported alternatives include:

- [Spotify Web Player](https://open.spotify.com/)
- [Spotify Soloist](https://developer.spotify.com/personal/documentation/soloist/tutorials/getting-started), configured separately
- Other compatible Spotify Connect devices

The widget controls playback but does not independently stream or decode Spotify audio.

## 🖱️ How to use

Hover over the taskbar widget to open the music library. Move your cursor away to close it automatically.

| Control | Function |
|---|---|
| Play / Pause | Control playback |
| Previous | Play the previous track |
| Next | Play the next track |
| Shuffle | Enable or disable shuffle |
| Repeat | Change repeat mode |
| Favorites | Save the current track |
| Volume | Open the volume slider |
| Library | Browse playlists
