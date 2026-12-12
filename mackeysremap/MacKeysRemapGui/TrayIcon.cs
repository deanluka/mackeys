using System;
using System.IO;

namespace MacKeysRemapGui;

public class TrayIcon : IDisposable
{
    private NotifyIcon _notifyIcon = null!;
    private ContextMenuStrip _contextMenu = null!;
    private Form _form;
    private bool _disposed = false;
    private bool _isFirstRun;
    private bool _isTaskScheduler;

    public TrayIcon(Form form, bool isFirstRun, bool isTaskScheduler = false)
    {
        _form = form;
        _isFirstRun = isFirstRun;
        _isTaskScheduler = isTaskScheduler;
        Initialize();
    }

    private void Initialize()
    {
        _contextMenu = new ContextMenuStrip();
        _contextMenu.Items.Add("Show", null, (s, e) => ShowForm());
        _contextMenu.Items.Add("Hide", null, (s, e) => HideForm());
        _contextMenu.Items.Add(new ToolStripSeparator());
        _contextMenu.Items.Add("Exit", null, (s, e) => ExitApp());

        _notifyIcon = new NotifyIcon
        {
            Icon = new System.Drawing.Icon(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.ico")),
            Text = "MacKeysRemap - Per-Device Key Remapper",
            ContextMenuStrip = _contextMenu,
            Visible = true
        };

        _notifyIcon.Click += (s, e) =>
        {
            // Left click: show GUI directly
            if (e is MouseEventArgs me && me.Button == MouseButtons.Left)
            {
                ShowForm();
            }
        };

        // Task Scheduler: go straight to tray; First run: show window; otherwise: go to tray
        if (_isTaskScheduler)
        {
            _form.Shown += (s, e) =>
            {
                _form.WindowState = FormWindowState.Minimized;
                _form.ShowInTaskbar = false;
                _form.Hide();
            };
        }
        else if (_isFirstRun)
        {
            _form.Shown += (s, e) =>
            {
                _form.WindowState = FormWindowState.Normal;
                _form.ShowInTaskbar = true;
            };
        }
        else
        {
            _form.Shown += (s, e) =>
            {
                _form.WindowState = FormWindowState.Minimized;
                _form.ShowInTaskbar = false;
                _form.Hide();
            };
        }
    }

    public void ShowForm()
    {
        _form.Show();
        _form.WindowState = FormWindowState.Normal;
        _form.ShowInTaskbar = true;
        _form.Activate();
    }

    private void HideForm()
    {
        _form.Hide();
        _form.ShowInTaskbar = false;
    }

    private void ExitApp()
    {
        _notifyIcon.Visible = false;
        Application.Exit();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _notifyIcon?.Dispose();
        _contextMenu?.Dispose();
    }
}
