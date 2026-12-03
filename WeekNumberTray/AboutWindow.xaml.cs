using System.Reflection;
using System.Windows;

namespace WeekNumberTray;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        VersionText.Text = $"Version {DescribeVersion()},";
    }

    // The copyright and Buy Me a Coffee links open in the default browser.
    private void OnLink(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // No browser registered; nothing more to do.
        }
        e.Handled = true;
    }

    /// <summary>The version and short commit, from the "1.0.3+abcdef..." the SDK stamps into the build.</summary>
    private static string DescribeVersion()
    {
        string full = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
        string[] parts = full.Split('+');
        if (parts.Length < 2)
            return parts[0];
        return $"{parts[0]} · {parts[1][..Math.Min(7, parts[1].Length)]}";
    }

    private void OnOk(object sender, RoutedEventArgs e) => Close();
}
