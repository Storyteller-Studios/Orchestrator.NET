using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media.Imaging;
using Orchestrator.NET.API;
using Orchestrator.NET.Models;
using Orchestrator.NET.Models.Bases;
using Orchestrator.NET.Models.Commands;
using Orchestrator.NET.Models.Events;
using Orchestrator.NET.Models.Events.PlaybackUpdates;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.WebSockets;
using System.Reactive.Disposables;
using System.Threading.Tasks;

namespace Orchestrator.NET.WinUI.Demo;

public sealed record QueueEntry(string Title, string Artist, string Duration);

public sealed partial class PlayerViewModel : ObservableObject, IDisposable
{
    private readonly DispatcherQueue _dispatcher;
    private readonly DispatcherQueueTimer _clock;
    private readonly DispatcherQueueTimer _seekDelay;
    private readonly DispatcherQueueTimer _volumeDelay;
    private SoloistWebSocketClient? _client;
    private IDisposable? _subscriptions;
    private string? _trackUri;
    private double _positionAnchor;
    private long _positionTimestamp;
    private double _speed;
    private bool _scrubbing;
    private bool _seekEdited;
    private double _positionSeconds;
    private double _volume;

    public PlayerViewModel(DispatcherQueue dispatcher)
    {
        _dispatcher = dispatcher;
        _clock = dispatcher.CreateTimer();
        _clock.Interval = TimeSpan.FromMilliseconds(200);
        _clock.Tick += (_, _) => UpdatePosition();

        _seekDelay = dispatcher.CreateTimer();
        _seekDelay.Interval = TimeSpan.FromMilliseconds(180);
        _seekDelay.IsRepeating = false;
        _seekDelay.Tick += (_, _) => _ = CommitSeekAsync();

        _volumeDelay = dispatcher.CreateTimer();
        _volumeDelay.Interval = TimeSpan.FromMilliseconds(160);
        _volumeDelay.IsRepeating = false;
        _volumeDelay.Tick += (_, _) => _ = SendAsync(new SoloistSetVolumeCommand { Volume = (int)Volume });

        ToggleConnectionCommand = new AsyncRelayCommand(ToggleConnectionAsync);
        PlayPauseCommand = new AsyncRelayCommand(() => SendAsync(CanPause ? new SoloistPauseCommand() : new SoloistPlayCommand()), () => CanControl);
        PreviousCommand = new AsyncRelayCommand(() => SendAsync(new SoloistSkipPrevCommand()), () => CanControl);
        NextCommand = new AsyncRelayCommand(() => SendAsync(new SoloistSkipNextCommand()), () => CanControl);
    }

    [ObservableProperty] public partial string Endpoint { get; set; } = "ws://127.0.0.1:9090";
    [ObservableProperty] public partial string ConnectionStatus { get; set; } = "Not connected";
    [ObservableProperty] public partial string ErrorText { get; set; } = string.Empty;
    [ObservableProperty] public partial string TrackTitle { get; set; } = "Nothing playing";
    [ObservableProperty] public partial string TrackArtist { get; set; } = string.Empty;
    [ObservableProperty] public partial string AlbumTitle { get; set; } = string.Empty;
    [ObservableProperty] public partial string DeviceName { get; set; } = string.Empty;
    [ObservableProperty] public partial BitmapImage? Cover { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConnectionButtonText), nameof(CanEditEndpoint))]
    public partial bool IsConnected { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEditEndpoint))]
    public partial bool IsConnecting { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DurationText), nameof(CanSeek))]
    public partial double DurationSeconds { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlaybackLabel), nameof(PlayPauseGlyph), nameof(PlayPauseLabel))]
    public partial string PlaybackStatus { get; set; } = "idle";

    [ObservableProperty] public partial string QueueEmptyText { get; set; } = "Connect and sign in to Spotify to see upcoming tracks.";

    public ObservableCollection<QueueEntry> Queue { get; } = new();
    public IAsyncRelayCommand ToggleConnectionCommand { get; }
    public IAsyncRelayCommand PlayPauseCommand { get; }
    public IAsyncRelayCommand PreviousCommand { get; }
    public IAsyncRelayCommand NextCommand { get; }

    public string ConnectionButtonText => IsConnected ? "Disconnect" : "Connect";
    public bool CanEditEndpoint => !IsConnected && !IsConnecting;
    public bool CanControl => IsConnected && _loggedIn;
    public bool CanSeek => CanControl && DurationSeconds > 0;
    public string ElapsedText => FormatTime(PositionSeconds);
    public string DurationText => FormatTime(DurationSeconds);
    public string VolumeText => $"{Volume:0}%";
    public string PlayPauseGlyph => CanPause ? "\uE769" : "\uE768";
    public string PlayPauseLabel => CanPause ? "Pause" : "Play";
    public string PlaybackLabel => PlaybackStatus switch
    {
        "playing" => "Playing",
        "paused" => "Paused",
        "buffering" => "Buffering",
        _ => "Idle"
    };

    private bool _loggedIn;
    private bool CanPause => PlaybackStatus is "playing" or "buffering";

    public double PositionSeconds
    {
        get => _positionSeconds;
        set
        {
            if (!CanSeek || !SetPosition(value))
                return;

            _seekEdited = true;
            if (!_scrubbing)
                Restart(_seekDelay);
        }
    }

    public double Volume
    {
        get => _volume;
        set
        {
            if (CanControl && SetVolume(Math.Round(value)))
                Restart(_volumeDelay);
        }
    }

    partial void OnIsConnectedChanged(bool value) => UpdateControls();

    public void BeginSeek()
    {
        _scrubbing = CanSeek;
        _seekDelay.Stop();
    }

    public void EndSeek()
    {
        if (!_scrubbing)
            return;

        _scrubbing = false;
        if (_seekEdited)
            _ = CommitSeekAsync();
    }

    private async Task ToggleConnectionAsync()
    {
        ErrorText = string.Empty;
        if (_client is { } existing && IsConnected)
        {
            IsConnecting = true;
            IsConnected = false;
            ConnectionStatus = "Disconnecting…";
            try
            {
                await existing.CloseAsync().WaitAsync(TimeSpan.FromSeconds(3));
            }
            catch (Exception error)
            {
                ErrorText = error.Message;
            }
            finally
            {
                FinishConnection("Not connected");
            }

            return;
        }

        if (!Uri.TryCreate(Endpoint.Trim(), UriKind.Absolute, out var endpoint) || endpoint.Scheme is not ("ws" or "wss"))
        {
            ErrorText = "Enter a valid WebSocket address starting with ws:// or wss://.";
            return;
        }

        ReleaseClient();
        IsConnecting = true;
        ConnectionStatus = "Connecting…";
        var client = new SoloistWebSocketClient(endpoint);
        _client = client;
        _subscriptions = new CompositeDisposable(
            client.Events.Subscribe(message => Dispatch(client, () => ApplyEvent(message)),
                error => Dispatch(client, () => ErrorText = $"Could not parse a Soloist event. {error.Message}")),
            client.Disconnections.Subscribe(info => Dispatch(client, () =>
            {
                if (IsConnected)
                {
                    ErrorText = info.Exception?.Message ?? info.CloseStatusDescription ?? string.Empty;
                    SetDisconnected("Disconnected");
                }
            })));

        try
        {
            await client.ConnectAsync();
            if (_client != client)
                return;

            IsConnecting = false;
            IsConnected = client.State == WebSocketState.Open;
            ConnectionStatus = IsConnected ? LoginStatus() : "Disconnected";
            if (CanControl)
                await RefreshAsync();
        }
        catch (Exception error)
        {
            if (_client == client)
            {
                ErrorText = error.Message;
                FinishConnection("Connection failed");
            }
        }
    }

    private async Task RefreshAsync()
    {
        await SendAsync(new SoloistGetStateCommand());
        await SendAsync(new SoloistGetQueueCommand { Limit = 30 });
    }

    private void ApplyEvent(SoloistEventBase message)
    {
        switch (message)
        {
            case SoloistAuthState auth:
                bool loginChanged = _loggedIn != auth.LoggedIn;
                _loggedIn = auth.LoggedIn;
                DeviceName = auth.DeviceName;
                UpdateControls();
                if (IsConnected)
                    ConnectionStatus = LoginStatus();
                if (loginChanged && CanControl)
                    _ = RefreshAsync();
                if (!auth.LoggedIn)
                    ResetPlayback();
                break;
            case SoloistPlaybackState state:
                UpdateTrack(state.Item);
                ApplyStatus(state.Status);
                SyncPosition(state.Position);
                ApplyVolume(state.Volume);
                break;
            case SoloistTrackChanged track:
                UpdateTrack(track.Item);
                break;
            case SoloistPlaybackChanged playback:
                ApplyStatus(playback.Status);
                break;
            case SoloistPositionSync sync:
                SyncPosition(sync.Position);
                break;
            case SoloistVolumeChanged volume:
                ApplyVolume(volume.Volume);
                break;
            case SoloistDeviceChanged device:
                DeviceName = device.DeviceName;
                break;
            case SoloistQueueChanged queue:
                Queue.Clear();
                foreach (var entry in queue.Upcoming)
                    Queue.Add(new QueueEntry(TitleOf(entry.Item) ?? "Unknown track", ArtistOf(entry.Item), FormatTime(LengthOf(entry.Item))));
                QueueEmptyText = Queue.Count == 0 ? "No upcoming tracks." : string.Empty;
                break;
            case SoloistError error:
                ErrorText = error.Message;
                break;
        }
    }

    private void UpdateTrack(SoloistEntity item)
    {
        if (_trackUri != item.Uri || string.IsNullOrEmpty(item.Uri))
            ResetTimeline();

        _trackUri = item.Uri;
        var parent = item.Decorations.Get<SoloistParent>()?.Entity;
        TrackTitle = TitleOf(item) ?? (string.IsNullOrEmpty(item.EntityType) ? "Nothing playing" : "Unknown track");
        TrackArtist = ArtistOf(item);
        AlbumTitle = TitleOf(parent) ?? string.Empty;
        DurationSeconds = LengthOf(item);
        var coverUri = CoverOf(item) ?? CoverOf(parent);
        if (Cover?.UriSource != coverUri)
            Cover = coverUri is null ? null : new BitmapImage(coverUri) { DecodePixelWidth = 720 };
    }

    private void ApplyStatus(string status)
    {
        if (PlaybackStatus != status)
        {
            AnchorAt(CurrentPosition(), status == "playing" ? 1 : 0);
            PlaybackStatus = status;
        }

        if (status == "playing")
            _clock.Start();
        else
            _clock.Stop();

        UpdatePosition();
    }

    private void SyncPosition(SoloistPosition position)
    {
        double elapsed = position.TimestampMs > 0
            ? Math.Max(0, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - position.TimestampMs) / 1000d
            : 0;
        AnchorAt(position.PositionMs / 1000d + elapsed * position.Speed, position.Speed);
        UpdatePosition();
    }

    private void AnchorAt(double seconds, double speed)
    {
        _positionAnchor = seconds;
        _positionTimestamp = Stopwatch.GetTimestamp();
        _speed = speed;
    }

    private double CurrentPosition()
    {
        double seconds = _positionAnchor + (PlaybackStatus == "playing" ? Stopwatch.GetElapsedTime(_positionTimestamp).TotalSeconds * _speed : 0);
        return Math.Clamp(seconds, 0, DurationSeconds > 0 ? DurationSeconds : double.MaxValue);
    }

    private void UpdatePosition()
    {
        if (!_scrubbing && !_seekEdited)
            SetPosition(Math.Floor(CurrentPosition()));
    }

    private async Task CommitSeekAsync()
    {
        _seekDelay.Stop();
        _seekEdited = false;
        if (!CanSeek)
            return;

        double seconds = Math.Clamp(PositionSeconds, 0, DurationSeconds);
        AnchorAt(seconds, _speed);
        await SendAsync(new SoloistSeekCommand { PositionMs = (long)Math.Round(seconds * 1000) });
    }

    private bool SetPosition(double seconds)
    {
        if (!SetProperty(ref _positionSeconds, seconds, nameof(PositionSeconds)))
            return false;

        OnPropertyChanged(nameof(ElapsedText));
        return true;
    }

    private void ApplyVolume(int volume)
    {
        if (!_volumeDelay.IsRunning)
            SetVolume(Math.Clamp(volume, 0, 100));
    }

    private bool SetVolume(double volume)
    {
        if (!SetProperty(ref _volume, volume, nameof(Volume)))
            return false;

        OnPropertyChanged(nameof(VolumeText));
        return true;
    }

    private async Task SendAsync(SoloistCommandBase command)
    {
        if (!CanControl || _client is not { } client)
            return;

        try
        {
            await client.SendCommandAsync(command);
        }
        catch (Exception error)
        {
            if (_client == client)
                ErrorText = error.Message;
        }
    }

    private void UpdateControls()
    {
        OnPropertyChanged(nameof(CanControl));
        OnPropertyChanged(nameof(CanSeek));
        PlayPauseCommand.NotifyCanExecuteChanged();
        PreviousCommand.NotifyCanExecuteChanged();
        NextCommand.NotifyCanExecuteChanged();
    }

    private string LoginStatus() => _loggedIn ? "Connected" : "Connected. Waiting for Spotify sign-in.";

    private void Dispatch(SoloistWebSocketClient client, Action action) => _dispatcher.TryEnqueue(() =>
    {
        if (_client == client)
            action();
    });

    private void SetDisconnected(string status)
    {
        IsConnected = false;
        IsConnecting = false;
        _loggedIn = false;
        ConnectionStatus = status;
        DeviceName = string.Empty;
        ResetPlayback();
    }

    private void FinishConnection(string status)
    {
        ReleaseClient();
        SetDisconnected(status);
    }

    private void ResetTimeline()
    {
        _scrubbing = false;
        _seekEdited = false;
        _seekDelay.Stop();
        AnchorAt(0, PlaybackStatus == "playing" ? _speed : 0);
        SetPosition(0);
    }

    private void ResetPlayback()
    {
        PlaybackStatus = "idle";
        _clock.Stop();
        _volumeDelay.Stop();
        ResetTimeline();
        _trackUri = null;
        TrackTitle = "Nothing playing";
        TrackArtist = string.Empty;
        AlbumTitle = string.Empty;
        Cover = null;
        DurationSeconds = 0;
        SetVolume(0);
        Queue.Clear();
        QueueEmptyText = "Connect and sign in to Spotify to see upcoming tracks.";
    }

    private void ReleaseClient()
    {
        _subscriptions?.Dispose();
        _subscriptions = null;
        _client?.Dispose();
        _client = null;
    }

    public void Dispose() => FinishConnection("Not connected");

    private static void Restart(DispatcherQueueTimer timer)
    {
        timer.Stop();
        timer.Start();
    }

    private static string? TitleOf(SoloistEntity? item) => item?.Decorations.Get<SoloistIdentity>()?.Name;
    private static double LengthOf(SoloistEntity item) => Math.Max(0, item.Decorations.Get<SoloistPlayback>()?.DurationMs ?? 0) / 1000d;
    private static string ArtistOf(SoloistEntity item) => string.Join(" · ", item.Decorations.Get<SoloistCreators>()?
        .Select(creator => TitleOf(creator.Entity)).Where(name => !string.IsNullOrWhiteSpace(name)) ?? []);

    private static Uri? CoverOf(SoloistEntity? item)
    {
        var covers = item?.Decorations.Get<SoloistVisualIdentity>()?.Cover;
        if (covers is null)
            return null;

        foreach (var cover in covers.OrderBy(image => image.Size switch { "large" => 0, "xlarge" => 1, "default" => 2, _ => 3 }))
        {
            if (Uri.TryCreate(cover.Url, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
                return uri;
        }

        return null;
    }

    private static string FormatTime(double seconds)
    {
        var time = TimeSpan.FromSeconds(seconds);
        return time.ToString(time.TotalHours >= 1 ? @"h\:mm\:ss" : @"m\:ss");
    }
}
