using Gtk;
using Homelab.HealthChecker.Models;
using Homelab.HealthChecker.Models.Enums;
using Homelab.HealthChecker.Services;

namespace Homelab.HealthChecker.Widgets;

public class HealthCheckView : Box
{
    private readonly HealthService _healthService;

    private readonly ListStore _statusStore;
    private readonly TextView _logView;
    private readonly TextBuffer _logBuffer;
    
    public event Action<bool>? OverallHealthChanged;

    public HealthCheckView() : base(Orientation.Vertical, 8)
    {
        BorderWidth = 12;
        _healthService = new HealthService();
        
        // == service grid 
        _statusStore = new ListStore(typeof(string), typeof(string), typeof(string));
        var statusView = new TreeView(_statusStore)
        {
            HeadersVisible = true,
            EnableGridLines = TreeViewGridLines.Both // optional, adds subtle lines
        };

        // Name column
        var nameCol = new TreeViewColumn { Title = "Name" };
        var nameCell = new CellRendererText();
        nameCol.PackStart(nameCell, true);
        nameCol.AddAttribute(nameCell, "text", 0);
        statusView.AppendColumn(nameCol);

        // URL column
        var urlCol = new TreeViewColumn { Title = "URL" };
        var urlCell = new CellRendererText { Editable = false };
        urlCol.PackStart(urlCell, true);
        urlCol.AddAttribute(urlCell, "text", 1);
        statusView.AppendColumn(urlCol);

        // Status column (using markup for color)
        var statusCol = new TreeViewColumn { Title = "Status" };
        var statusCell = new CellRendererText { };
        statusCol.PackStart(statusCell, true);
        statusCol.AddAttribute(statusCell, "markup", 2); // <-- markup, not text
        statusView.AppendColumn(statusCol);

        // Put in a scrolled window
        var statusScroller = new ScrolledWindow { ShadowType = ShadowType.In, HeightRequest = 250 };
        statusScroller.Add(statusView);

        PackStart(statusScroller, false, false, 0);
        
        // == console log ==
        var scroller = new ScrolledWindow { ShadowType = ShadowType.In, Vexpand = true };
        _logView = new TextView
        {
            Editable = false,
            Monospace = true,
            WrapMode = WrapMode.WordChar
        };
        _logBuffer = _logView.Buffer;
        scroller.Add(_logView);
        PackStart(scroller, true, true, 0);

        ShowAll();
    }

    public async void RunChecks(AppSettings settings)
    {
        _statusStore.Clear();
        var allHealthy = true;

        foreach (var svc in settings.Services.Where(svc => svc.Enabled))
        {
            Log($"Checking {svc.Name} ({svc.Url}) …");

            var healthy = svc.Type switch
            {
                ServiceType.Ping     => await Task.Run(() => _healthService.PingHost(svc.Url)),
                ServiceType.Endpoint => await _healthService.CheckEndpoint(svc.Url),
                _ => false
            };
            
            allHealthy &= healthy;

            var markup = healthy
                ? "<span foreground='green'>Healthy</span>"
                : "<span foreground='red'>Unhealthy</span>";

            _statusStore.AppendValues(svc.Name, svc.Url, markup);

            Log($"{svc.Name} → {(healthy ? "healthy" : "ERROR: unhealthy")}");
        }
        
        Log($"General status {(allHealthy ? "healthy" : "ERROR: unhealthy")}");
        
        OverallHealthChanged?.Invoke(allHealthy);
    }

    private Widget BuildRow(ServiceConfig svc, bool healthy)
    {
        var grid = new Grid { ColumnSpacing = 10, MarginTop = 2, MarginBottom = 2 };

        var name = new Label(svc.Name) { Xalign = 0 };
        var url  = new Label(svc.Url)  { Xalign = 0, Selectable = true };
        var status = new Label
        {
            UseMarkup = true,
            Xalign = 0,
            Markup = healthy
                ? "<span foreground='green'>Healthy</span>"
                : "<span foreground='red'>Unhealthy</span>"
        };

        grid.Attach(name,   0, 0, 1, 1);
        grid.Attach(url,    1, 0, 1, 1);
        grid.Attach(status, 2, 0, 1, 1);

        var row = new ListBoxRow();
        row.Add(grid);
        return row;
    }

    private void Log(string message)
    {
        _logBuffer.InsertAtCursor($"[{DateTime.Now:HH:mm:ss}] {message}\n");
        // auto-scroll to bottom
        _logView.ScrollMarkOnscreen(_logBuffer.CreateMark(null, _logBuffer.EndIter, false));
    }
}
