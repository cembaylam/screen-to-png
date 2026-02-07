using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ScreenCapture;

static class Program
{
    [STAThread]
    static void Main()
    {
        // Prevent multiple instances
        using var mutex = new Mutex(true, "ScreenCaptureApp_SingleInstance", out bool createdNew);
        if (!createdNew)
        {
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new TrayApplicationContext());
    }
}

public class TrayApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly HotkeyManager _hotkeyManager;

    // Windows API constants
    private const int MOD_CONTROL = 0x0002;
    private const int VK_SNAPSHOT = 0x2C; // PrintScreen key

    public TrayApplicationContext()
    {
        // Create tray icon
        _trayIcon = new NotifyIcon
        {
            Icon = LoadIcon(),
            Visible = true,
            Text = "Screen Capture (Ctrl+PrtSc)"
        };

        // Create context menu
        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Capture Now", null, (s, e) => CaptureScreen());
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add("Exit", null, (s, e) => ExitApplication());
        _trayIcon.ContextMenuStrip = contextMenu;

        // Register global hotkey
        _hotkeyManager = new HotkeyManager();
        _hotkeyManager.RegisterHotkey(MOD_CONTROL, VK_SNAPSHOT, CaptureScreen);
    }

    private static Icon LoadIcon()
    {
        try
        {
            string iconPath = Path.Combine(AppContext.BaseDirectory, "app.ico");
            if (File.Exists(iconPath))
            {
                return new Icon(iconPath);
            }
        }
        catch { }

        // Fallback to system icon
        return SystemIcons.Application;
    }

    private void CaptureScreen()
    {
        try
        {
            // Get virtual screen bounds (all monitors)
            int left = SystemInformation.VirtualScreen.Left;
            int top = SystemInformation.VirtualScreen.Top;
            int width = SystemInformation.VirtualScreen.Width;
            int height = SystemInformation.VirtualScreen.Height;

            // Create bitmap and capture
            using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppRgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(left, top, 0, 0, new Size(width, height), CopyPixelOperation.SourceCopy);
            }

            // Generate filename with timestamp
            string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            downloadsPath = Path.Combine(downloadsPath, "Downloads");
            string filename = $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}.png";
            string fullPath = Path.Combine(downloadsPath, filename);

            // Save as PNG with fast settings
            bitmap.Save(fullPath, ImageFormat.Png);
        }
        catch
        {
            // Silent fail as per requirements
        }
    }

    private void ExitApplication()
    {
        _hotkeyManager.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        Application.Exit();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hotkeyManager.Dispose();
            _trayIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}

public class HotkeyManager : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private readonly HotkeyWindow _window;
    private int _currentId = 0;

    public HotkeyManager()
    {
        _window = new HotkeyWindow();
    }

    public void RegisterHotkey(int modifiers, int key, Action callback)
    {
        _currentId++;
        _window.RegisterCallback(_currentId, callback);
        RegisterHotKey(_window.Handle, _currentId, modifiers, key);
    }

    public void Dispose()
    {
        for (int i = 1; i <= _currentId; i++)
        {
            UnregisterHotKey(_window.Handle, i);
        }
        _window.Dispose();
    }
}

public class HotkeyWindow : NativeWindow, IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private readonly Dictionary<int, Action> _callbacks = new();

    public HotkeyWindow()
    {
        CreateHandle(new CreateParams());
    }

    public void RegisterCallback(int id, Action callback)
    {
        _callbacks[id] = callback;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY)
        {
            int id = m.WParam.ToInt32();
            if (_callbacks.TryGetValue(id, out var callback))
            {
                callback.Invoke();
            }
        }
        base.WndProc(ref m);
    }

    public void Dispose()
    {
        DestroyHandle();
    }
}
