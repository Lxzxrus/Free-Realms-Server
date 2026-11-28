using System.Linq;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Launcher.Views;

public partial class Main : Window
{
    public readonly ViewModels.Main ViewModel = new();

    public Main()
    {
        DataContext = ViewModel;

        InitializeComponent();

        // Clicking the server that is already selected checks its status again (there is no separate refresh button).
        // Tunnel, so this runs before the ListBox handles the press, while the old selection is still known.
        Realms.AddHandler(PointerPressedEvent, OnRealmPointerPressed, RoutingStrategies.Tunnel);
        Realms.AddHandler(KeyDownEvent, OnRealmKeyDown, RoutingStrategies.Tunnel);
    }

    private void OnRealmPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(Realms).Properties.IsLeftButtonPressed)
            RefreshIfAlreadySelected(e.Source);
    }

    private void OnRealmKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key is Key.Enter or Key.Space)
            RefreshIfAlreadySelected(e.Source);
    }

    private void RefreshIfAlreadySelected(object? source)
    {
        var item = (source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true);

        if (item?.DataContext is ViewModels.Server server
            && ReferenceEquals(server, ViewModel.ActiveServer)
            && server.RefreshCommand.CanExecute(null))
        {
            server.RefreshCommand.Execute(null);
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        ViewModel.OnLoad();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (ViewModel.Servers.Any(s => s.IsDownloading))
        {
            e.Cancel = true;
            App.AddNotification(App.GetText("Text.Downloading.OnClose"), true);
        }
        else
        {
            base.OnClosing(e);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            App.CancelPopup();
            e.Handled = true;

            return;
        }

        base.OnKeyDown(e);
    }
}
