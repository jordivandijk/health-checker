using Gtk;

namespace Homelab.HealthChecker.Widgets;

public class MainMenu : MenuButton
{
    // Expose signals so your window decides what to do
    public event EventHandler? PreferencesRequested;
    public event EventHandler? AboutRequested;

    public MainMenu()
    {
        // Icon button
        var icon = InitializeMenuIcon();
        Add(icon);
        icon.Show();

        // Popover + content
        var popover = new Popover(this);
        var box = new Box(Orientation.Vertical, 6) { BorderWidth = 8 };
        
        var btnPrefs = new Button("Preferences");
        var btnAbout = new Button("About");
        var btnQuit = new Button("Quit");
        
        box.PackStart(btnPrefs, false, false, 0);
        box.PackStart(btnAbout, false, false, 0);
        box.PackStart(new Separator(Orientation.Horizontal), false, false, 0);
        box.PackStart(btnQuit, false, false, 0);

        popover.Add(box);
        box.ShowAll();
        Popover = popover;

        // Wire clicks -> raise events (or do actions)
        btnPrefs.Clicked += (s, e) =>
        {
            popover.Hide();
            PreferencesRequested?.Invoke(this, EventArgs.Empty);
        };
        btnAbout.Clicked += (s, e) =>
        {
            popover.Hide();
            AboutRequested?.Invoke(this, EventArgs.Empty);
        };
        btnQuit.Clicked += (s, e) => Application.Quit();
    }

    private Image InitializeMenuIcon()
    {
        var icon = new Image();
        var theme = IconTheme.Default;

        if (theme != null && theme.HasIcon("open-menu-symbolic"))
        {
            icon.SetFromIconName("open-menu-symbolic", IconSize.Button);
        }
        else if (theme != null && theme.HasIcon("open-menu")) // non-symbolic fallback
        {
            icon.SetFromIconName("open-menu", IconSize.Button);
        }
        else
        {
            // last-resort: text hamburger so it's never invisible
            icon = new Image("≡");
        }

        return icon;
    }
}