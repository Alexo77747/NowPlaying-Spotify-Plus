using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SpotifyTaskbarWidget;

public partial class SpotifyLibraryWindow : UserControl
{
    private readonly SpotifyConnectApi _api = SpotifyConnectApi.Shared;
    private CancellationTokenSource _life = new();
    private string _kind="mine", _query="";
    private int _offset, _generation;
    private bool _busy, _deviceLoading, _hasMore;
    private readonly SemaphoreSlim _covers = new(4,4);
    internal Action? ClosePanel;
    internal Action? OpenWidgetSettings;
    internal Action<bool>? PinSettings;
    internal bool IsInteracting => !LoginButton.IsEnabled || DeviceBox.IsDropDownOpen || IsMouseCaptureWithin;
    private DateTime _lastLoaded = DateTime.MinValue;
    private DateTime _lastDevices = DateTime.MinValue;
    public SpotifyLibraryWindow()
    {
        InitializeComponent(); ClientIdBox.Text=_api.ClientId; RefreshLanguage(); UpdateAccount(); SetKind("mine");
        PreviewKeyDown += (_,e)=> { if(e.Key==Key.Escape) { e.Handled=true; ClosePanel?.Invoke(); } };
    }
    internal async void ShowMode(bool settings)
    {
        UpdateAccount(); SetSettings(settings || !_api.Connected);
        if (_api.Connected) {
            if (DateTime.UtcNow-_lastDevices > TimeSpan.FromSeconds(30)) await Devices();
            if (!settings && !_busy && (Results.Children.Count==0 || DateTime.UtcNow-_lastLoaded > TimeSpan.FromSeconds(60))) await Load(true);
        }
    }
    internal void CancelPending() { _generation++; _busy=false; _lastLoaded=DateTime.MinValue; _life.Cancel(); _life=new CancellationTokenSource(); }
    private void SetSettings(bool visible)
    {
        SettingsScroll.Visibility=SettingsBox.Visibility=visible?Visibility.Visible:Visibility.Collapsed;
        BrowseHeader.Visibility=ResultScroll.Visibility=visible?Visibility.Collapsed:Visibility.Visible;
        DevicePanel.Visibility=Visibility.Visible;
        MoreButton.Visibility=visible || !_hasMore ? Visibility.Collapsed : Visibility.Visible;
    }

    internal void RefreshLanguage()
    {
        TitleText.Text = L.LibraryTitle;
        SubtitleText.Text = L.LibrarySubtitle;
        SpotifyAccountTitle.Text = L.SpotifyAccount;
        ClientIdLabelText.Text = L.ClientIdLabel;
        RedirectText.Text = L.RedirectLabel;
        LoginButton.Content = L.Login;
        LogoutButton.Content = L.Logout;
        DashboardButton.Content = L.Dashboard;
        PlaybackTitle.Text = L.PlaybackWithoutDesktop;
        PlaybackDescription.Text = L.PlaybackWithoutDesktopDesc;
        WidgetSettingsButton.Content = L.WidgetSettingsLabel;
        SoloistButton.Content = L.SoloistGuide;
        WebButton.Content = L.WebPlayer;
        LanguageTitle.Text = L.LanguageChoice;
        LangAutoButton.Content = L.LanguageAuto;
        LangPlButton.Content = L.LanguagePl;
        LangEnButton.Content = L.LanguageEn;
        MineButton.Content = L.MyLibrary;
        TracksButton.Content = L.Tracks;
        PlaylistsButton.Content = L.Playlists;
        SearchPlaceholderText.Text = L.SearchPlaceholder;
        QueryBox.ToolTip = L.SearchHint;
        PlayOnText.Text = L.PlayOn;
        RefreshDevicesButton.Content = L.Refresh;
        DeviceBox.ToolTip = L.DeviceTooltip;
        MoreButton.Content = L.ShowMore;
        AttributionText.Text = L.BasedOnMechanic;
        CloseButton.ToolTip = L.ClosePanel;
        SettingsButton.ToolTip = L.Settings;
        SearchButton.Content = L.Search;
        RefreshLanguageButtons();
        UpdateAccount();
    }

    private void RefreshLanguageButtons()
    {
        string lang = (WidgetSettings.Shared.Language ?? "auto").Trim().ToLowerInvariant();
        if (lang != "pl" && lang != "en") lang = "auto";
        var normal = new SolidColorBrush(Color.FromRgb(40,40,40));
        void Mark(Button button, bool selected)
        {
            button.Background = selected ? new SolidColorBrush(Color.FromRgb(30,215,96)) : normal;
            button.Foreground = selected ? Brushes.Black : Brushes.White;
        }
        Mark(LangAutoButton, lang == "auto");
        Mark(LangPlButton, lang == "pl");
        Mark(LangEnButton, lang == "en");
    }

    private void SetLanguage(string lang)
    {
        WidgetSettings.Shared.Language = lang;
        WidgetSettings.Shared.Save();
        RefreshLanguage();
    }
    internal void FitHeight(double workAreaHeight) => Height=Math.Min(560, Math.Max(280, workAreaHeight-24));
    private void Close_Click(object sender,RoutedEventArgs e)=>ClosePanel?.Invoke();
    private void WidgetSettings_Click(object sender,RoutedEventArgs e)=>OpenWidgetSettings?.Invoke();
    private void UpdateAccount() => AccountStatus.Text=_api.Connected ? L.ConnectedAccount : L.NotLoggedIn;
    private void Settings_Click(object sender,RoutedEventArgs e) { bool settings=SettingsBox.Visibility!=Visibility.Visible || !_api.Connected; PinSettings?.Invoke(settings); ShowMode(settings); }
    private void LangAuto_Click(object sender,RoutedEventArgs e) => SetLanguage("auto");
    private void LangPl_Click(object sender,RoutedEventArgs e) => SetLanguage("pl");
    private void LangEn_Click(object sender,RoutedEventArgs e) => SetLanguage("en");
    private void Dashboard_Click(object sender,RoutedEventArgs e) => SpotifyConnectApi.Open("https://developer.spotify.com/dashboard");
    private void Soloist_Click(object sender,RoutedEventArgs e) => SpotifyConnectApi.Open("https://developer.spotify.com/personal/documentation/soloist/tutorials/getting-started");
    private void Web_Click(object sender,RoutedEventArgs e) => SpotifyConnectApi.Open("https://open.spotify.com/");
    private async void Login_Click(object sender,RoutedEventArgs e)
    {
        LoginButton.IsEnabled=false; StatusText.Text=L.LoggingIn;
        try { await _api.LoginAsync(ClientIdBox.Text,_life.Token); UpdateAccount(); PinSettings?.Invoke(false); SetSettings(false); await Devices(); await Load(true); }
        catch(Exception ex) { StatusText.Text=ex is OperationCanceledException?L.LoginCanceled:ex.Message; }
        finally { LoginButton.IsEnabled=true; }
    }
    private async void Logout_Click(object sender,RoutedEventArgs e)
    { try { await _api.LogoutAsync(); _generation++; _busy=false; Results.Children.Clear(); DeviceBox.ItemsSource=null; MoreButton.Visibility=Visibility.Collapsed; UpdateAccount(); StatusText.Text=L.LoggedOut; } catch(Exception ex){StatusText.Text=ex.Message;} }
    private void SetKind(string kind)
    {
        _kind=kind;
        foreach(var pair in new[]{(MineButton,"mine"),(TracksButton,"track"),(PlaylistsButton,"playlist")}) {
            pair.Item1.Background=pair.Item2==kind?new SolidColorBrush(Color.FromRgb(30,215,96)):new SolidColorBrush(Color.FromRgb(40,40,40));
            pair.Item1.Foreground=pair.Item2==kind?Brushes.Black:Brushes.White;
        }
        QueryBox.IsEnabled=true;
    }
    private async void Mine_Click(object sender,RoutedEventArgs e){SetKind("mine");await Load(true);}
    private async void Tracks_Click(object sender,RoutedEventArgs e){SetKind("track");QueryBox.Focus();await Load(true);}
    private async void Playlists_Click(object sender,RoutedEventArgs e){SetKind("playlist");QueryBox.Focus();await Load(true);}
    private async void Search_Click(object sender,RoutedEventArgs e){if(_kind=="mine")SetKind("track");await Load(true);}
    private async void Query_KeyDown(object sender,KeyEventArgs e){if(e.Key==Key.Enter){e.Handled=true;if(_kind=="mine")SetKind("track");await Load(true);}}
    private async void More_Click(object sender,RoutedEventArgs e)=>await Load(false);
    private async Task Load(bool reset)
    {
        if(!reset&&_busy)return;
        if(reset){_generation++; _offset=0;_hasMore=false;_query=QueryBox.Text.Trim();Results.Children.Clear();MoreButton.Visibility=Visibility.Collapsed;}
        int gen=_generation;string kind=_kind,query=_query;
        if(!_api.Connected){SetSettings(true);StatusText.Text=L.SignInToLibrary;return;}
        if(kind!="mine"&&query.Length==0){StatusText.Text=L.TypeNameAndEnter;return;}
        _busy=true;MoreButton.IsEnabled=false;StatusText.Text=L.Loading;
        try {
            var page=await _api.BrowseAsync(query,kind,_offset);
            if(gen!=_generation)return;
            foreach(var item in page.Items)AddRow(item,gen);
            _offset+=10;_hasMore=page.More;_lastLoaded=DateTime.UtcNow;MoreButton.Visibility=page.More && SettingsBox.Visibility!=Visibility.Visible?Visibility.Visible:Visibility.Collapsed;
            StatusText.Text=Results.Children.Count==0?L.NoResults:L.Results(Results.Children.Count);
        }catch(Exception ex){if(gen==_generation)StatusText.Text=ex.Message;}
        finally{if(gen==_generation){_busy=false;MoreButton.IsEnabled=true;}}
    }
    private void AddRow(CatalogItem item,int gen)
    {
        var row=new Grid{Margin=new Thickness(0)};
        row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(64)});row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        var image=new Image{Width=52,Height=52,Stretch=Stretch.UniformToFill};
        var cover=new Border{Width=52,Height=52,Background=new SolidColorBrush(Color.FromRgb(50,50,50)),CornerRadius=new CornerRadius(6),Child=image,ClipToBounds=true,HorizontalAlignment=HorizontalAlignment.Left};row.Children.Add(cover);
        var text=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(6,0,8,0)};
        text.Children.Add(new TextBlock{Text=item.Name,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis});
        text.Children.Add(new TextBlock{Text=item.Detail,Foreground=new SolidColorBrush(Color.FromRgb(179,179,179)),FontSize=12,TextTrimming=TextTrimming.CharacterEllipsis});Grid.SetColumn(text,1);row.Children.Add(text);
        var controls=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
        var play=new Button{Content="▶",Background=new SolidColorBrush(Color.FromRgb(30,215,96)),Foreground=Brushes.Black,ToolTip=L.PlayOnDevice,Padding=new Thickness(12,8,12,8)};
        play.Click+=async (_,_)=>{play.IsEnabled=false;try{await _api.PlayAsync(item);StatusText.Text=L.Selected(item.Name);}catch(Exception ex){StatusText.Text=ex.Message+L.UseOpenButton;}finally{play.IsEnabled=true;}};
        var web=new Button{Content="↗",ToolTip=L.OpenInWebPlayer,Padding=new Thickness(10,8,10,8),Margin=new Thickness(0)};
        web.Click+=(_,_)=>{string[] parts=item.Uri.Split(':');if(parts.Length==3 && (parts[1]=="track"||parts[1]=="playlist") && System.Text.RegularExpressions.Regex.IsMatch(parts[2],"^[a-zA-Z0-9]+$"))SpotifyConnectApi.Open("https://open.spotify.com/"+parts[1]+"/"+parts[2]);};
        controls.Children.Add(play);
        if (item.Uri.StartsWith("spotify:track:", StringComparison.Ordinal))
        {
            var queueIcon = new Grid { Width = 18, Height = 14 };
            queueIcon.Children.Add(new Border { Width = 8, Height = 2, CornerRadius = new CornerRadius(1), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0,1,0,0) });
            queueIcon.Children.Add(new Border { Width = 8, Height = 2, CornerRadius = new CornerRadius(1), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0,0,0,0) });
            queueIcon.Children.Add(new Border { Width = 8, Height = 2, CornerRadius = new CornerRadius(1), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0,0,0,1) });
            queueIcon.Children.Add(new Border { Width = 2, Height = 8, CornerRadius = new CornerRadius(1), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0,0,1,0) });
            queueIcon.Children.Add(new Border { Width = 8, Height = 2, CornerRadius = new CornerRadius(1), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0,0,1,0) });

            var queue = new Button
            {
                Content = queueIcon,
                ToolTip = L.AddToQueue,
                Padding = new Thickness(8,8,8,8),
                Margin = new Thickness(0,0,6,0),
                MinWidth = 34,
                Height = 34
            };
            System.Windows.Automation.AutomationProperties.SetName(queue, L.AddToQueue);
            queue.Click += async (_, _) =>
            {
                queue.IsEnabled = false;
                try
                {
                    await _api.AddToQueueAsync(item);
                    if (gen == _generation) StatusText.Text = L.AddedToQueue(item.Name);
                }
                catch (Exception ex)
                {
                    if (gen == _generation) StatusText.Text = L.QueueError + ex.Message;
                }
                finally { queue.IsEnabled = true; }
            };
            controls.Children.Add(queue);
        }
        controls.Children.Add(web);Grid.SetColumn(controls,2);row.Children.Add(controls);Results.Children.Add(new Border{Background=new SolidColorBrush(Color.FromRgb(30,30,30)),CornerRadius=new CornerRadius(8),Padding=new Thickness(9),Margin=new Thickness(0,0,0,5),Child=row});
        _=LoadArt(image,item.Image,gen);
    }
    private async Task LoadArt(Image image,string url,int gen)
    {
        await _covers.WaitAsync();try{if(gen!=_generation)return;var bytes=await SpotifyConnectApi.ArtAsync(url);if(gen!=_generation||bytes==null)return;using var stream=new MemoryStream(bytes);var bmp=new BitmapImage();bmp.BeginInit();bmp.CacheOption=BitmapCacheOption.OnLoad;bmp.DecodePixelWidth=104;bmp.StreamSource=stream;bmp.EndInit();bmp.Freeze();image.Source=bmp;}catch{}finally{_covers.Release();}
    }
    private async Task Devices()
    {
        if(!_api.Connected||_deviceLoading)return;_deviceLoading=true;
        try { var devices=await _api.DevicesAsync();_lastDevices=DateTime.UtcNow;var previous=_api.SelectedDevice;DeviceBox.ItemsSource=devices;DeviceBox.SelectedItem=devices.FirstOrDefault(x=>x.Id==previous)??devices.FirstOrDefault(x=>x.Active)??devices.FirstOrDefault();_api.SelectedDevice=(DeviceBox.SelectedItem as ConnectDevice)?.Id; if(devices.Count==0)StatusText.Text=L.NoDevices; }
        catch(Exception ex){StatusText.Text=ex.Message;}finally{_deviceLoading=false;}
    }
    private async void Devices_Click(object sender,RoutedEventArgs e)=>await Devices();
    private void Device_Changed(object sender,SelectionChangedEventArgs e){if(!_deviceLoading)_api.SelectedDevice=(DeviceBox.SelectedItem as ConnectDevice)?.Id;}
}
