using Gtk;
using System.Linq;
using Homelab.HealthChecker.Models;
using Homelab.HealthChecker.Services;
using Homelab.HealthChecker.Widgets;

public class ServicesManagerDialog : Dialog
{
    private readonly AppSettings _settings;
    private readonly ListStore _store;      // name, url, typeStr, enabled(bool), svcRef
    private readonly TreeView _view;
    private readonly Button _btnEdit, _btnDelete;

    public ServicesManagerDialog(Window parent, AppSettings settings) : base()
    {
        TransientFor = parent; Modal = true;
        _settings = settings;

        // HeaderBar
        var hb = new HeaderBar { Title = "Manage Services", ShowCloseButton = true };

        var btnAdd = new Button();
        var addIcon = new Image();
        addIcon.SetFromIconName("list-add-symbolic", IconSize.Button);
        btnAdd.Add(addIcon);

        btnAdd.TooltipText = "Add service";
        btnAdd.Clicked += (s, e) => AddService();
        hb.PackEnd(btnAdd);

        _btnEdit = new Button("Edit") { Sensitive = false };
        _btnEdit.Clicked += (s, e) => EditSelected();
        hb.PackEnd(_btnEdit);

        _btnDelete = new Button("Delete") { Sensitive = false };
        _btnDelete.StyleContext.AddClass("destructive-action");
        _btnDelete.Clicked += (s, e) => DeleteSelected();
        hb.PackEnd(_btnDelete);

        Titlebar = hb;
        AddButton("Close", ResponseType.Close);

        // Content
        var area = (Box)ContentArea;
        area.BorderWidth = 12;
        area.Spacing = 8;

        // Store: name, url, type, enabled, svcRef
        _store = new ListStore(typeof(string), typeof(string), typeof(string), typeof(bool), typeof(ServiceConfig));

        _view = new TreeView(_store)
        {
            HeadersVisible = true,
            EnableGridLines = TreeViewGridLines.Both,
            RulesHint = true,              // subtle alt-row shading (theme dependent)
            HeadersClickable = true        // allow user resize/reorder if you want
        };

        // ===== Name =====
        var nameCol = new TreeViewColumn { Title = "Name", Resizable = true, MinWidth = 140, Reorderable = true };
        var nameCell = new CellRendererText { Xpad = 6, Ypad = 2, Xalign = 0f };
        nameCol.PackStart(nameCell, expand: true);
        nameCol.AddAttribute(nameCell, "text", 0);
        _view.AppendColumn(nameCol);

        // ===== URL (expands, ellipsized) =====
        var urlCol = new TreeViewColumn { Title = "URL", Resizable = true, Expand = true, MinWidth = 240, Reorderable = true };
        var urlCell = new CellRendererText { Xpad = 6, Ypad = 2, Xalign = 0f, Ellipsize = Pango.EllipsizeMode.End };
        urlCol.PackStart(urlCell, expand: true);
        urlCol.AddAttribute(urlCell, "text", 1);
        _view.AppendColumn(urlCol);

        // ===== Type =====
        var typeCol = new TreeViewColumn { Title = "Type", Resizable = true, MinWidth = 80, Reorderable = true };
        var typeCell = new CellRendererText { Xpad = 6, Ypad = 2, Xalign = 0f };
        typeCol.PackStart(typeCell, expand: false);
        typeCol.AddAttribute(typeCell, "text", 2);
        _view.AppendColumn(typeCol);

        // ===== Enabled (tight, centered toggle) =====
        var enabledCol = new TreeViewColumn
        {
            Title = "Enabled",
            Sizing = TreeViewColumnSizing.Fixed,
            FixedWidth = 80,              // play with 60–90
            Reorderable = true,
            Alignment = 0.5f              // center the header label
        };
        var enabledCell = new CellRendererToggle { Activatable = true, Xpad = 0, Ypad = 0, Xalign = 0.5f };
        enabledCell.Toggled += OnToggleEnabled;
        enabledCol.PackStart(enabledCell, expand: false);
        enabledCol.AddAttribute(enabledCell, "active", 3);
        _view.AppendColumn(enabledCol);
       
        // Search
        _view.EnableSearch = true;
        _view.SearchColumn = 0; // search by Name; tweak if desired


        // Selection -> enable/disable Edit/Delete
        _view.Selection.Changed += (s, e) =>
        {
            bool hasSel = _view.Selection.GetSelected(out _, out _);
            _btnEdit.Sensitive = hasSel;
            _btnDelete.Sensitive = hasSel;
        };

        // Double-click row = Edit
        _view.RowActivated += (s, e) => EditSelected();

        var scroller = new ScrolledWindow { ShadowType = ShadowType.In, Vexpand = true };
        scroller.Add(_view);
        area.PackStart(scroller, true, true, 0);

        // Fill data
        Refresh();

        SetDefaultSize(720, 420);
        ShowAll();
    }

    private void Refresh()
    {
        _store.Clear();
        foreach (var s in _settings.Services)
            _store.AppendValues(s.Name, s.Url, s.Type.ToString(), s.Enabled, s);
    }

    private void OnToggleEnabled(object o, ToggledArgs args)
    {
        if (!_store.GetIter(out var iter, new TreePath(args.Path))) return;

        bool enabled = (bool)_store.GetValue(iter, 3);
        var svc = (ServiceConfig)_store.GetValue(iter, 4);
        svc.Enabled = !enabled;

        _store.SetValue(iter, 3, svc.Enabled);
        SettingsStore.Save(_settings);
    }

    private bool TryGetSelected(out TreeIter iter, out ServiceConfig svc)
    {
        svc = null!;
        iter = TreeIter.Zero;
        if (!_view.Selection.GetSelected(out _, out iter)) return false;
        svc = (ServiceConfig)_store.GetValue(iter, 4);
        return true;
    }

    private void AddService()
    {
        var (ok, newSvc) = ServiceEditorDialog.RunTransient(this, null);
        if (!ok) return;
        _settings.Services.Add(newSvc);
        SettingsStore.Save(_settings);
        Refresh();
    }

    private void EditSelected()
    {
        if (!TryGetSelected(out var iter, out var svc)) return;
        var (ok, upd) = ServiceEditorDialog.RunTransient(this, svc);
        if (!ok) return;

        svc.Name = upd.Name; svc.Url = upd.Url; svc.Type = upd.Type; svc.Enabled = upd.Enabled;
        SettingsStore.Save(_settings);

        // update visible row
        _store.SetValues(iter, svc.Name, svc.Url, svc.Type.ToString(), svc.Enabled, svc);
    }

    private void DeleteSelected()
    {
        if (!TryGetSelected(out var iter, out var svc)) return;

        using var confirm = new MessageDialog(this, DialogFlags.Modal,
            MessageType.Question, ButtonsType.YesNo, $"Delete “{svc.Name}”?");
        if ((ResponseType)confirm.Run() != ResponseType.Yes) return;

        _settings.Services.Remove(svc);
        SettingsStore.Save(_settings);
        _store.Remove(ref iter);
    }
}
