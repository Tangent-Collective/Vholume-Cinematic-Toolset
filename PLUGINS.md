# VCT plugins

A plugin adds commands and small windows to VCT. VCT 0.4.44 and later load plugins from the **Plugins** folder next to
VCT.exe. Only files directly in that folder are loaded:

- a **.cs** file: one C# source file. VCT compiles it each time it starts (C# 5, the .NET Framework 4.8 compiler that comes
  with Windows). Nothing else to install.
- a **.dll** file: a class library you built that references VCT.exe.

**Safety:** a plugin runs with VCT's full rights. It can read and write your files and talk to the game. Only use plugins
from people you trust.

## Install a plugin

1. In VCT: Settings > Plugins > **Open Plugins folder** (VCT makes the folder if it is missing).
2. Copy the plugin's .cs or .dll file into it.
3. Start VCT again.

Settings > Plugins lists every plugin VCT found, with its version, its file and its state: **on**, **off** or **error**
(with the reason). Untick **On** to stop loading a plugin; ticks take effect at the next start of VCT. While at least one
plugin runs, the top bar has a **Plugins ▾** menu with the plugins' commands and windows (in a narrow window it is in the **⋯**
menu). Its last line, **Plugin settings…**, opens this page.

"Windows blocks this downloaded file" beside a .dll: right-click the file, **Properties**, tick **Unblock**, OK, then start VCT again.

A plugin's other files (pictures, helper DLLs) go in a folder of their own inside Plugins, so VCT does not try to load
them as plugins.

## The sample

`Plugins\Samples\ShotList.cs` is a working plugin. It stays off while it is in Samples. To try it, copy it up one level into
Plugins and start VCT again. It adds:

- Plugins > **Shot list…**: a window that lists the shots (cut to cut) and the cameras with their times. Double-click a line
  to move the playhead there. **Copy shot list** puts the list on the clipboard as text.
- Plugins > **Next cut**: moves the playhead to the next cut.

## Write a plugin

A plugin is a class with the `IVctPlugin` interface (namespace `Vct.Plugins`) and a constructor without arguments:

```csharp
using System;
using System.Windows.Controls;
using Vct.Plugins;

public sealed class HelloPlugin : IVctPlugin
{
    IVctHost host;
    public string Name { get { return "Hello"; } }
    public string Version { get { return "1.0"; } }

    public void Start(IVctHost h)
    {
        host = h;
        host.AddMenuItem("Say hello", delegate { host.Status("Hello at " + host.Playhead.ToString("0.00") + " s"); });
        host.AddPanel("Hello", new TextBlock { Text = "Hello from a plugin" });
        host.ProjectChanged += delegate { host.Log(host.Project.Cameras.Count + " cameras"); };
    }

    public void Stop() { host = null; }
}
```

Save it as `Hello.cs` in the Plugins folder, then start VCT. One file may hold several plugin classes.

A **.cs** plugin may use these assemblies: VCT.exe, PresentationFramework, PresentationCore, WindowsBase, System.Xaml,
System, System.Core and System.Xml (mscorlib always). Write C# 5: no `$"..."`, no `?.`, no `nameof`, no `=>` members, no
property initializers. Compile errors (with their line numbers) show on Settings > Plugins; VCT starts normally.

### Build a .dll

With the compiler that comes with Windows. Paste it into a Command Prompt opened in your plugin's folder (the `^` at the end of a
line continues it), with the right path to VCT.exe:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:library /out:Hello.dll ^
  /reference:"C:\path\to\VCT\VCT.exe" ^
  /reference:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationFramework.dll ^
  /reference:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationCore.dll ^
  /reference:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF\WindowsBase.dll ^
  /reference:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xaml.dll ^
  Hello.cs
```

A Visual Studio class library works too: target .NET Framework 4.8 (x64 or Any CPU), reference VCT.exe and WPF, and copy
the .dll into Plugins (not VCT.exe).

### Rules

- VCT calls your plugin on its UI thread. Use WPF controls freely there.
- If your code throws (in Start, an event, a menu item, or a click in your window), VCT turns your plugin off until it
  starts again and shows the error on Settings > Plugins. VCT itself goes on.
- Exceptions on threads you start yourself are not caught: they can close VCT. Catch them. To touch VCT from your own
  thread, the host's methods are safe to call (they run on the UI thread for you).
- VCT's look: `Application.Current.TryFindResource("Btn") as Style` gives VCT's button style. Other keys: `Btn.Accent`,
  `Btn.Ghost`, `Check`, `Input`, `Combo`, `T.Head`, `T.Hint`, `List.Plain`.

## API reference (namespace Vct.Plugins)

### IVctPlugin

| Member | |
|---|---|
| `string Name`, `string Version` | shown on Settings > Plugins |
| `void Start(IVctHost host)` | VCT started: add your menu items and windows, subscribe to events |
| `void Stop()` | VCT closes (or your plugin was turned off): let go of what you hold |

### IVctHost

| Member | |
|---|---|
| `string AppVersion` | VCT's version, e.g. "0.4.44" |
| `string PluginFile` | your plugin's own file |
| `void Log(string text)` | a line in the plugin log (Settings > Plugins) |
| `void Status(string text)` | the status line at the bottom of VCT's window |
| `void AddMenuItem(string text, Action action)` | an item in the Plugins ▾ menu |
| `void AddPanel(string title, FrameworkElement content)` | a window of yours: Plugins ▾ > *title…* opens it (closing it keeps your content for the next time) |
| `ProjectInfo Project` | the open project, read-only, as it is now |
| `double Playhead`, `bool IsPlaying`, `bool IsConnected` | the playhead (seconds), playing or not, connected to the game |
| `void SetPlayhead(double t)`, `void Play()`, `void Pause()` | move the playhead (the game follows when connected), play, pause |
| `bool SendToGame(string json)` | one command to vct.dll in the game, e.g. `{"cmd":"console","text":"stat fps"}`. False when not connected; text that is not a JSON object throws ArgumentException |
| `event Action ProjectChanged` | after edits, undo / redo, open / new (a burst of changes = one event) |
| `event Action<double> PlayheadChanged` | the playhead moved (also while playing) |
| `event Action<string> GameMessage` | every event vct.dll sends, as JSON (e.g. `{"ev":"state",...}` many times a second) |
| `event Action Connected`, `event Action Disconnected` | the game connection |

### ProjectInfo (a snapshot: read `host.Project` again for the latest)

| Member | |
|---|---|
| `string Map`, `string Level` | the level's key and its shown name ("" = none) |
| `string File` | the project file ("" = not saved yet) |
| `double Duration`, `double Fps`, `double Playhead` | seconds, the project's frame rate, seconds |
| `Cameras` | each `CameraInfo`: `Index`, `Name`, `Kind` ("keyed", "orbit", ...), `KeyTimes` (sorted seconds) |
| `Cuts` | in time order, each `CutInfo`: `Time`, `Camera` (index), `CameraName`, `Transition` ("cut" / "blend"), `BlendTime` |
| `Runners` | the main replay first, each `RunnerInfo`: `Name` (the player), `File`, `Main` |
