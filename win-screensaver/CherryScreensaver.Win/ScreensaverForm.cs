using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace CherryScreensaver;

internal sealed class ScreensaverForm : Form
{
  private readonly ScreensaverMode _mode;
  private readonly IntPtr _previewParent;
  private readonly WebView2 _web;

  private Point _initialCursor;
  private bool _inputArmed;

  private ScreensaverForm(ScreensaverMode mode, IntPtr previewParent)
  {
    _mode = mode;
    _previewParent = previewParent;

    FormBorderStyle = FormBorderStyle.None;
    StartPosition = FormStartPosition.Manual;
    TopMost = mode == ScreensaverMode.Show;
    ShowInTaskbar = mode != ScreensaverMode.Preview;
    KeyPreview = true;
    BackColor = Color.Black;

    _web = new WebView2
    {
      Dock = DockStyle.Fill,
    };

    Controls.Add(_web);

    Shown += OnShown;
    KeyDown += (_, __) => TryExit();
    MouseDown += (_, __) => TryExit();
    MouseWheel += (_, __) => TryExit();
    MouseMove += OnMouseMove;
  }

  public static ScreensaverForm CreateFullscreen()
  {
    var f = new ScreensaverForm(ScreensaverMode.Show, IntPtr.Zero);
    f.Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
    return f;
  }

  public static ScreensaverForm CreatePreview(IntPtr parentHwnd)
  {
    var f = new ScreensaverForm(ScreensaverMode.Preview, parentHwnd);
    return f;
  }

  private async void OnShown(object? sender, EventArgs e)
  {
    if (_mode == ScreensaverMode.Preview)
      AttachToPreviewParent();

    _initialCursor = Cursor.Position;
    _inputArmed = _mode == ScreensaverMode.Show;

    await InitWebAsync();
  }

  private void AttachToPreviewParent()
  {
    if (_previewParent == IntPtr.Zero)
      return;

    NativeMethods.SetParent(Handle, _previewParent);

    var style = NativeMethods.GetWindowLong(Handle, NativeMethods.GWL_STYLE);
    style |= NativeMethods.WS_CHILD | NativeMethods.WS_VISIBLE;
    NativeMethods.SetWindowLong(Handle, NativeMethods.GWL_STYLE, style);

    if (NativeMethods.GetClientRect(_previewParent, out var r))
    {
      Location = new Point(0, 0);
      Size = new Size(Math.Max(1, r.Width), Math.Max(1, r.Height));
    }
  }

  private async Task InitWebAsync()
  {
    // Put WebView2 user data inside LocalAppData so it works when installed under System32.
    var userData = Path.Combine(
      Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
      "CherryScreensaver",
      "WebView2");

    _web.CreationProperties = new CoreWebView2CreationProperties
    {
      UserDataFolder = userData,
    };

    await _web.EnsureCoreWebView2Async();

    var webRoot = Path.Combine(AppContext.BaseDirectory, "web");

    // Map local folder to a virtual host so relative asset loads work reliably.
    _web.CoreWebView2.SetVirtualHostNameToFolderMapping(
      "app",
      webRoot,
      CoreWebView2HostResourceAccessKind.Allow);

    _web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
    _web.CoreWebView2.Settings.AreDevToolsEnabled = false;
    _web.CoreWebView2.Settings.IsStatusBarEnabled = false;

    _web.CoreWebView2.Navigate("https://app/index.html");
  }

  private void OnMouseMove(object? sender, MouseEventArgs e)
  {
    if (!_inputArmed)
      return;

    var cur = Cursor.Position;
    var dx = Math.Abs(cur.X - _initialCursor.X);
    var dy = Math.Abs(cur.Y - _initialCursor.Y);

    // Small deadzone so WebView2 paint doesn't instantly exit on init.
    if (dx >= 6 || dy >= 6)
      TryExit();
  }

  private void TryExit()
  {
    if (_mode != ScreensaverMode.Show)
      return;

    Close();
  }
}

