using System.Runtime.InteropServices;

namespace CherryScreensaver;

internal static partial class NativeMethods
{
  internal const int GWL_STYLE = -16;
  internal const int WS_CHILD = 0x40000000;
  internal const int WS_VISIBLE = 0x10000000;

  [LibraryImport("user32.dll")]
  internal static partial IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

  [LibraryImport("user32.dll", SetLastError = true)]
  internal static partial int GetWindowLong(IntPtr hWnd, int nIndex);

  [LibraryImport("user32.dll", SetLastError = true)]
  internal static partial int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

  [LibraryImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  internal static partial bool GetClientRect(IntPtr hWnd, out RECT lpRect);

  [StructLayout(LayoutKind.Sequential)]
  internal struct RECT
  {
    public int left;
    public int top;
    public int right;
    public int bottom;

    public int Width => right - left;
    public int Height => bottom - top;
  }
}

