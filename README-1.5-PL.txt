NOW PLAYING SPOTIFY PLUS 1.5.0 — wersja testowa

Uruchom launcher EXE (Windows x64, potrzebne .NET 8 SDK i internet podczas pierwszej kompilacji).
Alternatywnie wypakuj ZIP i uruchom BUILD.cmd. Jeśli kompilacja nie przejdzie, launcher otworzy build-log.txt.
Zamknij poprzednią instancję widżetu przed uruchomieniem; obie używają tej samej blokady pojedynczej instancji.

Nowości:
- Przycisk listy otwiera zakotwiczony panel WPF Popup nad widżetem, bez osobnego okna aplikacji i bez zamykania po utracie fokusu.
- Osobny przycisk ustawień otwiera ustawienia konta i urządzenia. Ustawienia wyglądu i autostartu są dostępne również w menu widżetu.
- Głośnik otwiera suwak, ponowne kliknięcie zamyka. Nie zamyka się już po odsunięciu kursora. Spotify Connect reguluje głośność aktywnego urządzenia, lokalne Spotify korzysta z UI Automation lub miksera Windows.
- Przycisk + korzysta z Spotify Web API w trybie Connect; wymaga ponownego logowania, by uzyskać user-library-modify.
- Poprawiono kolejność inicjalizacji zapisanego konta oraz rezerwację miejsca na przyciski panelu.
- Przy ciasnym pasku układ nadal przechodzi w tryb kompaktowy; przy bardzo małym obszarze może pojawić się nad paskiem. Pełny ekran i autoukrywanie paska są obsługiwane jak w bazowym projekcie.

Odtwarzanie przez Spotify Connect wymaga Premium oraz aktywnego urządzenia (np. Web Player lub Soloist). Nie wszystkie urządzenia pozwalają zmieniać głośność. API może odrzucić operacje ze względu na dostęp aplikacji lub urządzenie.

Nie przeprowadzono kompilacji WPF ani testów w Windows. Launcher jest osobnym skompilowanym programem Go, nie gotowym binarium WPF. Kod bazuje na przesłanym projekcie i zachowuje LICENSE.
