using Gtk;
using Homelab.HealthChecker.Models;
using Homelab.HealthChecker.Services.Interfaces;
using Homelab.HealthChecker.Widgets;
using Action = System.Action;
// <-- needed for Action

namespace Homelab.HealthChecker.Services
{
    public sealed class TrayService : ITrayService
    {
        private readonly StatusIcon _tray;
        private readonly Menu _menu;

        public TrayService(Action onOpen, Action onQuit, Action onRunCheck, Action onAbout)
        {
            _tray = new StatusIcon();
#pragma warning disable CS0612 // Visible is obsolete in Gtk3; still works as a fallback
            _tray.Visible = true;
#pragma warning restore CS0612
            _tray.IconName = "emblem-ok-symbolic"; // default icon
            _tray.TooltipText = "Homelab health checker";

            // Left-click = open window
            _tray.Activate += (s, e) => onOpen();

            // Right-click menu
            _menu = new Menu();
            var miOpen = new MenuItem("Open");
            miOpen.Activated += (s, e) => onOpen();
            var miQuit = new MenuItem("Quit");
            miQuit.Activated += (s, e) =>
            {
                onQuit();   // your callback
                Dispose();  // optional, but keeps things clean
            };
            var miRunCheck = new MenuItem("Run checks");
            miRunCheck.Activated += (s, e) => onRunCheck();
            
            var miAbout = new MenuItem("About");
            miAbout.Activated += (s, e) => onAbout();

            _menu.Append(miOpen);
            _menu.Append(new SeparatorMenuItem());
            _menu.Append(miRunCheck);
            _menu.Append(new SeparatorMenuItem());
            _menu.Append(miAbout);
            _menu.Append(new SeparatorMenuItem());
            _menu.Append(miQuit);
            _menu.ShowAll();

            // Show popup on right-click
            _tray.PopupMenu += (o, a) =>
            {
                // GtkSharp 3 usually still exposes Popup(); if not, use PopupAtPointer(null)
                _menu.Popup();
            };
        }

        public void Update(bool allHealthy)
        {
            _tray.IconName  = allHealthy ? "emblem-ok-symbolic" : "dialog-warning-symbolic";
            _tray.TooltipText = allHealthy ? "All services healthy" : "Issues detected";
        }

        public void Dispose()
        {
#pragma warning disable CS0612
            _tray.Visible = false;
#pragma warning restore CS0612
            _menu.Dispose();
            _tray.Dispose();
        }
    }
}