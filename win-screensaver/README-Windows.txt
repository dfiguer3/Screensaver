CherryScreensaver (Windows)
==========================

This folder contains a WinForms + WebView2 wrapper that turns your existing web screensaver
(index.html / styles.css / script.js / assets/) into a real Windows screensaver executable.

Project:
  win-screensaver\CherryScreensaver.sln

Output:
  win-screensaver\CherryScreensaver.Win\bin\Release\net8.0-windows\CherryScreensaver.exe
Rename it to:
  CherryScreensaver.scr

IMPORTANT: Install .NET 8 SDK
-----------------------------
Your machine currently has dotnet.exe but does NOT have the SDK folder:
  C:\Program Files\dotnet\sdk

Fix (recommended):
  Visual Studio Installer -> Modify -> Individual components
  - .NET 8.0 SDK
  - .NET desktop development workload (if not already installed)

Build in Visual Studio:
-----------------------
1) Open CherryScreensaver.sln in Visual Studio
2) Set configuration to Release
3) Build -> Build Solution

Install / Select the screensaver:
---------------------------------
1) Copy CherryScreensaver.scr somewhere convenient (e.g. Desktop)
2) Right-click desktop -> Personalize -> Lock screen -> Screen saver settings
3) Browse to CherryScreensaver.scr (or place it in C:\Windows\System32, optional)

How Windows invokes it:
-----------------------
/s              fullscreen
/p <HWND>       preview in the small settings preview window
/c              configuration dialog

