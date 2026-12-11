@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo Zainstaluj .NET 8 SDK x64 z https://dotnet.microsoft.com/download/dotnet/8.0
 pause
 exit /b 1
)
dotnet publish SpotifyTaskbarWidget.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%~dp0publish"
if errorlevel 1 (
 echo Blad kompilacji. Skopiuj komunikat bledu.
 pause
 exit /b 1
)
echo Gotowe: publish\SpotifyTaskbarWidgetPlus.exe
start "" "%~dp0publish\SpotifyTaskbarWidgetPlus.exe"
