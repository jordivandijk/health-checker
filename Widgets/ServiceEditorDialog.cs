using Gtk;
using Homelab.HealthChecker.Models;
using Homelab.HealthChecker.Models.Enums;

namespace Homelab.HealthChecker.Widgets;

public class ServiceEditorDialog : Dialog
{
    private readonly Entry _name;
    private readonly Entry _url;
    private readonly CheckButton _enabled;
    private readonly ComboBoxText _type;

    private ServiceEditorDialog(Window parent, ServiceConfig? svc) : base()
    {
        TransientFor = parent;
        Modal = true;

        var header = new HeaderBar
        {
            Title = svc == null ? "Add Service" : "Edit Service",
            ShowCloseButton = true
        };
        
        Titlebar = header;

        AddButton("Cancel", ResponseType.Cancel);
        AddButton(svc == null ? "Add" : "Save", ResponseType.Ok);

        var box = (Box)ContentArea;
        box.BorderWidth = 12;
        box.Spacing = 8;

        _name = new Entry { PlaceholderText = "Display name" };
        _url = new Entry { PlaceholderText = "https://example.com/health" };
        _enabled = new CheckButton("Enabled") { Active = true };

        _type = new ComboBoxText();
        _type.AppendText("Ping"); // index 0
        _type.AppendText("Endpoint"); // index 1
        _type.Active = 0; // default ping

        if (svc != null)
        {
            _name.Text = svc.Name;
            _url.Text = svc.Url;
            _enabled.Active = svc.Enabled;
            _type.Active = (int)svc.Type; // enum -> index (0 or 1)
        }

        box.PackStart(new Label("Name:"), false, false, 0);
        box.PackStart(_name, false, false, 0);
        box.PackStart(new Label("URL:"), false, false, 0);

        box.PackStart(_url, false, false, 0);

        box.PackStart(new Label("Type:"), false, false, 0);
        box.PackStart(_type, false, false, 0);

        box.PackEnd(_enabled, false, false, 0);


        SetDefaultSize(420, 420);
        ShowAll();
    }

    public static (bool ok, ServiceConfig value) RunTransient(Window parent, ServiceConfig? existing)
    {
        using var dlg = new ServiceEditorDialog(parent, existing);
        var resp = (ResponseType)dlg.Run();
        var ok = resp == ResponseType.Ok;

        var value = new ServiceConfig
        {
            Name = dlg._name.Text?.Trim() ?? "",
            Url = dlg._url.Text?.Trim() ?? "",
            Enabled = dlg._enabled.Active,
            Type = (ServiceType)Math.Max(0, dlg._type.Active) // 0=Ping, 1=Endpoint
        };
        return (ok, value);
    }
}