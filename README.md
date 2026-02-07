# Screen Capture

A lightweight Windows background application that captures screenshots with a hotkey.

## Features

- 🚀 **Fast** - Minimal overhead, instant capture
- 🔇 **Silent** - No notifications, just saves to Downloads folder
- 🖥️ **Multi-monitor** - Captures all screens
- 🎯 **Simple** - No configuration needed

## Usage

1. Run `ScreenCapture.exe`
2. The app appears in your system tray (notification area)
3. Press **Ctrl + PrintScreen** to capture the screen
4. Screenshots are saved as PNG files in your Downloads folder

### File naming

Screenshots are saved as: `Screenshot_YYYY-MM-DD_HH-mm-ss-fff.png`

## Add to Startup

To run automatically when Windows starts:

1. Press `Win + R`
2. Type `shell:startup` and press Enter
3. Copy `ScreenCapture.exe` (and `app.ico`) to this folder

Or create a shortcut to the exe in the startup folder.

## System Tray Menu

Right-click the tray icon for options:
- **Capture Now** - Take a screenshot manually
- **Exit** - Close the application

## Requirements

- Windows 10/11
- .NET 8.0 Runtime (download from https://dotnet.microsoft.com/download/dotnet/8.0)

## Build from Source

```bash
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

For a fully self-contained build (no .NET runtime required, but larger file):

```bash
dotnet publish -c Release -r win-x64 --self-contained true -o publish-selfcontained
```
