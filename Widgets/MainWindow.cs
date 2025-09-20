using GLib;
using Gtk;
using Homelab.HealthChecker.Models;
using Homelab.HealthChecker.Services;
using Homelab.HealthChecker.Services.Interfaces;
using Application = Gtk.Application;
using Timeout = GLib.Timeout;

namespace Homelab.HealthChecker.Widgets
{
    public class MainWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly HealthCheckView _healthView;
        private uint _checkTimerId = 0;
        private ITrayService _tray;
        private readonly string _version;

        public MainWindow(AppSettings settings, string version) 
            : base("Homelab health checker")
        {
            _version = version;
            _settings = settings;
            _tray = new TrayService(
                ShowMain, 
                Application.Quit,
                RunOnce,
                ShowAboutDialog);

            // window basics
            SetDefaultSize(500, 700);
            
            DeleteEvent += (o, e) =>
            {
                if (_settings.Prefs.MinimizeToTray)
                {
                    e.RetVal = true; // cancel the default destroy
                    Hide();          // hide to tray instead
                }
                else
                {
                    _tray?.Dispose();
                    Application.Quit();
                }
            };

            // == HeaderBar + menu ==
            var header = new HeaderBar
            {
                Title = "Homelab health checker",
                ShowCloseButton = true
            };

            var menu = new MainMenu();
            menu.PreferencesRequested += (s, e) =>
            {
                using var dlg = new PreferencesDialog(_settings);
                dlg.Run();
                RestartAutoChecks();
            };
            menu.AboutRequested += (s, e) => ShowAboutDialog();
            
            header.PackEnd(menu);
            Titlebar = header;

            // == Main content ==
            var content = new Box(Orientation.Vertical, 12) { BorderWidth = 12 };
            _healthView = new HealthCheckView();
            
            // listen for health changes
            _healthView.OverallHealthChanged += ok => _tray.Update(ok);

            // action buttons (keep your current UX)
            var btnCheck = new Button("Check status");
            btnCheck.Clicked += (_, _) => _healthView.RunChecks(_settings);

            var btnManage = new Button("Manage services");
            btnManage.Clicked += (_, _) =>
            {
                using var dlg = new ServicesManagerDialog(this, _settings);
                dlg.Run();
            };

            content.PackStart(_healthView, true, true, 0);
            content.PackEnd(btnCheck, false, false, 0);
            content.PackEnd(btnManage, false, false, 0);

            Add(content);
            ShowAll();

            // optional: kick off auto checks now (comment out if you want manual only)
            StartAutoChecks();
        }

        // ---- Auto-checks timer ----
        private void StartAutoChecks()
        {
            RunOnce();
            if (_checkTimerId != 0)
            {
                Source.Remove(_checkTimerId);
                _checkTimerId = 0;
            }

            _checkTimerId = Timeout.Add((uint)_settings.Prefs.RefreshSeconds * 1000, () =>
            {
                RunOnce();
                return true; // repeat
            });
        }

        private void RestartAutoChecks()
        {
            if (_checkTimerId != 0)
            {
                Source.Remove(_checkTimerId);
                _checkTimerId = 0;
            }
            StartAutoChecks();
        }

        private void RunOnce()
        {
            // ensure it runs in main loop without freezing UI
            Idle.Add(() =>
            {
                _healthView.RunChecks(_settings);
                return false;
            });
        }

        // ---- Helpers ----
        private void ShowInfoDialog(string text)
        {
            using var d = new MessageDialog(this, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, text);
            d.Run();
        }
        
        private void ShowErrorDialog(string text)
        {
            using var d = new MessageDialog(this, DialogFlags.Modal, MessageType.Error, ButtonsType.Ok, text);
            d.Run();       
        }

        private void ShowAboutDialog()
        {
            ShowInfoDialog($"Homelab health checker\n\nby Jordi van Dijk\n\nVersion: {_version}");
        }

        private void ShowMain()
        {
            Show();
            Activate();
        }
    }
}
