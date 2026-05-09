using System.Globalization;

namespace CherryScreensaver;

internal static class Program
{
  [STAThread]
  static void Main(string[] args)
  {
    ApplicationConfiguration.Initialize();

    var parsed = ScreensaverArgs.Parse(args);

    switch (parsed.Mode)
    {
      case ScreensaverMode.Config:
        Application.Run(new ConfigForm());
        return;

      case ScreensaverMode.Preview:
        if (parsed.PreviewParentHwnd == IntPtr.Zero)
        {
          Application.Run(new ConfigForm());
          return;
        }
        Application.Run(ScreensaverForm.CreatePreview(parsed.PreviewParentHwnd));
        return;

      case ScreensaverMode.Show:
        Application.Run(ScreensaverForm.CreateFullscreen());
        return;

      default:
        Application.Run(new ConfigForm());
        return;
    }
  }
}

internal enum ScreensaverMode
{
  Config,
  Preview,
  Show,
}

internal sealed record ScreensaverArgs(ScreensaverMode Mode, IntPtr PreviewParentHwnd)
{
  public static ScreensaverArgs Parse(string[] args)
  {
    if (args.Length == 0)
      return new ScreensaverArgs(ScreensaverMode.Config, IntPtr.Zero);

    // Windows commonly passes: /s, /c, /p <HWND> OR /p:HWND
    var a0 = args[0].Trim();
    if (a0.StartsWith("/", StringComparison.Ordinal) || a0.StartsWith("-", StringComparison.Ordinal))
      a0 = a0[1..];

    var modeToken = a0;
    string? hwndToken = null;

    var colonIdx = a0.IndexOf(':');
    if (colonIdx >= 0)
    {
      modeToken = a0[..colonIdx];
      hwndToken = a0[(colonIdx + 1)..];
    }
    else if (args.Length >= 2)
    {
      hwndToken = args[1];
    }

    modeToken = modeToken.Trim().ToLowerInvariant();

    return modeToken switch
    {
      "s" => new ScreensaverArgs(ScreensaverMode.Show, IntPtr.Zero),
      "c" => new ScreensaverArgs(ScreensaverMode.Config, IntPtr.Zero),
      "p" => new ScreensaverArgs(ScreensaverMode.Preview, ParseHwnd(hwndToken)),
      _ => new ScreensaverArgs(ScreensaverMode.Config, IntPtr.Zero),
    };
  }

  private static IntPtr ParseHwnd(string? token)
  {
    if (string.IsNullOrWhiteSpace(token))
      return IntPtr.Zero;

    token = token.Trim();

    // Sometimes passed as "12345", sometimes as "0x00012345"
    if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
        long.TryParse(token[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hexVal))
      return new IntPtr(hexVal);

    if (long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var decVal))
      return new IntPtr(decVal);

    return IntPtr.Zero;
  }
}
