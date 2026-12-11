using System.Globalization;

namespace SpotifyTaskbarWidget;

internal static class L
{
    private static string LangSetting => (global::SpotifyTaskbarWidget.WidgetSettings.Shared.Language ?? "auto").Trim().ToLowerInvariant();
    public static bool Pl => LangSetting == "pl" || (LangSetting == "auto" && CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("pl", StringComparison.OrdinalIgnoreCase));

    public const string AppTitle = "Taskbar Widget for Spotify";

    public static string MoveWidget => Pl ? "Przesuń widget" : "Move widget";
    public static string MoveWidgetTip => Pl ? "Przeciągnij widget gdzie chcesz; odznacz, aby zablokować pozycję" : "Drag the widget wherever you want; untick to lock it in place";
    public static string ResetAutoPos => Pl ? "Przywróć pozycję automatyczną" : "Reset to automatic position";
    public static string MonitorMenu => Pl ? "Monitor" : "Monitor";
    public static string MonitorPrimary => Pl ? "Główny" : "Primary";
    public static string MonitorN(int n) => Pl ? $"Monitor {n}" : $"Monitor {n}";
    public static string MonitorHint => Pl ? "Pasek zadań jest tylko na jednym ekranie. Aby przenieść widget na inny monitor, włącz\n\"Pokazuj mój pasek zadań na wszystkich ekranach\"\nw Ustawienia → Personalizacja → Pasek zadań" : "There's only a taskbar on one screen. To move the widget, enable\n\"Show my taskbar on all displays\"\nin Settings → Personalization → Taskbar";
    public static string SizeMenu => Pl ? "Rozmiar" : "Size";
    public static string OpacityMenu => Pl ? "Jasność" : "Brightness";
    public static string SizeSmall => Pl ? "Mały" : "Small";
    public static string SizeNormal => Pl ? "Normalny" : "Normal";
    public static string SizeLarge => Pl ? "Duży" : "Large";
    public static string ButtonsMenu => Pl ? "Przyciski" : "Buttons";
    public static string BtnLike => Pl ? "Dodaj do ulubionych (+)" : "Add to favorites (+)";
    public static string BtnShuffle => Pl ? "Losowo" : "Shuffle";
    public static string BtnPlay => Pl ? "Odtwarzaj/Pauza" : "Play/Pause";
    public static string BtnPrev => Pl ? "Poprzedni" : "Previous";
    public static string BtnNext => Pl ? "Następny" : "Next";
    public static string BtnRepeat => Pl ? "Powtarzanie" : "Repeat";
    public static string BtnVolume => Pl ? "Głośność" : "Volume";
    public static string ProgressBar => Pl ? "Pasek postępu" : "Progress bar";
    public static string ScrollTitleOnce => Pl ? "Przewiń tytuł tylko raz" : "Scroll title only once";
    public static string ShowLauncher => Pl ? "Pokaż przycisk otwarcia Spotify" : "Show button to open Spotify";
    public static string ShowLauncherTip => Pl ? "Gdy Spotify jest zamknięte, pokaż przycisk otwarcia zamiast ukrywać widget" : "When Spotify is closed, show a button to open it instead of hiding the widget";
    public static string AutoStart => Pl ? "Uruchamiaj z Windowsem" : "Start with Windows";
    public static string OpenSpotify => Pl ? "Otwórz Spotify" : "Open Spotify";
    public static string CheckUpdates => Pl ? "Sprawdź aktualizacje" : "Check for updates";
    public static string Donate => Pl ? "Wesprzyj projekt ☕" : "Support the project ☕";
    public static string Exit => Pl ? "Zamknij" : "Quit";
    public static string LanguageMenu => Pl ? "Język" : "Language";
    public static string LanguageAuto => Pl ? "Automatyczny" : "Automatic";
    public static string LanguagePl => Pl ? "Polski" : "Polish";
    public static string LanguageEn => "English";

    public static string TipPrev => Pl ? "Poprzedni" : "Previous";
    public static string TipPlayPause => Pl ? "Odtwarzaj/Pauza" : "Play/Pause";
    public static string TipNext => Pl ? "Następny" : "Next";
    public static string TipVolume => Pl ? "Głośność Spotify" : "Spotify volume";
    public static string TipRepeat => Pl ? "Powtarzanie" : "Repeat";
    public static string TipShuffle => Pl ? "Losowo" : "Shuffle";
    public static string TipShuffleOn => Pl ? "Losowo włączone" : "Shuffle on";
    public static string TipShuffleSmart => Pl ? "Smart Shuffle włączone" : "Smart Shuffle on";
    public static string TipLikeAdd => Pl ? "Dodaj do ulubionych Spotify" : "Add to your Spotify favorites";
    public static string TipLiked => Pl ? "Już jest w ulubionych" : "Already in your favorites";
    public static string TipLikeUnknown => Pl ? "Ulubione: Spotify pokazuje ten stan tylko przy otwartej aplikacji (kliknij, aby dodać)" : "Favorites: Spotify only reports this while its app is open (click to add)";
    public static string NothingPlaying => Pl ? "nic nie jest odtwarzane" : "nothing playing";
    public static string TipOpenSpotify => Pl ? "Otwórz Spotify" : "Open Spotify";

    public static string UpdateAvailable(Version v) => Pl ? $"⬤ Aktualizuj do v{v}" : $"⬤ Update to v{v}";
    public static string UpdateLatest(Version v) => Pl ? $"Masz najnowszą wersję (v{v})." : $"You're on the latest version (v{v}).";
    public static string UpdateNotConfigured(Version v) => Pl ? $"Aktualna wersja: v{v}\n\nAutomatyczne aktualizacje nie są jeszcze skonfigurowane (brakuje repozytorium GitHub w UpdateService.cs)." : $"Current version: v{v}\n\nAutomatic updates are not configured yet (set the GitHub repository in UpdateService.cs).";
    public static string UpdatePrompt(Version latest, Version current) => Pl ? $"Dostępna jest nowa wersja v{latest} (obecna: v{current}).\n\nZaktualizować teraz? Widget uruchomi się ponownie sam." : $"New version v{latest} is available (current: v{current}).\n\nUpdate now? The widget will restart itself.";
    public static string UpdateError(string message) => Pl ? "Nie udało się sprawdzić aktualizacji: " + message : "Could not check for updates: " + message;

    // Library / settings texts
    public static string LibraryTitle => "Spotify";
    public static string LibrarySubtitle => "Now Playing • Alexo_77747";
    public static string BasedOnMechanic => "Project based on MechanicWB";
    public static string ClosePanel => Pl ? "Zamknij panel" : "Close panel";
    public static string Settings => Pl ? "Ustawienia" : "Settings";
    public static string SpotifyAccount => Pl ? "Konto Spotify" : "Spotify account";
    public static string ConnectedAccount => Pl ? "Konto połączone • token zapisany lokalnie" : "Account connected • token saved locally";
    public static string NotLoggedIn => Pl ? "Nie zalogowano" : "Not logged in";
    public static string ClientIdLabel => "Client ID • Spotify Developer Dashboard";
    public static string RedirectLabel => "Redirect URI: http://127.0.0.1:8888/callback";
    public static string Login => Pl ? "Zaloguj" : "Log in";
    public static string Logout => Pl ? "Wyloguj" : "Log out";
    public static string Dashboard => "Dashboard";
    public static string PlaybackWithoutDesktop => Pl ? "Odtwarzanie bez aplikacji desktopowej" : "Playback without the desktop app";
    public static string PlaybackWithoutDesktopDesc => Pl ? "Wybierz urządzenie Spotify Connect, np. Soloist. Możesz też użyć oficjalnego Web Playera." : "Choose a Spotify Connect device, for example Soloist. You can also use the official Web Player.";
    public static string WidgetSettingsLabel => Pl ? "Ustawienia wyglądu i autostartu" : "Appearance and startup settings";
    public static string SoloistGuide => Pl ? "Soloist – instrukcja" : "Soloist guide";
    public static string WebPlayer => "Web Player";
    public static string LanguageChoice => Pl ? "Język" : "Language";
    public static string MyLibrary => Pl ? "Biblioteka" : "Library";
    public static string Tracks => Pl ? "Utwory" : "Tracks";
    public static string Playlists => Pl ? "Playlisty" : "Playlists";
    public static string Search => Pl ? "Szukaj" : "Search";
    public static string SearchPlaceholder => Pl ? "Czego chcesz posłuchać?" : "What do you want to listen to?";
    public static string PlayOn => Pl ? "ODTWARZAJ NA" : "PLAY ON";
    public static string Refresh => Pl ? "Odśwież" : "Refresh";
    public static string NoActiveDevice => Pl ? "Brak aktywnego urządzenia" : "No active device";
    public static string DeviceTooltip => Pl ? "Urządzenie odtwarzające" : "Playback device";
    public static string ShowMore => Pl ? "Pokaż więcej" : "Show more";
    public static string SearchHint => Pl ? "Wpisz nazwę utworu, wykonawcy lub playlisty" : "Type a song, artist or playlist name";
    public static string LoggingIn => Pl ? "Zaloguj się w przeglądarce…" : "Log in using your browser…";
    public static string LoginCanceled => Pl ? "Logowanie anulowane lub przekroczono limit czasu." : "Login was canceled or timed out.";
    public static string LoggedOut => Pl ? "Wylogowano." : "Logged out.";
    public static string SignInToLibrary => Pl ? "Zaloguj się, aby zobaczyć bibliotekę." : "Log in to view your library.";
    public static string TypeNameAndEnter => Pl ? "Wpisz nazwę i naciśnij Enter." : "Type a name and press Enter.";
    public static string Loading => Pl ? "Ładowanie…" : "Loading…";
    public static string NoResults => Pl ? "Brak wyników." : "No results.";
    public static string Results(int n) => Pl ? $"Wyniki: {n}" : $"Results: {n}";
    public static string PlayOnDevice => Pl ? "Odtwórz na wybranym urządzeniu" : "Play on selected device";
    public static string OpenInWebPlayer => Pl ? "Otwórz w oficjalnym Spotify Web Player" : "Open in the official Spotify Web Player";
    public static string Selected(string name) => Pl ? "Wybrano: " + name : "Selected: " + name;
    public static string UseOpenButton => Pl ? " Możesz użyć przycisku ↗." : " You can use the ↗ button.";
    public static string NoDevices => Pl ? "Brak urządzeń. Uruchom Soloist lub Web Player." : "No devices. Start Soloist or the Web Player.";
    public static string AddToQueue => Pl ? "Dodaj do kolejki" : "Add to queue";
    public static string AddedToQueue(string name) => Pl ? "Dodano do kolejki: " + name : "Added to queue: " + name;
    public static string QueueTracksOnly => Pl ? "Do kolejki można dodać pojedyncze utwory." : "Only individual tracks can be queued.";
    public static string QueueError => Pl ? "Nie udało się dodać do kolejki: " : "Could not add to queue: ";
}
