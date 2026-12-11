using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SpotifyTaskbarWidget;

internal sealed record CatalogItem(string Name, string Detail, string Uri, string Image, string Url);
internal sealed record ConnectDevice(string Id, string Name, bool Active);
internal sealed record ConnectState(TrackInfo Track, string Artwork, string Repeat, int? Volume, string ItemUri);
internal sealed class SpotifyConnectApi
{
    public const string Redirect = "http://127.0.0.1:8888/callback";
    private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpotifyTaskbarWidgetPlus");
    private static readonly string TokenFile = Path.Combine(Folder, "account.dat");
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(15) };
    public static SpotifyConnectApi Shared { get; } = new();
    private readonly SemaphoreSlim _auth = new(1,1);
    private string _client = "", _refresh = "", _access = "";
    private DateTime _expires;
    public bool Connected => _refresh.Length > 0;
    public string ClientId => _client;
    public string? SelectedDevice { get; set; }
    private DateTime _retryAfter;
    private SpotifyConnectApi()
    {
        try {
            var bytes = ProtectedData.Unprotect(File.ReadAllBytes(TokenFile), null, DataProtectionScope.CurrentUser);
            using var doc = JsonDocument.Parse(bytes);
            _client = Str(doc.RootElement, "client"); _refresh = Str(doc.RootElement, "refresh");
        } catch { }
    }
    private void Save()
    {
        Directory.CreateDirectory(Folder);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new { client = _client, refresh = _refresh });
        File.WriteAllBytes(TokenFile + ".tmp", ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser));
        File.Move(TokenFile + ".tmp", TokenFile, true);
    }
    public async Task LogoutAsync()
    {
        await _auth.WaitAsync();
        try { _refresh = _access = ""; _expires = default; SelectedDevice = null; File.Delete(TokenFile); }
        finally { _auth.Release(); }
    }
    private static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');
    private static JsonElement ParseJsonBody(string body, string context)
    {
        try { using var doc = JsonDocument.Parse(body); return doc.RootElement.Clone(); }
        catch (JsonException ex) { Diag.Log("Spotify returned non-JSON data: " + context + " / " + ex.GetType().Name); throw new InvalidOperationException(L.Pl ? "Spotify zwróciło nieprawidłową odpowiedź. Spróbuj ponownie." : "Spotify returned an invalid response. Please try again."); }
    }
    private static string Query(Dictionary<string,string> values) => string.Join("&", values.Select(p => Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value)));
    public static void Open(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    public async Task LoginAsync(string client, CancellationToken ct)
    {
        client = client.Trim();
        if (!Regex.IsMatch(client, "^[a-fA-F0-9]{32}$")) throw new InvalidOperationException("Wpisz poprawny Client ID (32 znaki).");
        await _auth.WaitAsync(ct);
        try {
            string verifier = B64(RandomNumberGenerator.GetBytes(48)), state = B64(RandomNumberGenerator.GetBytes(32));
            string challenge = B64(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
            using var listener = new TcpListener(IPAddress.Loopback, 8888); listener.Start();
            Open("https://accounts.spotify.com/authorize?" + Query(new() {
                ["client_id"] = client, ["response_type"] = "code", ["redirect_uri"] = Redirect,
                ["code_challenge_method"] = "S256", ["code_challenge"] = challenge, ["state"] = state,
                ["scope"] = "playlist-read-private playlist-read-collaborative user-read-playback-state user-modify-playback-state user-library-modify"
            }));
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct); deadline.CancelAfter(TimeSpan.FromMinutes(3));
            string code;
            while (true) {
                using var conn = await listener.AcceptTcpClientAsync(deadline.Token);
                using var stream = conn.GetStream();
                using var perRequest = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token); perRequest.CancelAfter(TimeSpan.FromSeconds(5));
                try {
                    var line = new StringBuilder(); var one = new byte[1];
                    while(line.Length < 8192) { if(await stream.ReadAsync(one, perRequest.Token)==0 || one[0]==10) break; if(one[0]!=13) line.Append((char)one[0]); }
                    var parts=line.ToString().Split(' ');
                    var q=new Dictionary<string,string>();
                    if(parts.Length>=2 && parts[0]=="GET" && parts[1].StartsWith("/callback?",StringComparison.Ordinal))
                        foreach(var entry in parts[1][10..].Split('&')) { var kv=entry.Split('=',2); if(kv.Length==2)q[WebUtility.UrlDecode(kv[0])]=WebUtility.UrlDecode(kv[1]); }
                    bool valid=q.TryGetValue("state",out var returnedState) && returnedState==state;
                    bool ok=valid && q.TryGetValue("code",out var returnedCode) && !string.IsNullOrEmpty(returnedCode);
                    byte[] text=Encoding.UTF8.GetBytes(ok?"Spotify: otrzymano autoryzacje. Wroc do widzetu.":"Nieprawidlowa lub anulowana autoryzacja.");
                    byte[] header=Encoding.ASCII.GetBytes("HTTP/1.1 "+(valid?"200 OK":"400 Bad Request")+"\r\nContent-Type: text/plain; charset=utf-8\r\nCache-Control: no-store\r\nConnection: close\r\nContent-Length: "+text.Length+"\r\n\r\n");
                    try { await stream.WriteAsync(header,perRequest.Token); await stream.WriteAsync(text,perRequest.Token); } catch(IOException) { }
                    if(!valid)continue;
                    if(!ok)throw new InvalidOperationException("Logowanie anulowane przez Spotify.");
                    code=q["code"];break;
                } catch(IOException) { } catch(OperationCanceledException) when(!deadline.IsCancellationRequested) { }
            }
            var data = await Exchange(new() { ["grant_type"] = "authorization_code", ["client_id"] = client, ["code"] = code, ["redirect_uri"] = Redirect, ["code_verifier"] = verifier }, ct);
            if (Str(data,"refresh_token").Length == 0) throw new InvalidOperationException("Spotify nie zwróciło tokenu odświeżania.");
            _client = client; _refresh = ""; SelectedDevice = null; ApplyToken(data); Save();
        } finally { _auth.Release(); }
    }
    private static async Task<JsonElement> Exchange(Dictionary<string,string> form, CancellationToken ct)
    {
        using var resp = await Http.PostAsync("https://accounts.spotify.com/api/token", new FormUrlEncodedContent(form), ct);
        if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"Autoryzacja Spotify: HTTP {(int)resp.StatusCode}. Sprawdź Client ID lub zaloguj się ponownie.");
        return ParseJsonBody(await resp.Content.ReadAsStringAsync(ct), "authorizing");
    }
    private void ApplyToken(JsonElement data)
    {
        _access = Str(data,"access_token");
        string next = Str(data,"refresh_token"); if(next.Length > 0) _refresh = next;
        _expires = DateTime.UtcNow.AddSeconds(Math.Max(0, Num(data,"expires_in")-60));
        if (_access.Length == 0) throw new InvalidOperationException("Brak tokenu Spotify.");
    }
    private async Task<string> TokenAsync(string? rejected = null)
    {
        await _auth.WaitAsync();
        try {
            if (!Connected) throw new InvalidOperationException("Najpierw zaloguj się do Spotify.");
            if (_access.Length > 0 && DateTime.UtcNow < _expires && _access != rejected) return _access;
            ApplyToken(await Exchange(new() { ["grant_type"] = "refresh_token", ["refresh_token"] = _refresh, ["client_id"] = _client }, CancellationToken.None));
            Save(); return _access;
        } finally { _auth.Release(); }
    }
    private async Task<JsonElement> ApiAsync(HttpMethod method, string path, object? payload = null)
    {
        if (DateTime.UtcNow < _retryAfter) throw new InvalidOperationException("Limit Spotify. Spróbuj ponownie za chwilę.");
        string token = await TokenAsync();
        for (int attempt = 0; attempt < 2; attempt++) {
            using var req = new HttpRequestMessage(method, "https://api.spotify.com/v1/" + path);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (payload != null) req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var resp = await Http.SendAsync(req);
            if (resp.StatusCode == HttpStatusCode.Unauthorized && attempt == 0) { token = await TokenAsync(token); continue; }
            if ((int)resp.StatusCode == 429) { _retryAfter = DateTime.UtcNow.Add(resp.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(30)); throw new InvalidOperationException("Limit zapytań Spotify. Spróbuj później."); }
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException($"Spotify HTTP {(int)resp.StatusCode}. Sprawdź Premium, dostęp aplikacji i aktywne urządzenie.");
            string body = await resp.Content.ReadAsStringAsync();
            if (resp.StatusCode == HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(body)) return default;
            if (method != HttpMethod.Get) return default;
            return ParseJsonBody(body, path);
        }
        throw new InvalidOperationException("Zaloguj się ponownie.");
    }
    internal static JsonElement Get(JsonElement j, string key) => j.ValueKind == JsonValueKind.Object && j.TryGetProperty(key,out var v) ? v : default;
    internal static string Str(JsonElement j,string key) => Get(j,key) is var v && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
    internal static int Num(JsonElement j,string key) => Get(j,key) is var v && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n) ? n : 0;
    internal static bool Bool(JsonElement j,string key) => Get(j,key).ValueKind == JsonValueKind.True;
    private static IEnumerable<JsonElement> Items(JsonElement j) => j.ValueKind == JsonValueKind.Array ? j.EnumerateArray().ToArray() : Array.Empty<JsonElement>();
    private static string Cover(JsonElement j) => Items(Get(j,"images")).Select(x => Str(x,"url")).FirstOrDefault() ?? "";
    private static string Artist(JsonElement j) => string.Join(", ", Items(Get(j,"artists")).Select(x=>Str(x,"name")));
    private static CatalogItem ToItem(JsonElement j, bool track) => new(Str(j,"name"), track ? Artist(j) : "Playlista · " + Str(Get(j,"owner"),"display_name"), Str(j,"uri"), track ? Cover(Get(j,"album")) : Cover(j), Str(Get(j,"external_urls"),"spotify"));
    public async Task<(List<CatalogItem> Items, bool More)> BrowseAsync(string query, string kind, int offset)
    {
        const int limit = 10;
        bool mine = kind == "mine";
        var j = await ApiAsync(HttpMethod.Get, mine ? $"me/playlists?limit={limit}&offset={offset}" : $"search?q={Uri.EscapeDataString(query)}&type={kind}&limit={limit}&offset={offset}");
        var page = mine ? j : Get(j, kind + "s");
        return (Items(Get(page,"items")).Select(x=>ToItem(x,kind=="track")).Where(x=>x.Uri.Length > 0).ToList(), Str(page,"next").Length>0);
    }
    public async Task<List<ConnectDevice>> DevicesAsync()
    {
        var j = await ApiAsync(HttpMethod.Get,"me/player/devices");
        return Items(Get(j,"devices")).Where(x=> !Bool(x,"is_restricted") && Str(x,"id").Length>0).Select(x=>new ConnectDevice(Str(x,"id"),Str(x,"name"),Bool(x,"is_active"))).ToList();
    }
    public async Task PlayAsync(CatalogItem item)
    {
        var devices = await DevicesAsync();
        var target = SelectedDevice != null ? devices.FirstOrDefault(x=>x.Id==SelectedDevice) : devices.FirstOrDefault(x=>x.Active);
        if (target == null) throw new InvalidOperationException("Wybierz dostępne urządzenie lub uruchom odtwarzacz (np. Soloist).");
        object body = item.Uri.StartsWith("spotify:track:") ? new { uris = new[]{item.Uri} } : new { context_uri = item.Uri };
        await ApiAsync(HttpMethod.Put,"me/player/play?device_id="+Uri.EscapeDataString(target.Id),body);
    }
    public async Task AddToQueueAsync(CatalogItem item)
    {
        if (!Regex.IsMatch(item.Uri, "^spotify:track:[A-Za-z0-9]+$"))
            throw new InvalidOperationException(L.QueueTracksOnly);
        var devices = await DevicesAsync();
        var target = SelectedDevice != null
            ? devices.FirstOrDefault(x => x.Id == SelectedDevice)
            : devices.FirstOrDefault(x => x.Active);
        if (target == null) throw new InvalidOperationException(L.NoDevices);
        await ApiAsync(HttpMethod.Post, "me/player/queue?uri=" + Uri.EscapeDataString(item.Uri)
            + "&device_id=" + Uri.EscapeDataString(target.Id));
    }
    public async Task<ConnectState?> StateAsync()
    {
        var j = await ApiAsync(HttpMethod.Get,"me/player"); var item = Get(j,"item");
        if (item.ValueKind != JsonValueKind.Object || Str(item,"name").Length==0) return null;
        string name=Str(item,"name"), artist=Artist(item);
        if (artist.Length==0) artist=Str(Get(item,"show"),"name");
        var dev=Get(j,"device"); int? vol=Get(dev,"volume_percent").ValueKind==JsonValueKind.Number ? Num(dev,"volume_percent") : null;
        string art=Cover(Get(item,"album")); if(art.Length==0) art=Cover(item);
        return new(new TrackInfo(name,artist,Bool(j,"is_playing"),Bool(j,"shuffle_state"),TimeSpan.FromMilliseconds(Num(j,"progress_ms")),TimeSpan.FromMilliseconds(Num(item,"duration_ms")),DateTime.UtcNow),art,Str(j,"repeat_state"),vol,Str(item,"uri"));
    }
    public Task SaveItemAsync(string uri) => ApiAsync(HttpMethod.Put,"me/library?uris="+Uri.EscapeDataString(uri));
    public Task CommandAsync(string command, string arg="") => command switch {
        "play" or "pause" => ApiAsync(HttpMethod.Put,"me/player/"+command),
        "next" or "previous" => ApiAsync(HttpMethod.Post,"me/player/"+command),
        "seek" => ApiAsync(HttpMethod.Put,"me/player/seek?position_ms="+arg),
        "shuffle" => ApiAsync(HttpMethod.Put,"me/player/shuffle?state="+arg),
        "repeat" => ApiAsync(HttpMethod.Put,"me/player/repeat?state="+arg),
        "volume" => ApiAsync(HttpMethod.Put,"me/player/volume?volume_percent="+arg),
        _ => throw new ArgumentException("Unknown command")
    };
    public static async Task<byte[]?> ArtAsync(string url)
    {
        if (!Uri.TryCreate(url,UriKind.Absolute,out var uri) || uri.Scheme!="https" || !(uri.Host=="i.scdn.co" || uri.Host.EndsWith(".scdn.co",StringComparison.Ordinal) || uri.Host=="mosaic.scdn.co" || uri.Host.EndsWith(".spotifycdn.com",StringComparison.Ordinal))) return null;
        try { using var res=await Http.GetAsync(uri); if(!res.IsSuccessStatusCode || res.Content.Headers.ContentLength > 8_000_000) return null; var bytes=await res.Content.ReadAsByteArrayAsync(); return bytes.Length<=8_000_000 ? bytes : null; } catch { return null; }
    }
}
