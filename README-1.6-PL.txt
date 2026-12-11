NOW PLAYING SPOTIFY PLUS 1.6.0 — wersja testowa
Modyfikacja: Alexo_77747 | https://ko-fi.com/alexo_77747
Oryginalny projekt: MechanicWB (MIT, plik LICENSE).

- Najedź na widżet: biblioteka otwiera się po około 160 ms.
- Przesuń kursor na panel: pozostaje otwarty. Po opuszczeniu obu obszarów zamyka się po około 420 ms. Czas zależy od timera interfejsu.
- Logowanie, rozwinięta lista urządzeń i ustawienia otwarte zębatką nie są automatycznie zamykane przez najechanie/odjechanie. Zamknij ustawienia przyciskiem X lub Esc.
- Ciemne pola tekstowe, lista urządzeń i jej rozwijane elementy; podpowiedź wyszukiwania, poprawione odstępy.
- Menu Support the project prowadzi do Ko-fi Alexo_77747; zachowano informację o autorze bazowym i licencję MIT.
- Zachowano logowanie, wyszukiwanie, sterowanie, suwak głośności i playlisty z wersji 1.5.

Zamknij poprzednią instancję. Uruchom launcher, który przy pierwszym uruchomieniu kompiluje WPF lokalnie przez .NET 8 SDK x64. Potrzebny internet do przywrócenia pakietów. Alternatywnie wypakuj ZIP i uruchom BUILD.cmd. W przypadku błędu launcher otworzy build-log.txt.
Spotify Connect wymaga Premium i aktywnego urządzenia Spotify, np. Web Player lub Soloist. Nie jest samodzielnym dekoderem Spotify.
Sprawdzono składnię XML XAML i nazwy procedur zdarzeń; kompilacja launchera Go dla win-x64. Nie wykonano kompilacji WPF ani testów interfejsu w Windows.
