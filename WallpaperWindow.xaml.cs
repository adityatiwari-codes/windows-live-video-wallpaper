using System.Windows;
using System.Windows.Interop;

namespace LiveVideoWallpaper;

public partial class WallpaperWindow : Window
{
    private readonly int _x;
    private readonly int _y;
    private readonly int _width;
    private readonly int _height;
    private bool _isPaused;

    public WallpaperWindow(int x, int y, int width, int height)
    {
        InitializeComponent();
        _x = x;
        _y = y;
        _width = width;
        _height = height;

        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        IntPtr hwnd = new WindowInteropHelper(this).Handle;
        Win32Desktop.AttachToDesktop(hwnd, _x, _y, _width, _height);
    }

    public void LoadVideo(string filePath, bool isMuted, bool startPaused)
    {
        _isPaused = startPaused;
        Player.Stop();
        Player.Source = new Uri(filePath, UriKind.Absolute);
        Player.IsMuted = isMuted;
        if (!startPaused)
        {
            Player.Play();
        }
    }

    public void SetPaused(bool paused)
    {
        _isPaused = paused;
        if (paused)
            Player.Pause();
        else
            Player.Play();
    }

    public void SetMuted(bool muted)
    {
        Player.IsMuted = muted;
    }

    private void Player_MediaEnded(object? sender, RoutedEventArgs e)
    {
        if (_isPaused) return;
        Player.Position = TimeSpan.Zero;
        Player.Play();
    }

    private void Player_MediaFailed(object? sender, ExceptionRoutedEventArgs e)
    {
        // Silently ignore transient decode errors; user can pick another video from tray
    }

    protected override void OnClosed(EventArgs e)
    {
        Player.Stop();
        Player.Source = null;
        base.OnClosed(e);
    }
}
