using Gtk;
using Homelab.HealthChecker.Models;
using Homelab.HealthChecker.Services;

namespace Homelab.HealthChecker.Widgets;

public class PreferencesDialog : Dialog
{
    private readonly AppSettings _settings;

    private readonly SpinButton _refreshSpin;
    private readonly CheckButton _startMinimizedChk;
    private readonly CheckButton _minimizeToTrayChk;

    public PreferencesDialog(AppSettings settings) : base()
    {
        _settings = settings;

        // HeaderBar
        var hb = new HeaderBar { Title = "Preferences", ShowCloseButton = true };

        var btnSave = new Button("Save");
        btnSave.Clicked += (_, _) => Save();
        hb.PackEnd(btnSave);

        Titlebar = hb;

        // Content
        var area = ContentArea;
        area.BorderWidth = 12;
        area.Spacing = 12;

        // == General section ==
        area.PackStart(SectionHeader("General"), false, false, 0);

        var generalGrid = new Grid { ColumnSpacing = 10, RowSpacing = 8 };

        _refreshSpin = new SpinButton(5, 24 * 60 * 60, 60)
            { Value = Clamp(_settings.Prefs.RefreshSeconds, 5, 24 * 60 * 60) };
        _refreshSpin.Numeric = true;
        _refreshSpin.WidthChars = 6;
        _refreshSpin.Changed += (s, e) => { _settings.Prefs.RefreshSeconds = (int)_refreshSpin.Value; };

        _startMinimizedChk = new CheckButton("Start minimized")
        {
            Active = _settings.Prefs.StartMinimized
        };
        _startMinimizedChk.Toggled += (s, e) => { _settings.Prefs.StartMinimized = _startMinimizedChk.Active; };

        _minimizeToTrayChk = new CheckButton("Minimize to tray")
        {
            Active = _settings.Prefs.MinimizeToTray
        };
        _minimizeToTrayChk.Toggled += (s, e) => { _settings.Prefs.MinimizeToTray = _minimizeToTrayChk.Active; };

        generalGrid.Attach(new Label("Refresh interval (seconds):") { Xalign = 0 }, 0, 0, 1, 1);
        generalGrid.Attach(_refreshSpin, 1, 0, 1, 1);
        generalGrid.Attach(_startMinimizedChk, 0, 1, 2, 1);
        generalGrid.Attach(_minimizeToTrayChk, 0, 2, 2, 1);
        
        area.PackStart(generalGrid, false, false, 0);

        // sizing & show
        SetDefaultSize(520, 320);
        ShowAll();
    }

    private static Label SectionHeader(string text) => new($"<b>{GLib.Markup.EscapeText(text)}</b>")
        { UseMarkup = true, Xalign = 0 };

    private static int Clamp(int v, int min, int max) => Math.Max(min, Math.Min(max, v));

    private void Save() => SettingsStore.Save(_settings);
}