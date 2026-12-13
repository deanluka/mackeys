# MacKeysRemap

Per-device key remapper for Windows. Remaps the internal Mac keyboard (Option/Command) without affecting external keyboards.

## How It Works

Uses the [Interception](https://github.com/oblitum/Interception) keyboard driver to intercept and remap keys at the driver level, per device:

- Only the selected keyboard is remapped
- Other keyboards pass through unchanged
- Works system-wide, in all applications
- Media keys (volume, mute, play/pause) via a low-level keyboard hook

## Prerequisites

1. **Windows 10/11**
2. **Interception driver** installed (the app offers to download and install it on first run if missing)

### Install Interception Driver manually

If you prefer to install the driver yourself:

1. Download from https://github.com/oblitum/Interception/releases
2. Extract and open **Command Prompt as Administrator**
3. Run:
   ```
   install-interception.exe /install
   ```
4. **Reboot your computer**

## Usage

1. Extract the whole folder (do not copy only the `.exe`)
2. Run `MacKeysRemap.exe` as Administrator
3. The window opens, loads keyboards, and auto-starts mapping
4. Left-click the tray icon to show/hide the window
5. Right-click the tray icon for **Show / Hide / Exit**

Only one instance runs at a time: launching the app again shows the existing window. The scheduled-task launch (`/tray`) stays in the tray silently.

## Features

- Visual keyboard selection
- Key capture (press any key to capture)
- Per-device remapping
- Auto-start via Task Scheduler (toggle in the main window)
- Media key remapping
- Resizable window

## Configuration (config.json)

```json
[
  {
    "Keyboard": "Apple",
    "From": "LAlt",
    "To": "LWin"
  },
  {
    "Keyboard": "Apple",
    "From": "LWin",
    "To": "LAlt"
  }
]
```

| Field | Description |
|-------|-------------|
| `Keyboard` | Keyboard name, "All Keyboards", or substring match |
| `From` | Source key (e.g. "LAlt", "LWin", "F1", "VolumeUp") |
| `To` | Target key |

### Available Keys

- **Modifiers:** LAlt, RAlt, LWin, RWin, LCtrl, RCtrl, LShift, RShift
- **Function:** F1–F12
- **Navigation:** Insert, Delete, Home, End, PageUp, PageDown
- **Media:** VolumeUp, VolumeDown, VolumeMute, PlayPause, NextTrack, PrevTrack, Stop
- **Other:** PrintScreen, ScrollLock, Pause, CapsLock, NumLock, Escape, Space, Tab, Enter, Backspace

## Building from Source

Requires the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later. The project is self-contained, so no runtime needs to be installed on the target machine.

```bash
cd mackeysremap
dotnet publish -c Release -r win-x64 --self-contained true -o publish
```

Output: `publish\MacKeysRemap.exe`. Copy `config.json` and `icon.ico` alongside it.

## Libraries Used

| Library | Purpose |
|---------|---------|
| **Interception** | Low-level keyboard driver for per-device remapping |
| **System.Text.Json** | Config file parsing |
| **System.Drawing** | Icon handling |
| **Windows Forms** | User interface |

### Interception License

This project downloads `interception.dll` from the [Interception](https://github.com/oblitum/Interception) project, licensed under **LGPL 3.0 (non-commercial usage)**. The license text is included in the downloaded driver package under `Interception/licenses/non-commercial-usage/LGPL 3.0.txt`. Commercial usage requires a separate license from the Interception authors.

## Auto-Start

The app can create a Task Scheduler task to run on login:

1. Check **Auto-start** in the main window
2. Task created: `MacKeysRemap` (runs `MacKeysRemap.exe /tray`)
3. Uncheck it to remove the task

## Troubleshooting

### "Interception driver not found"
- Allow the app to download and install it, or install manually (see above)
- Reboot after installation

### "No keyboards found"
- Make sure you're running as Administrator
- Check that keyboards are connected

### Keys not remapping
- Check `config.json` format
- Verify keyboard name matches (use "All Keyboards" for testing)
- Check the log window for match messages

## License

MacKeysRemap is licensed under **MIT**. The Interception driver/library is a third-party component licensed under **LGPL 3.0 (non-commercial)** — see "Interception License" above.
