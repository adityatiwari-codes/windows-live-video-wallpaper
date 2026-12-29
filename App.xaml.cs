using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace LiveVideoWallpaper;

public partial class App : System.Windows.Application
{
    private const string StartupRegKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupAppName = "LiveVideoWallpaper";

    private readonly List<WallpaperWindow> _windows = new();
    private Forms.NotifyIcon? _trayIcon;
    private Forms.ToolStripMenuItem? _currentVideoItem;
    private Forms.ToolStripMenuItem? _pauseItem;
    private Forms.ToolStripMenuItem? _muteItem;
    private Forms.ToolStripMenuItem? _startupItem;

    private string? _videoPath;
    private bool _isPaused;
    private bool _isMuted = true;

    private static string ConfigPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LiveVideoWallpaper",
        "config.json"
    );

    private sealed class AppConfig
    {
        public string? VideoPath { get; set; }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        LoadInitialVideo(e.Args);
        SetupTrayIcon();

        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
        SystemEvents.PowerModeChanged += OnPowerModeChanged;

        if (!string.IsNullOrEmpty(_videoPath) && File.Exists(_videoPath))
        {
            RebuildWallpaperWindows();
        }
        else
        {
            ChooseVideoFile();
        }
    }

    private void LoadInitialVideo(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i].Equals("--video", StringComparison.OrdinalIgnoreCase) && File.Exists(args[i + 1]))
            {
                _videoPath = Path.GetFullPath(args[i + 1]);
                SaveConfig();
                return;
            }
        }

        try
        {
            if (File.Exists(ConfigPath))
            {
                var cfg = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(ConfigPath));
                if (!string.IsNullOrEmpty(cfg?.VideoPath) && File.Exists(cfg.VideoPath))
                {
                    _videoPath = cfg.VideoPath;
                }
            }
        }
        catch { }
    }

    private void SaveConfig()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            File.WriteAllText(ConfigPath, JsonSerializer.Serialize(new AppConfig { VideoPath = _videoPath }));
        }
        catch { }
    }

    private void SetupTrayIcon()
    {
        var menu = new Forms.ContextMenuStrip();

        _currentVideoItem = new Forms.ToolStripMenuItem("No video selected") { Enabled = false };
        menu.Items.Add(_currentVideoItem);
        menu.Items.Add(new Forms.ToolStripSeparator());

        var chooseItem = new Forms.ToolStripMenuItem("Choose Video File…", null, (_, _) => ChooseVideoFile());
        menu.Items.Add(chooseItem);

        _pauseItem = new Forms.ToolStripMenuItem("Pause Wallpaper", null, (_, _) => TogglePause());
        menu.Items.Add(_pauseItem);

        _muteItem = new Forms.ToolStripMenuItem("Unmute Video Audio", null, (_, _) => ToggleMute());
        menu.Items.Add(_muteItem);

        menu.Items.Add(new Forms.ToolStripSeparator());

        _startupItem = new Forms.ToolStripMenuItem("Launch at Startup", null, (_, _) => ToggleStartup())
        {
            Checked = IsStartupEnabled()
        };
        menu.Items.Add(_startupItem);

        menu.Items.Add(new Forms.ToolStripSeparator());

        var quitItem = new Forms.ToolStripMenuItem("Quit Live Wallpaper", null, (_, _) => QuitApp());
        menu.Items.Add(quitItem);

        _trayIcon = new Forms.NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Live Video Wallpaper",
            ContextMenuStrip = menu,
            Visible = true
        };

        _trayIcon.DoubleClick += (_, _) => ChooseVideoFile();
        UpdateMenuStates();
    }

    private void UpdateMenuStates()
    {
        bool hasVideo = !string.IsNullOrEmpty(_videoPath) && File.Exists(_videoPath);
        if (_currentVideoItem != null)
            _currentVideoItem.Text = hasVideo ? $"Playing: {Path.GetFileName(_videoPath)}" : "No video selected";

        if (_pauseItem != null)
        {
            _pauseItem.Enabled = hasVideo;
            _pauseItem.Text = _isPaused ? "Resume Wallpaper" : "Pause Wallpaper";
        }

        if (_muteItem != null)
        {
            _muteItem.Enabled = hasVideo;
            _muteItem.Text = _isMuted ? "Unmute Video Audio" : "Mute Video Audio";
        }
    }

    private void TeardownWindows()
    {
        foreach (var win in _windows)
        {
            win.Close();
        }
        _windows.Clear();
    }

    private void RebuildWallpaperWindows()
    {
        TeardownWindows();

        if (string.IsNullOrEmpty(_videoPath) || !File.Exists(_videoPath))
        {
            UpdateMenuStates();
            return;
        }

        // Compute origin offset relative to virtual screen (WorkerW uses 0,0 = virtual screen top-left)
        var virtualBounds = Forms.SystemInformation.VirtualScreen;

        foreach (var screen in Forms.Screen.AllScreens)
        {
            int relX = screen.Bounds.X - virtualBounds.X;
            int relY = screen.Bounds.Y - virtualBounds.Y;

            var win = new WallpaperWindow(relX, relY, screen.Bounds.Width, screen.Bounds.Height);
            win.Show();
            // Only unmute on the primary display to avoid double audio on multi-monitor setups
            bool mutedForScreen = _isMuted || !screen.Primary;
            win.LoadVideo(_videoPath, mutedForScreen, _isPaused);
            _windows.Add(win);
        }

        UpdateMenuStates();
    }

    private void ChooseVideoFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Choose a Live Wallpaper Video",
            Filter = "Video Files (*.mp4;*.mov;*.wmv;*.avi;*.m4v)|*.mp4;*.mov;*.wmv;*.avi;*.m4v|All Files (*.*)|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog() == true && File.Exists(dialog.FileName))
        {
            _videoPath = dialog.FileName;
            SaveConfig();
            RebuildWallpaperWindows();
        }
    }

    private void TogglePause()
    {
        _isPaused = !_isPaused;
        foreach (var win in _windows)
            win.SetPaused(_isPaused);
        UpdateMenuStates();
    }

    private void ToggleMute()
    {
        _isMuted = !_isMuted;
        for (int i = 0; i < _windows.Count; i++)
        {
            bool isPrimary = i < Forms.Screen.AllScreens.Length && Forms.Screen.AllScreens[i].Primary;
            _windows[i].SetMuted(_isMuted || !isPrimary);
        }
        UpdateMenuStates();
    }

    private static bool IsStartupEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(StartupRegKey, false);
        return key?.GetValue(StartupAppName) != null;
    }

    private void ToggleStartup()
    {
        using var key = Registry.CurrentUser.OpenSubKey(StartupRegKey, true);
        if (key == null) return;

        if (IsStartupEnabled())
        {
            key.DeleteValue(StartupAppName, false);
            if (_startupItem != null) _startupItem.Checked = false;
        }
        else
        {
            string? exePath = Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exePath))
            {
                key.SetValue(StartupAppName, $"\"{exePath}\"");
                if (_startupItem != null) _startupItem.Checked = true;
            }
        }
    }

    private void OnDisplaySettingsChanged(object? sender, EventArgs e)
    {
        Dispatcher.Invoke(RebuildWallpaperWindows);
    }

    private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            if (e.Mode == PowerModes.Suspend)
            {
                foreach (var win in _windows) win.SetPaused(true);
            }
            else if (e.Mode == PowerModes.Resume && !_isPaused)
            {
                foreach (var win in _windows) win.SetPaused(false);
            }
        });
    }

    private void QuitApp()
    {
        SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        TeardownWindows();
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        Shutdown();
    }
}
