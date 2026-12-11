using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using Windows.Graphics;

namespace Orchestrator.NET.WinUI.Demo;

public sealed partial class MainWindow : Window
{
    public PlayerViewModel ViewModel { get; }

    public MainWindow()
    {
        ViewModel = new PlayerViewModel(DispatcherQueue);
        InitializeComponent();
        AppWindow.TitleBar.PreferredTheme = TitleBarTheme.Dark;
        LayoutRoot.SizeChanged += (_, args) => ArrangePlayer(args.NewSize.Width, args.NewSize.Height);
        PositionSlider.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler((_, _) => ViewModel.BeginSeek()), true);
        var endSeek = new PointerEventHandler((_, _) => ViewModel.EndSeek());
        PositionSlider.AddHandler(UIElement.PointerReleasedEvent, endSeek, true);
        PositionSlider.AddHandler(UIElement.PointerCanceledEvent, endSeek, true);
        PositionSlider.AddHandler(UIElement.PointerCaptureLostEvent, endSeek, true);
        Closed += (_, _) => ViewModel.Dispose();
    }

    private void SizeWindow(object sender, RoutedEventArgs args)
    {
        var root = (FrameworkElement)sender;
        root.Loaded -= SizeWindow;
        double scale = root.XamlRoot.RasterizationScale;
        var workArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
        AppWindow.Resize(new SizeInt32(
            Math.Min((int)(1050 * scale), workArea.Width - 32),
            Math.Min((int)(760 * scale), workArea.Height - 32)));
    }

    private void ArrangePlayer(double width, double height)
    {
        bool sideBySide = width >= 800;
        QueueColumn.Width = sideBySide ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        Grid.SetRow(QueuePanel, sideBySide ? 0 : 1);
        Grid.SetColumn(QueuePanel, sideBySide ? 1 : 0);
        QueuePanel.Margin = new Thickness(sideBySide ? 16 : 0, 0, 0, 0);

        bool largeCover = sideBySide && height >= 660;
        AlbumFrame.Width = AlbumFrame.Height = largeCover ? 252 : 136;
        Grid.SetColumnSpan(AlbumFrame, largeCover ? 2 : 1);
        Grid.SetRow(TrackInfo, largeCover ? 2 : 1);
        Grid.SetColumn(TrackInfo, largeCover ? 0 : 1);
        Grid.SetColumnSpan(TrackInfo, largeCover ? 2 : 1);
        TrackInfo.Margin = new Thickness(largeCover ? 0 : 16, 0, 0, 0);
    }
}
