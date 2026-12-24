using System.Windows;

namespace WeekNumberTray;

/// <summary>"Check for updates": asks before the app restarts to install a newer release. The work is done by <see cref="Updater"/>.</summary>
internal sealed class UpdateChecker
{
    // Public GitHub repo whose releases BuildRelease.ps1 uploads to
    internal const string RepoUrl = "https://github.com/kreaton/WeekNumberTray";

    private bool _running;

    public async Task CheckAsync()
    {
        // Clicking the menu item twice mustn't start a second check
        if (_running)
            return;
        _running = true;
        try
        {
            if (!Updater.IsAvailable)
            {
                Message("Updates are only available in the installed app.", "Update Check", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (await Updater.DownloadLatestAsync() is not { } update)
            {
                Message("No updates available.", "Update Check", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (Updater.IsAnotherCopyRunning())
            {
                Message($"Version {update.Version} is ready. It installs when you close all open copies of the app.",
                    "Update Available", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var answer = Message(
                $"Version {update.Version} is ready. Do you want to restart the app and install it now?\n\nIf you choose No, it installs when you close the app.",
                "Update Available", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes)
                return;

            // Installs once the app has closed the normal way, which also removes the tray icon
            Updater.RestartAfterInstall();
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            Message($"Update failed: {ex.Message}", "Update Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _running = false;
        }
    }

    // This app usually has no window in front, so the box gets an invisible topmost owner.
    // Without one, it could open behind whatever the user is working in.
    private static MessageBoxResult Message(string text, string caption, MessageBoxButton buttons, MessageBoxImage image)
    {
        var owner = new Window
        {
            Width = 0,
            Height = 0,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            Topmost = true,
            WindowStartupLocation = WindowStartupLocation.CenterScreen
        };
        owner.Show();
        owner.Activate();
        try
        {
            return MessageBox.Show(owner, text, caption, buttons, image);
        }
        finally
        {
            owner.Close();
        }
    }
}
