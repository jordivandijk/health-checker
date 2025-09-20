using Gtk;

namespace Homelab.HealthChecker.Widgets;

public class WidgetHelper(Window window)
{
    public void ShowInfoDialog(string text)
    {
        using var d = new MessageDialog(window, DialogFlags.Modal, MessageType.Info, ButtonsType.Ok, text);
        d.Run();
    }
}