# VCT — Vholume Cinematic Toolset

**A fan-made, professional-level cinematic production tool for Vholume.**

Version 1.4.56, the first official release. VCT is an unofficial, fan-made tool & is not in any manner affiliated with the Vholume developers. VCT is not a cheating tool; do not use it as one.

**What it does**
- **Any run as your actor**: your own replays, the online leaderboards, dev ghosts, share codes, runs you save with one key
  (**Record That**), your multiplayer lobby live, up to 8 runners in one shot.
- **Real camera work**: key a camera path by flying it, or use a camera that films by itself (Tracking, Chase, Orbit, Tripod,
  Runner POV). Curves, steady speed, slow motion, depth of field, auto focus, shake, and cuts or blends between cameras.
- **See it before you render**: a 3D view of the level with the runner's path, a timeline like a video editor's, and the shot
  live in the game.
- **Change the world**: another sky, plain or tinted surfaces, wireframe, hidden buildings, your own pictures and text standing
  in the level, fog, the player hitbox.
- **Render**: smooth video at up to 240 fps, even if your PC can't play the game that fast. The world, runners, sky, fog, path,
  and your pictures and text can each be a layer of their own for your editor. The game's sound too.
- **Edit to music**: put a song on the timeline and cut on its beat.
- **Play in third person**, for when you just want to run.

Two parts:
- **VCT.exe**: the editor (timeline, curves, 3D view, replay list, project files).
- **vct.dll**: loaded into the running game by VCT.exe. It moves the camera, draws the in-game overlay and drives the game's own
  replays. None of the game's files are changed, and disconnecting puts everything back as it was: your ghost opacity,
  speedometer, crosshair and timer settings, the nameplates and the ghosts' look.

**Contents**
- Getting started: [What You Need](#what-you-need) · [Start](#start) · [Your First Shot](#your-first-shot)
- The editor: [The Window](#the-window) · [Keyframing](#keyframing) · [Shortcuts](#shortcuts-editor) · [Files](#files)
- Who is in the shot: [Several Runners](#several-runners) · [Live Runners](#live-runners-your-multiplayer-lobby) ·
  [B-Roll](#b-roll-no-runner) · [Record That](#record-that-custom-replays)
- How it looks: [World Look](#world-look-sky-surfaces-wireframe-hidden-buildings) · [Planes and Text](#planes-pictures-in-the-level) ·
  [Music](#music-beat-sync-editing)
- [Render a Video](#render-a-video)
- In the game: [Hotkeys, Free Camera, Tracking](#in-the-game) · [Play in Third Person](#play-in-third-person) ·
  [Console Commands](#console-commands)
- [Plugins](#plugins) · [Troubleshooting](#troubleshooting)

## What You Need

- Windows 10 or 11, 64-bit, with .NET Framework 4.8 (both already have it when they are up to date).
- VHOLUME from Steam.
- Only for **Render…**: ffmpeg (free; see *Render a video*). Everything else works without it.

**Windows may warn you the first time.** VCT isn't signed, so SmartScreen can say "Windows protected your PC": press **More
info → Run anyway**. VCT loads vct.dll into the running game, and some antivirus programs block or delete files that do
that. If vct.dll is missing after unzipping, allow VCT's folder in your antivirus and unzip it again.

**Runs and leaderboards.** VCT never uploads anything: it only reads the leaderboard lists and downloads the ghosts you
pick, and it doesn't change how your character moves. The game itself still uploads your runs, and some of VCT's options change
what you see while you play (the World look, the Player hitbox, Play in third person). So:
- For a run that should count, play without VCT.
- To keep the game from uploading while you film, type `NoSubmit` in Settings → Console (see
  [Console Commands](#console-commands)).

## Start

1. Start VHOLUME (windowed or borderless: a minimized game doesn't answer VCT) and load the level you want to film.
2. Unzip VCT into a folder of your own (e.g. `C:\Games\VCT`; not Program Files or a OneDrive-synced folder), start
   **VCT.exe** (keep vct.dll next to it) and press **Connect** (top right). One VCT window per game.
   - VCT loads its DLL into the game; nothing is installed.
   - Started VHOLUME as administrator? Then start VCT as administrator too.
3. In **Replays**, find a run and double-click it (or **Load into project**). The list has every run the game saved on
   this PC (`%LOCALAPPDATA%\VHOLUME\Saved\Ghosts`) and the game's dev ghosts. None yet? Finish a level once, or download
   one in the **Online** tab. The game then shows that ghost, driven by VCT's timeline. If the game has another level
   loaded, VCT asks first (**Switch level**, **Load with no ghosts** or **Cancel**), then opens the run's level and sends the run. **Load with no ghosts** opens just the level. Cancel changes nothing.
4. Pick **Path Cam** (top bar) to see your camera in the game, **Free Cam** to fly, **Game Cam** for the normal view. The buttons
   also follow the in-game hotkeys (F4 Game Cam, F6 Path Cam / Free Cam: it switches between the two).

A replay only plays on its own level. VCT opens the game's own levels and the workshop levels you have subscribed to.
Opening a saved project (`.vct`) works the same way: if the game has another level loaded, VCT asks whether to switch the
game to the project's level (**Switch level**, **Load with no ghosts** or **Keep level**), then shows the project's replay.

The other way round: when you change level in the game (its own menu), or connect while the game is on another level than
VCT, VCT asks **The game opened … / The game is on … Switch VCT to it?** (its taskbar button flashes while the game has the
screen).
- **Switch VCT** loads a run of that level as the project's replay, and the game shows it: the ghost you picked in the game
  if there is one, else your own run (the fastest of yours), else the fastest of the others. Your cameras stay; **Undo**
  brings the old replay back.
- **Load with no ghosts** switches VCT to the level with no replay (see *B-roll*).
- **Keep …** leaves VCT as it is.
- VCT doesn't ask about the main menu, a level VCT opened itself, or a level VCT is already on. For a level you have no
  replays of yet, the choices are **Load with no ghosts** and **Keep …**.

## Your First Shot

1. Connect, then double-click a run in **Replays**. The timeline gets the run's length and the game shows the runner.
2. Press **F6** in the game for the **Free Cam**: the mouse looks, **W A S D** move, **E / Q** go up and down, the wheel sets the
   speed.
3. Press **F7** to play and pause. Stop where the shot should start, fly to a nice spot and press **F8**: that is your first
   key.
4. Play on a bit, stop, fly somewhere else, press **F8** again. Two or three keys are enough for a good move.
5. Press **F6** for the **Path Cam**, **Home** to go back to the start, and **F7** to watch the shot.
6. In VCT, drag the amber keys on the timeline to change the timing, or press **K** to key the view again.
7. **Render…** saves it as a video. The first time it asks where ffmpeg is (free; see [Render a Video](#render-a-video)).

Prefer not to key anything? In the **Camera** tab press **+ Tracking**, then **Cut to it at the playhead**: that camera follows the runner by
itself.

## The Window

The window is black and white (dark by default). In Settings → Appearance, the **Color** drop-down tints the surfaces
**Red**, **Blue**, **Green**, **Orange** or **Purple** (or *None*): light pastel shades in light mode, deep dark ones in
dark mode, the 3D view included. Each choice in the list is a preview split on a slant: dark mode on the left, light mode
on the right. **Light mode** under it turns the window white with black text, the 3D view too. Text and the colors below
stay as they are. A soft light follows the mouse: outlines near it light up, and the button or row under it glows
inside its own edges. Color is kept for things you need to tell apart:
- **Red** (the logo's): the main actions (Connect, Play, Load into project, Record) and the playhead.
- **Amber**: keyframes (the Keyframe button, keys in the 3D view, perfect hops).
- Channels: **X red, Y green, Z blue**, and one color each for the others. Each camera has its own color on the cut track.
- Tags: MINE green, ONLINE blue, DEV GOLD / SILVER / BRONZE in their medal colors.
- **White** means selected or switched on: selected keys, the picked tab or mode, a ticked box, Loop when it is on.

**Replays** (left)
- Every ghost on the PC, grouped by level: yours, online runs VCT downloaded, and the game's dev ghosts (gold / silver /
  bronze).
- The levels are in the game's own order: its main levels as the game lists them, then its other levels, then workshop
  levels (by name) at the bottom. VCT reads the order from the game when it connects; the Online level list uses it too.
- Levels show their real names: the game's own levels are built in, and VCT reads the game's list again when it connects.
  Workshop levels show the title they have in the game, marked *(workshop)*: VCT learns the titles when it connects (until
  then a workshop level shows its own name, from its folder). Point at a level to see its file name.
- Each run shows the runner, the time and the date it was set; the colored bar says where it is from (green yours, blue
  online, medal colors dev). Point at a run for more: hops, perfect hops, checkpoints and the replay's file name.
- Search box (level names, file names, runners), All / Mine / Online / Dev filters and **Current map**: jumps to the level
  the game has loaded (else the project's) and selects its first run. On the Online tab it shows that level's leaderboard.
  **Rescan** looks for new runs on the PC.
- **+** (after the filters) plays a ghost by its **share code**, e.g. `ves-7178518741080339856`. Paste the code (or a whole
  message with one in it), then **Load** (the project's main replay) or **Watch in game**. Connect first: VCT downloads the
  ghost through the game and keeps it under **Downloaded online runs**. If the code is for another level, VCT asks first.
- **+ Runner** adds the selected run to the project beside its replay (same level; up to 8 runners). See *Several runners*
  below. Right-click a run for Load into project / Add as another runner / Watch in game.
- **Double-click a level's name** (the group header) to load just that level, with no runner: see *B-roll* below.
- **Watch in game** just spectates the run in the game's own POV (opening its level first if needed). The game draws that
  view black and white (the replay's own camera). Switch to Free Cam or Path while it is on and VCT's camera shows the
  level's own colors instead. Game Cam keeps the game's black and white.
- **Online**: the level's Steam leaderboard (connect first: VCT asks Steam through the game).
  - Pick the level (listed by their real names; point at one for its file name), or press **Current map** for the level
    the game has loaded. Then **Top**, **Near me** or **Friends**. **Load 50 more** at the bottom of Top.
  - Double-click a run (or **Load into project** / **Watch in game**) to download its ghost and use it like any other.
  - The game deletes the leaderboard ghosts it downloads, so VCT keeps its own copies in `%LOCALAPPDATA%\VCT\Online\`.
    They are listed under **Downloaded online runs**, and in All.
  - To delete them: right-click one (in Replays or the Online list) → **Delete downloaded run…**, or **Delete downloaded**
    in the Online bar for all of them. VCT asks first; the files go to the Recycle Bin, and you can download them again. A
    run the open project uses stays loaded for now, but the project asks for its file the next time it opens.
  - Runs marked NO GHOST have no replay file attached on the leaderboard.

**3D view** (middle)
- The runner's path, colored by speed, with checkpoints (teal) and hops, your camera path (light gray), keys (amber;
  selected white) with their view frustums, and the camera at the playhead (red). The project's other runners have their
  own color (the same as in the Project tab).
- Check boxes: **Runner** (the runner figures, every runner in the project), **Trail**, **Hops** (the hop markers),
  **Checkpoints** (the posts and their labels), **Path**, **Keys**, **Frusta**, **Map**, **Planes**. They stay as you leave
  them.
- Buttons: **Free**, **Top**, **Side** and **Frame all (F)** set the view.
- **Map** (on by default): the level itself, in gray (floors light, walls mid, ceilings dark). VCT reads it from the game
  once per level while connected (a fraction of a second) and keeps it in `maps\` next to VCT.exe (or in
  `%LOCALAPPDATA%\VCT\maps\` when that folder isn't writable), so it is there offline too. **Read map** reads it again. Surfaces are one-sided, so from outside a room you look into it. The whole level is
  drawn, roofs included. Workshop levels too (open one in the game once while connected).
- Mouse, like Blender: middle-drag orbits, **Shift+middle-drag** pans, Ctrl+middle-drag or the wheel zooms. Right-drag
  orbits too (Shift+right-drag pans).
- **Right-click** a piece of the level (no drag) to hide it in the game (see World look below): **Hide this piece in the game**,
  **Hide every copy of this piece**, **Show this piece again**, **Show all hidden pieces**. Hidden pieces stay in the 3D view,
  faint red and see-through, so you can find them again.
- **F** frames all, **Num Pad .** frames the selected keys.
- The ground grid stays put in the world and changes its spacing with the zoom, like Blender's. It is one flat plane at the
  run's lowest point, drawn behind everything (the level and the paths always cover it).
- **Look through camera (L)** shows the shot with letterbox, thirds and safe frame. While looking through, you can fly the
  view and press **K** to key it.
- With keys selected, drag the X / Y / Z arrows to nudge them. With several, the arrows sit in their middle and every
  selected key moves by the same amount (one Undo).

**Timeline** (bottom)
- Transport, speed (0.1–4×), loop with In / Out.
- **FOV / Focus / f/** boxes (left of the speed), each with a reset button (↺) and a **◆ Key** button:
  - Flying the free camera: the free camera's own FOV, focus distance (cm; 0 = no depth of field) and aperture. Type a
    value to set it; the in-game zoom keys move the FOV box. **K** / F8 key the focus and aperture along with the pose
    while the focus is on. Reset: the game's own FOV, focus 0 (off), f/2.8.
  - Otherwise: the **selected camera's** values at the playhead (the one highlighted in the timeline and the Camera
    tab), even when another camera is on screen there. Typing keys that channel there on it; reset keys the default.
  - **◆ Key** keys the box's value at the playhead on the selected camera (flying too: the camera **K** keys). Keying
    the focus turns that camera's auto focus off. Each box's tooltip names the camera.
  - **AF** (after Focus): auto focus, the runner stays sharp. Flying, the game measures the distance to the runner every
    frame and the Focus box shows it; otherwise it switches the shot's camera's *Auto focus*. Typing, dragging or
    resetting the focus turns it off. Depth of field shows best zoomed in (a low FOV) with a low f-number.
  - ↑ / ↓ in a box nudge it (Shift ×10).
- **Every number box** (here, in the Inspector and in Settings) can be dragged: press on it and drag right or up to
  raise it, left or down to lower it. Shift = 10× faster, Ctrl = 10× finer. A whole drag is one Undo step. A click
  without a drag goes into the box to type. A box with limits (an opacity 0 - 1, the FOV 5 - 170…) stops at its
  limit while you drag, and dragging back changes it straight away.
- On a small screen the bar gets shorter by itself: shorter button texts, then Fit / Expand / Collapse fold into **⋯**,
  then the boxes lose their labels and finally their ◆ Key buttons (the ◆ beside each channel's name still keys them).
- Markers, checkpoint flags, hop marks, and a runner-speed strip.
- **Speed** row: key it to slow the replay down or speed it up (1 = real time, 0.5 = half speed, 0 = freeze). The camera
  keeps its own timing.
- **Replay Stop / Start points**: right-click the timeline → **Add replay Stop/Start point here** → **Stop the replay
  here** or **Start the replay here**.
  - From a Stop point to the next Start point, the runner (the replay, its sounds too) stands still while the camera path
    goes on. After the Start point it runs on from where it stopped.
  - A Start point with no Stop before it: the runner waits there from the beginning.
  - The points show in orange on the Markers row (■ Stop, ▶ Start), and the stopped time is shaded there and on the
    runner-speed strip.
  - Right-click a point to delete it or turn it into the other kind.
  - They are also listed in the Project tab (**Replay Stop / Start**: time, kind, Go, ×; **+ Stop / + Start at
    playhead**).
  - Speed (time) still applies while the replay runs. A Tracking camera aimed at the runner holds still with it.
- **Cut track**: which camera is live. Hard cuts or timed blends; drag the handles.
  - Right-click a shot (anywhere between two cuts, or before the first one: the main camera's shot) → **Switch this shot
    to …** films it with another camera; its cuts stay where they are. **Cut here to** / **Blend here to** add a cut.
  - Right-click a cut → **Match <the camera before> here**: the camera it cuts to gets a key at the cut with the view
    the shot before has there (place, rotation, FOV, focus), so the two shots meet (Keyed, Tracking or Orbit cameras).
- One row per camera; expand it (▸) for a row per channel.
- **The selected camera** (the one keys go to) is highlighted in the names column (its row and its channels, with a bar
  on the left), as its card is in the Camera tab. Clicking a camera's name, one of its channels or its ◆, or one of its
  keys selects it.
- Editing keys:
  - Click, Shift / Ctrl-click or box-select keys, then drag them (they snap to 1/60 s; Alt = free).
  - Right-click for the key type, adding keys / cuts / markers, or a speed lock. Right-click anywhere on the ruler or the
    tracks → **Add marker here**.
  - **↑ / ↓** jump the playhead to the previous / next key (any camera's, or the Speed row's) or cut (where the shot changes
    to another camera).
- **Keys | Curves** switches the bottom panel to the curve editor:
  - It has its own zoom and scroll: zooming one view leaves the other as it was. A new or opened project starts it at
    the Keys view's.
  - Drag keys and tangent handles; Alt-drag breaks a tangent.
  - Normalize shows all curves in one range.
  - Presets: X Y Z / Rotation / Speed.

**Inspector** (right)
- **Keys**: time, value and type of the selected keys, for several at once too. Key types:
  - Auto (clamped, no overshoot), Smooth, Flat, Ease in, Ease out
  - Linear, Step, User / Break tangents, TCB
- **Camera**: the cameras of the project and their settings. **+ Keyed**, **+ Tracking**, **+ Chase**, **+ Orbit**,
  **+ Tripod** and **+ Runner POV** add one. A camera's card also has **Duplicate**, **Cut to it at the playhead** and
  **Blend to it (1 s)**.
  - **Keyed**: your keys. **Track the runner** (a tick box): it always aims at its runner (+ the aim offset), wherever
    its keys put it; its Yaw / Pitch keys are left out, its place, roll and FOV keys stay. It can follow a lobby player
    too (the game aims it live). **Track on X / Y / Z** (under it, all ticked): the axes it follows the runner on.
    **X / Y** turn it left and right after them, **Z** tilts it up and down after them. Untick **Z** and it only turns
    left and right: its **Pitch** keys set the tilt. Untick X and Y and its **Yaw** keys set where it points. Tick only
    **X** (or only **Y**) and it turns after their moves along that axis alone; the other stays where they were when
    the shot starts on the cut track (a lobby player's shot: when it came on screen).
  - **Chase**: follows the runner's path. **Distance**, **Around the runner** (0.0 to 359.9°: 0 = behind, 90 = their
    right, 180 = in front, 270 = their left) and **Height** place it, turning as they turn. *Lag* keeps it that many
    seconds behind on the path, *Look ahead* aims that far in front, *Side offset* shifts it sideways.
  - **Orbit**: circles the runner (or the Center X / Y / Z with **Fixed center** ticked) at *Radius* and *Height*,
    turning *degrees / s* from its *Start angle*, looking at the middle. Its **X / Y / Z keys move it off the circle**: X farther out (− = in),
    Y to its right, Z up, in cm (0 = on the circle). **Yaw / Pitch keys** turn it away from the middle (framing). Keys
    from **K**, the game or a double-click are turned into these offsets, so the camera is where you keyed it.
  - **Tracking**: moves with the runner. Three boxes place it:
    - **Distance (cm)**: how far from the runner, across the ground (350 to start).
    - **Around the runner (°)**: 0.0 to 359.9, in tenths of a degree. 0 = behind, 90 = the runner's right,
      180 = in front, 270 = their left. Typing 370 gives 10.0.
    - **Height (cm)**: how high above the runner (110 to start).

    With *Turn with runner* = 1 the camera swings round as the runner turns, so 0 is always behind them. With 0 it keeps
    the side it has at the start of the timeline. *Smoothing* takes out the runner's small jitters. Yaw / Pitch keys move
    the runner around the picture.
    To move the camera during the shot, key X / Y / Z instead: an offset from the runner, turned with the running
    direction. Keys from the game (**K**, F8, Record) are turned into offsets, so the camera shows exactly the view you
    flew. Once it has X / Y / Z keys, those place it and the three boxes are grayed out. **Place by Distance / Around**
    removes the X / Y / Z keys and fills the boxes from where the camera is at the playhead (Undo brings the keys back).
  - **Tripod**: stays put and turns to follow the runner.
  - **Runner POV**: through the runner's eyes, as if they were playing. VCT makes this view itself from the replay (the
    game's spectator mode is not used, so there is no gray picture, no spectator time bar and no wait at the start):
    - the eye 64.3 cm above the runner standing, 26.8 cm crouched or sliding (measured from the game's own camera);
    - the replay's look, no tilt;
    - your own FOV, plus the game's +10° while crouched or sliding. VCT shows (and keys) that same FOV.
    While it is on screen in **Path Cam** your player is hidden, paused too. Two boxes on the camera:
    - **Show the runner's hands** (on by default): the runner's arms in view, as in the game. Off: that runner is hidden.
    - **Show the HUD and the runner's inputs** (off by default): the game's HUD, and its input viewer showing the keys the
      runner pressed (shown even if you keep the input viewer off in the game). The HUD's speed and timer are the
      runner's: their speed as the game's own ghost view shows it, and their run time at that moment (both go back to
      your player's when the shot ends). VCT checks the game's timer first; if a game update ever moves it out of reach,
      the timer stays your player's and only the speed is the runner's. Off: the speedometer / crosshair / timer and the
      input viewer are hidden.
    The project's other runners stay in the picture. *Game blend* sets how much of the FOV change is used.
  - **Runner** (when the project has more than one): the runner the camera follows (Tracking, Chase, Orbit, Tripod, Runner
    POV, LookAt, auto focus).
  - Changing a camera's kind between Keyed, Tripod, Tracking and Orbit keeps the places its keys showed.
  - Any camera can **Convert to keys** for hand-tuning.
  - Rotation: per-channel Euler, or Quaternion for smooth turns with no flips.
- **Project**: Duration, *Replay start (s)*, bake rate, the runners, cuts, markers, music, planes, the World look.
- **Settings**: everything sent to the game, as a list of pages (each row shows its state; click it to open, **‹** to go
  back):
  - **Connection**: **Disconnect** (puts the game back as it was), **Reinject** (loads vct.dll into the game again) and
    **Send everything** (sends the whole project to the game again, if the two ever differ)
  - **Ghost**: POV on / off, Drive, Release, *Load the project's replay*, *Clear* (takes the replays out of the game),
    *Head fix*, *Replay sounds*
  - **Overlay** and **Scene** (hide HUD, *Hide nameplates during playback*, *Hide player during playback*, *Play in third
    person*, ghost opacity, ghost look, the HUD while playing, *Player opacity*, *Fog*; see [In The Game](#in-the-game))
  - **Free camera**: speed / sensitivity / FOV. Until you type a FOV, it is the game's own (your FOV setting); **Use the
    game's FOV** goes back to it. **Jump the free camera to the VCT camera** puts it where the shot's camera is.
  - Overlay, Scene, Free camera, *Head fix* and *Replay sounds* are kept as you last set them, for every project (a new project and an opened
    one start with them).
  - **Player tracking** for the free camera (below)
  - **Record**: turns a flight into keys. *Pos tol* / *Rot tol*: how far the keys may stray from what you flew, in cm and
    degrees (smaller = more keys).
  - **Hotkeys** (below), **Console** (sends a command to the game's own console: see [Console Commands](#console-commands)) and the **Log**
    (its bottom corner shows the build: `Build 1.4.56 · <date>`, and the game's vct.dll version when connected; send it
    with a bug report)
  - **Appearance** and **Plugins** (see *Plugins*)
- **Hotkeys**: each row shows its key. Press **Capture**, then the key (**Cancel** stops waiting). A key another hotkey already uses is
  refused. Your keys are kept for every project (not saved in the `.vct`, not part of Undo); **Default keys** puts them all
  back.
- Every button, box and list has a short tooltip.
- **Hint bar** (bottom left, like Blender's status bar): what the mouse buttons and keys do where the mouse is. It changes
  while you hold **Shift**, **Ctrl** or **Alt**, and during a drag it shows what those keys change in it (e.g. Alt while
  moving keys = off the frame grid).
- Clicking outside a text box ends the edit (its value is kept) and takes the cursor out.
- **Drop-downs and the mouse wheel**: double-click a drop-down, then each wheel notch over it picks the next (down) or
  previous (up) option, until you click anywhere else. Without the double-click the wheel scrolls the panel as before.

## Several Runners

A project can hold several runs of the same level, e.g. a race between two players:
- Load the first run (it sets the project's level and the timeline's length), then select another run of that level in
  Replays and press **+ Runner** (or right-click → Add as another runner). Online runs work too (downloaded first).
- Every runner plays on the same clock: R (the replay time) is the same for all of them, in the 3D view and in the game.
- Each camera follows one runner: its **Runner(s)** box (Camera tab). New cameras follow the main runner.
- The Project tab lists the runners, each in its 3D color with how many cameras follow it. The **star** marks the main
  runner (filled); click an empty star to make that runner the main one (the others keep their cameras). **Remove**
  takes a runner out of the project and the game (its cameras follow the main runner). The main runner has **Remove**
  too: the next runner becomes the main one.
- **Each runner's own look**: the settings button (gear) next to a runner's star opens its settings:
  - **Ghost Appearance**: **Scene Default** (as Settings → Scene → Ghost look), **Real Player** or **Ghost**, for that
    runner only. E.g. your run as a real player racing ghosts.
  - **Opacity**: that runner's own opacity, independent of the Scene's ghost opacity and its keys. Until you set one the
    runner is on the Scene default (the box shows the Scene's value, dimmed). **◆ Key** keys the box's value at the
    playhead on the runner's own timeline row (see *Opacity / fog*): its keys play while VCT's camera path is on screen,
    its value the rest of the time. The reset button puts it back to the Scene default (its value and its keys go; Undo
    brings them back). It shows on the Ghost look only: the game draws a Real Player solid.
  - **Volume**: that runner's replay sounds (footsteps, jumps, landings, wind…), 0 – 200%. The reset button puts it
    back to 100% (as the game plays them). Replay sounds must be on (Settings → Ghost).
  - Saved with the project, undoable; the gear turns red when a runner has settings of its own. A runner keeps them when
    it becomes the main one.
- A Runner POV shot hides only the runner it looks through (none with *Show the runner's hands*).
- **The free camera can track any of them**: Settings → Player tracking lists the project's runners by name (the main
  one first) beside the lobby's players; the **Track** button on a runner's row does the same, and **F11** goes through
  them too. A camera *Set by Player Tracking* with one runner as the target films that runner's shot. Removing a runner
  lets go of it (the target goes back to Auto).

## Live Runners: Your Multiplayer Lobby

In a multiplayer lobby, VCT finds the other players by itself (also when someone joins or leaves later):
- The Project tab lists them under **LIVE IN YOUR LOBBY**, each with its color, and whether they're live, paused,
  spectating or finished. The 3D view shows where they are (on the project's level).
- **Track** turns the free camera on and follows that player. **Hands off (F5)** works too: you play, the camera
  films them.
- **F11** in the game picks who to track: auto → you → the replay → each player in the lobby → back to auto. It
  works while hands off too, and the overlay names who it is.
- A player who pauses or spectates is not in the level (the game parks them out of sight): the camera holds still until
  they're back.
- **Several at once**: Settings → Player tracking → **+** adds Target 2, Target 3… up to Target 8 (a full lobby), **−**
  takes one out. The free camera keeps everyone in the list who is in the level in the picture: it aims at their middle
  and Follow backs off as far as it needs to. **F11** changes the first Target only.
- **Timeline cameras on them**: a Tracking, Chase, Orbit, Tripod or Runner POV camera can follow a lobby player. Pick
  them in its **Runner(s)** box (Camera tab). In Path Cam the game works that shot out live from where they are now,
  with the camera's own settings and keys (a Tracking camera's keys are its offset from them). A Runner POV looks out of
  their eyes. While they're paused or not in the level, the camera holds still.
- **Set by Player Tracking** (last in the Runner(s) box, not for Runner POV): the camera follows the targets of Settings
  → Player tracking, several framed together. The small button beside it opens that page. With the replay VCT drives
  as the only target, the shot is exactly as you see it in the editor.
- A live shot is worked out in the game, so the 3D view and the preview show it on the main runner. Blends into or out
  of a live shot play as cuts, and camera shake isn't added to it. FOV, roll and focus still come from the timeline.
- **When someone is gone**: if you leave the lobby or disconnect, or a player is not in the lobby for 15 s, the Target
  naming them goes back to Auto, Target 2 – 8 naming them are removed, and their cameras go back to the main runner. The
  status bar says what changed (Undo brings it back). A level change in the lobby doesn't count.
- A camera path (Keyed) still needs a replay. To keep a free-camera shot of someone, **Record** the tracked take (it
  becomes keys).

## B-roll (no runner)

Shots of a level with nobody running it:
- Replays: **double-click a level's name** (the group header). The project gets that level with no runner; its cameras
  and timeline length stay. Connected, the game opens the level if needed (asked first).
- Or remove every runner in the Project tab (the last one's **Remove**): the level, timeline and cameras stay.
- The game then shows no ghost: VCT takes out the ones it shows, also those the game loads by itself (its *auto-load
  best local ghost* when a level starts or restarts). Path, Free Cam and the clock work as usual. A new project (no
  runner yet) does the same.
- To keep the game's own ghosts in a project with no runner, tick Settings → Ghost → **keep the game's other ghosts**
  (then only VCT's go). **Drive** there makes VCT drive the ghost the game shows, runner or not.
- Set the length with **Duration** (Project tab). Key the cameras: Tracking, Chase, Orbit, Tripod and Runner POV have
  nobody to follow.
- **Ctrl+Z** brings the runners back, in the game too. To add one later, double-click a run in Replays.

## Record That (custom replays)

The game saves a replay only for a new best. **Record That** saves the run you are playing, or the one you just played,
as a replay of its own:
- In the game press **F2**, or press **Record That** at the top of VCT, left of Game Cam (VCT connected). Any time in a
  run, or after it ends.
- Which run: the one in progress (from its start to now); after a finish, the finished run; after a restart (before
  you get going again), the run before the restart when the game still has it.
- **After a fall**: when you fall off the level the game throws that run away on the respawn (it keeps no copy). VCT
  keeps its own copy of the run you are playing, so Record That right after the respawn (before you get going again)
  still saves it: "the run before your respawn". Leaving a level does the same: right after, Record That saves your
  run on the level you left. Path Cam and Free Cam never end your run.
- It shows up in Replays with a pink **CUSTOM** label (the **Custom** filter lists only these). Load it, add it as a
  runner or watch it like any other replay.
- The files are kept in `%LOCALAPPDATA%\VCT\Custom\<level>\`, in the game's own replay format. VCT never writes into the
  game's own replay folder, so your best times and the game's auto-loaded ghost are untouched. Right-click a Custom run
  → **Delete Custom run…** to remove one (it goes to the Recycle Bin).
- A run that isn't finished has no checkpoint times.
- **Samples per second** (the settings button right of Record That): the game records 20 samples a second. Set a higher
  number, like 240, and VCT records your own run that finely while it is connected. It takes one sample per game frame at
  most, so your frame rate is the limit. It counts from the next run you start. The runs the game itself saves and uploads
  to the leaderboards don't change, and other runners stay at 20. Hover over a run in Replays to see its rate. The game
  stands still for about 2 seconds per minute of run at 240 while it loads one.
- **Include all runners in replay** (the settings button right of Record That): VCT also records everyone else in your
  lobby, with the game's own recorder, from when you tick it (and from when a player joins). Record That then saves
  their runs over the same time as yours, next to it. In Replays your run shows **+ N runners**; loading it loads them
  as the project's runners too (8 in all at most), lined up with yours. Deleting it deletes them with it. VCT keeps the
  last 15 minutes of each other runner. The setting is remembered.

## Music (beat-sync editing)

Put a song on the timeline to cut and key to its beat:
- **Music…** (timeline bar) picks a song (mp3, wav, m4a, aac, wma, flac). VCT reads it, finds its BPM and adds a **Music**
  row under the Cut track with its waveform. With a song loaded the button is **Music ▾** (the song's menu).
- **Drag the Music row** to move the song along the timeline (it snaps to frames; hold Alt for free). One Undo step.
  A click on the row moves the playhead there; double-click the row's name for the music settings.
- **Beats** (timeline bar) draws beat lines across the timeline from the BPM, with stronger bar lines and bar numbers on
  the Music row. **Snap** makes the playhead, keys (dragged or added), cuts and right-click "here" actions stick to a beat
  line within 10 px (Beats on; hold Alt to place freely).
- **Right-click the Music row**: Replace music…, Remove music, Mute, Volume (100 / 75 / 50 / 25 %), Show beats, Snap to
  beats, Bar 1 here, Start the song here, BPM ▸ (Double ×2, Half ÷2, Find it again), Music settings….
- **Project tab → MUSIC**: Starts at, Volume, Mute, Beat lines, Snap to beats, BPM (type your own), Beats/bar
  (4), First beat, × 2 / ÷ 2 / Find BPM / Bar 1 at playhead, Replace… / Remove.
- The BPM is found from the song's beats. Some songs come out at half or double tempo (80 instead of 160): **× 2** or
  **÷ 2** fixes it, or type the BPM. If the lines sit between the beats, put the playhead on a beat and press **Bar 1 at
  playhead**.
- The song plays while the timeline plays forward, in the editor or following the game, at the playback speed. It pauses
  when you stop, scrub or rewind, and is silent before its start and after its end. The song plays from VCT, not inside
  the game: a recording of the game's sound alone leaves it out (desktop sound has it). For the final video, lay the song
  in your video editor at the same place.
- It is saved with the project (the file's path, where it starts, BPM, beat grid). If the file is missing when you open
  the project, the settings are kept, the row shows a placeholder and the status says so; VCT also looks for a file of
  the same name next to the project.

## Keyframing

- **K** (or **+ Keyframe**, or **F8** in the game) keys the whole pose (X Y Z Pitch Yaw Roll FOV) at the playhead, from the
  game's camera when connected (fly there with the free camera first).
- **Single channels**: expand a camera (▸) and double-click a channel row (or right-click → Add a key here) to key just that
  channel, e.g. only Yaw, or only FOV, at the time you clicked. The key gets the value it has **now**: X, Y, Z, Yaw, Pitch,
  Roll, FOV, Focus and Aperture from the camera you are looking through (the game's camera when connected: fly there first;
  else the VCT camera or the 3D view), the other channels their value at the playhead. Then set its value in the
  inspector, or drag it in Curves. Every channel has its own keys and curve.
- **◆ beside each channel's name** (expanded camera): keys that channel at the playhead, with its value now (as above). It
  is filled when the channel has a key at the playhead.
- Besides the pose there are:
  - **Focus / Aperture**: depth of field (Focus 0 = off). The camera's *Auto focus* setting (or **AF** in the timeline
    bar) keeps the runner sharp instead.
  - **LookAt** (0–1): aim at the runner.
  - **Game blend**: mix in the game's own camera.
  - **Shake**: handheld noise.
- Yaw takes the short way round: 170° → 190° turns 20°, not 340°.
- **Opacity / fog** (the timeline row under *Speed (time)*; ▸ opens it): **Player opacity**, **Ghost opacity** and **Fog**
  can change during a shot.
  - Double-click a row to key it there (with its value at the playhead), or right-click it → **Add a key here**.
    Right-clicking a row's **name** (the left column) keys it **at the playhead** instead. Double-click *Opacity / fog*
    itself (or right-click → Key all three) to key all three. Or use **◆ Key** next to each value in Settings → Scene: it
    keys that value at the playhead.
  - Values are 0 – 1. Set them in the inspector or drag them in Curves, like any channel. Each row's value at the playhead
    shows on the right of its name.
  - The keys play whenever VCT's camera path is on screen: in Path Cam (scrubbing, paused or playing) and while the
    timeline plays in the free camera. The rest of the time, the Scene values apply.
  - A row with no keys just uses its Scene value.
  - **Runners' rows**: a runner whose opacity differs from the Scene's (a value or keys of its own, from its settings
    pop-up in the Project tab) gets a row of its own under **Ghost opacity** (e.g. *Runner 2 · name*), in its 3D color.
    The small ▸ on *Ghost opacity* opens / closes them. Key them like the other rows; right-click a runner's row →
    **Back to the Scene's ghost opacity** to take its value and keys away.
- **Speed lock**: select a range of keys and use **Speed lock this range**. The camera then moves at one steady speed along
  that part of its path, with ease in / out at the ends. The inspector shows the speed in cm/s and km/h.
- **Record**: in Settings → Record, fly the free camera and press Record. The take is turned into a small set of keys you can
  edit.

## Planes (pictures in the level)

A plane is a flat picture (a logo, a sign, a title card, an arrow…) placed in the level. It shows in VCT's 3D view and as an
outline in the game, and the render draws it in its own **Planes** layer, hidden by walls and runners as if it were really
there.
- **Add plane** (the 3D view's bar, or **+ Add plane…** in the Project tab): pick a picture (PNG, JPG, BMP, GIF, TIFF
  or WebP; PNG keeps transparency). The plane goes in front of the 3D view, upright, facing it, in the picture's shape. One Undo
  removes it.
- **Select** it by clicking it in the 3D view, or with **Select** on its card in the Project tab (**PLANES**). A selected
  plane has the 3D view's move arrows: drag them to move it. Selecting a key deselects the plane, and the other way round.
- Its card in the Project tab:
  - **Name** (shown in the 3D view and the game), **Picture** (**Browse…** for another).
  - **Width / Height** in cm; **Keep shape** keeps the picture's shape while you change one of them.
  - **X / Y / Z**, **Yaw / Pitch / Roll** (the way a camera looking at its front would face), **Opacity**.
  - **Two-sided**: from behind it shows the picture mirrored (untick it: nothing from behind).
  - **Show**: untick it to hide the plane everywhere (the 3D view, the game, the render) and keep it in the project.
  - **Move here** (in front of the 3D view), **Face the view**, **Stand upright**, **To the game camera** (5 m in front of
    the game's camera, when connected), **Go to it** (the 3D view looks at it).
- **Planes** in the 3D view's bar shows or hides them in the 3D view only.
- **In the game**: each plane is an outline with its name (the selected one yellow), only while the shot is paused or you
  are flying. It is never drawn while the shot plays and never in a render.
- **Render**: tick **Planes** in the Render window (it is there when the project has a plane). The Planes layer is the
  pictures alone, transparent everywhere else (ProRes 4444, PNG or FFV1; on black with the others). Put it **on top** of
  the other layers in your editor (Normal blend mode). The planes' pictures are drawn as they are: the game's light and
  fog don't change them.
- The project keeps each picture's file path, not the picture itself: keep the file where it is, or next to the project
  file (VCT looks there too, also for the sky's and surfaces' pictures). A missing file shows as a gray card with a warning
  on its card. Big pictures are scaled to 2048 on their longest side. Up to 64 planes.
- Planes stand still (no keys yet).

### Text Planes (text that moves with the camera, in any editor)

A text plane is a plane whose picture is text that VCT draws for you. It sits in the level like any plane, so it moves with
the camera by itself in every shot. It comes out on the render's Planes layer, so any video editor can use it (CapCut,
Premiere, Resolve, Vegas…) with no motion tracking in the editor.
- **Add text** (the 3D view's bar, or **+ Add text** in the Project tab): a text plane saying "Text" goes in front of the 3D
  view, upright, facing it. Its text box takes the keys at once, so just type. One Undo removes it.
- Its card in the Project tab:
  - **Text**: type it; Enter starts a new line. It shows in the 3D view and the game as you type, and each visit to the
    box is one Undo step. The plane's name follows the first line until you give it your own name.
  - **Font** (any font on this PC), **Bold**, **Italic**, **Shadow** (soft, down and to the right).
  - **Color**: click the swatch for Windows' color picker, or type `#RRGGBB` (`#AARRGGBB` for see-through; names like
    `red` work too).
  - **Size (cm)**: one letter's height. The plane's width and height follow the text.
  - **Outline**: its width (% of a letter's height, 0 = none) and its color. **Box**: a rounded box behind the text, how
    solid (0 % = none) and its color.
  - **Lines** (when there is more than one): left, middle or right.
  - Then the same as a picture plane: **X / Y / Z**, **Yaw / Pitch / Roll**, **Opacity**, **Two-sided**, **Show**, **Move
    here**, **Face the view**, **To the game camera**, **Go to it**.
- The text is drawn sharp (320 pixels a letter; long lines a little less, up to 2,048 pixels on the longest side). Far too
  much text for one plane shows a warning: split it into a few planes.
- A project opened on a PC without its font draws with another font (the card says so).

## World Look (sky, surfaces, wireframe, hidden buildings)

The Project tab's **WORLD LOOK** card changes how the level looks in the game, and renders record it. It is saved with
the project. The game shows it while VCT is connected; the level goes back to normal when VCT closes or disconnects, and
**Back to normal** on the card undoes all of it at once. Every change is one Undo step.
- **Sky**:
  - **The level's own**, any of the game's skies (Menu, Nightlife, Atago, Foire, Streetlife…) or its sky pictures
    (Autumn field, Orchard road, Industrial sunset, Overcast).
  - **Your picture (.hdr / .exr / .png)…**: any equirectangular (2:1) picture, also .jpg. HDR / EXR keep the bright sun.
  - **Plain color**: one color (black is good for wireframes and keying).
  - **Turn (°)** turns the sky around; **Brightness %** (100 = as it is).
- **Surfaces** (the level's walls, floors and props):
  - **Tinted**: the level's own materials times a color.
  - **One color (lit)**: one color everywhere, still lit and shaded by the game.
  - **A picture (lit)**: one picture on every surface; **Tiling** sets how often it repeats (1 = the level's own).
  - **Flat color (no light)**: one color with no light or shade (silhouettes, mattes).
- **Wireframe**: tick **World**, **Runners** or both.
  - **World**: the level drawn as lines (it overrides Surfaces). Replays keep their own look.
  - **Runners**: replays, players and VCT's runners drawn as lines in the line color, whatever look they have.
    A runner with the real player's face shows the plain head under its face and hair instead, so the whole head has the same line
    spacing as the body.
  - **Style** (for both): **See-through lines** (every line shows) or **Hidden lines (solid black)** (walls and bodies
    hide what is behind them).
  - **Line color** (for both).
  - Tip: Sky → **Plain color** (black) and **Fog** at 0 (Settings → Scene) make the lines stand out.
  - Renders record it. The **World** layer puts the level's lines on a see-through background. In the World and Runners
    layers the lines' transparency follows their smooth (anti-aliased) edges, so lines stay whole while the camera or the
    runner moves, and blending the layers looks like the Full picture. Set these clips to **Premultiplied** in your editor;
    if it has no such setting and the lines get dark edges, render with **Transparency** → **Straight**.
- **Player hitbox**: tick **Show** to see the capsule the game collides with, drawn as lines around every runner. It gets
  shorter when they crouch or slide. Pick its color below. Your own shows while a VCT camera is on or you play in third person,
  not in the first-person view.
- **Hide buildings**: right-click a piece of the level in the 3D view (see 3D view above). Hidden pieces vanish from the
  game and from renders; you can still walk into them (only how it looks changes). **Show all** on the card brings every
  one back. The 3D view shows them faint red.
- Some levels repeat one mesh many times as a group: **Hide every copy of this piece** hides them all. Copies in such a
  group are hidden in Path Cam, Free Cam and renders only, and you fall through where they were; in Game Cam, where you
  play, they are there as always.
- Some levels are built as **one piece** in the game (Ozempic 06 is: every wall and pillar is one mesh). There the menu says
  so, and **Hide the whole level in the game** hides all of it; a single pillar of such a level can't be hidden on its own.
- The first time on a level, VCT reads its pieces again (a fraction of a second) so the 3D view knows which is which.

## Plugins

VCT loads plugins: C# files (or DLLs) that add commands and small windows. Put one in the `Plugins` folder next to
VCT.exe (**Settings → Plugins → Open Plugins folder**) and start VCT again; VCT compiles a `.cs` file itself. Settings →
Plugins lists them (on, off or error) and turns each one on or off; while one runs, the top bar has a **Plugins ▾** menu.
`Plugins\Samples\ShotList.cs` is an example (copy it up into `Plugins` to try it). How to write one: **PLUGINS.md**. A
plugin runs with VCT's full rights: only use plugins from people you trust.

## Render a Video

**Render…** in the file bar saves the shot as a video file. It needs **ffmpeg** (free). VCT doesn't include it: on
ffmpeg.org/download.html pick a Windows build ("full" or "essentials"), unzip it anywhere, and pick that folder once in the
Render window.
- The game plays your camera path frame by frame and VCT hands each finished frame to ffmpeg. The frames are exactly
  1 / fps of timeline time apart however long the game takes to draw one, so the video is smooth even at a frame rate the
  game can't reach. The game shows the shot while it renders, slower or faster than real time.
- **ffmpeg**: ffmpeg.exe, or the folder you unzipped it to (VCT finds `bin\ffmpeg.exe`). VCT checks which formats it has
  and whether NVIDIA encoding works on your PC.
- **Range**: the whole timeline, **Loop In → Out**, or **Custom** (from / to in seconds). The window shows the length and
  the number of frames.
- **Frame rate**: 24, 25, 30, 48, 50, 60, 120, 144 or 240 fps. Above 60 fps a layer has more frames than a 60 fps edit shows (240 fps = 4×), which only
  slow motion uses, and your editor still has to read them: render shots that play at normal speed at 60 fps. The window
  says so when you pick more than 60.
- **Format**:
  - **H.264 MP4**: plays everywhere. **NVIDIA** = the graphics card encodes it (fast); **CPU** = any PC (slower).
  - **H.265 MP4**: smaller files; **10-bit** possible (the game draws 10-bit color).
  - **ProRes 422 HQ MOV**: big files for video editors.
  - **FFV1 MKV**: lossless, every pixel exact; very big files.
  - **ProRes 4444 MOV**: for video editors, keeps transparency (the World, Runners, Fog and Planes layers).
    - **Lighter files for editing** (on unless you untick it): the layers with no transparency (Full picture, Sky and
      the matte) are H.265 10-bit `.mp4` instead, at a fixed high quality; World, Runners, Fog and Planes stay ProRes 4444 with
      8-bit transparency at a lighter quality setting (still indistinguishable by eye; the transparency itself is kept
      exactly). Editors such as CapCut decode ProRes on the CPU but H.265 on the graphics card, so stacked layers take
      far less of the CPU. Untick it for full-quality ProRes 4444 everywhere (16-bit transparency).
  - **PNG images**: a folder of numbered 16-bit pictures per layer; keeps transparency.
- **Quality**: **Constant quality** (lower = better; 18 looks clean) or a **Bitrate** in Mbit/s.
- **Size**: the game window's size, or 2160p / 1440p / 1080p / 720p when the window is bigger (never scaled up: for a 4K
  video, set the game to 4K).
- **Layers**: tick one or more. Each layer is its own file, and the shot plays once per layer, with the runners in
  the same pose in each (the game plays up to 2 seconds before your shot first):
  - **Full picture**: the game as you see it.
  - **World**: the level's geometry only: no runners (the replay and the player), no fog, sky or clouds. Where the
    sky was is transparent with ProRes 4444, PNG or FFV1, black with the others. The level is lit as in the Full
    picture.
  - **Runners**: only the runners, on a transparent background with ProRes 4444, PNG or FFV1, on black with the others.
    A runner behind a wall or a platform is hidden by it, as in the Full picture.
  - **Sky**: only the sky and fog. With the Fog layer ticked too, only the sky (the Fog layer has the fog).
  - **Fog**: only the fog, see-through: thin in front of what is near, thick far away, so it sits right on top of the
    other layers. Transparent with ProRes 4444, PNG or FFV1 (on black with the others). Stack the layers in your editor
    as **Sky, World, Runners, then Fog on top**, all with the Normal blend mode. With Runners ticked too, the fog stops
    at the runners (thin in front of a runner close to the camera).
  - **Fog for**: how your editor mixes the layers. **Normal blending (most editors)** fits editors that mix in the
    picture's own colors (DaVinci Resolve, After Effects' default, Premiere with *Composite in Linear Color* off).
    **Linear-light blending** fits editors that mix in linear light (Premiere's default *Composite in Linear Color*,
    After Effects with *Blend Colors Using 1.0 Gamma*). If the fog looks too thin or too thick, try the other one.
  - **Planes**: the project's planes alone (see Planes above), hidden by walls and runners. Transparent with ProRes 4444,
    PNG or FFV1. Put it on top of every other layer. Only there when the project has a plane.
  - **Path**: the runner's path as a line, alone, hidden by walls and platforms in front of it. Transparent with ProRes
    4444, PNG or FFV1 (on black with the others). Put it on top of the other layers. Only there when the project has a
    runner. Its options show while it is ticked:
    - **Path of**: **Main runner** (the project's replay) or **All runners in the project** (one line each).
    - **Path part**: **Whole path** (start to end, in every frame), **Behind the runner** (a tail of the last N seconds
      that follows them) or **Ahead of the runner** (where they go in the next N seconds).
    - **Path look**: its color (the swatch or #RRGGBB) and width in pixels at 1080p (wider at 1440p / 2160p so it looks
      the same).
  - **All separate** ticks all of them (untick it to go back to the Full picture only). Path stays as you set it.
  - The files are named after the clip: `name.mp4`, `name_world.mp4`, `name_runners.mp4`, `name_sky.mp4`,
    `name_fog.mp4`, `name_planes.mp4`, `name_path.mp4`. The layers line up frame for frame for replays. The live player moves differently each time, so use
    a replay for layers.
  - Not in the Fog layer: the small local fog volumes some levels have (they stay in the Full picture only).
- **Runner matte**: one more file, `name_matte`, white where a runner is and black elsewhere, for any editor's
  luma / track matte (works with every format). It comes with the Full picture or the Runners layer. It shows the whole
  runner, also behind a wall; the Runners layer's own transparency is the one cut by the level.
- **Keep shadows between layers**: World keeps the runners' shadows, and Runners keeps the shadows the hidden level
  casts on them. Untick it for no shadows across layers.
- **Transparency** (World, Runners, Fog or Planes in a transparent format): **Premultiplied** keeps edges, glows and motion blur as drawn
  (most editors: set the clip to premultiplied); **Straight** for editors that want it.
- **Hide the game's HUD and menus**: on unless you untick it. VCT's own lines (path, cameras, guides) and messages are
  never in the video.
- **Include Audio**: the game's sound too. Before the pictures, the shot plays once more in real time (the range + 1 s)
  while VCT records what the game plays. The game stays audible during that pass even when it is not the window in
  front (it is normally silent then), and goes back to silent after. The sound goes into the **Full picture**'s file
  (AAC in MP4, including the Lighter files' Full picture; PCM in ProRes MOV; FLAC in FFV1 MKV); without a Full picture, or with PNG pictures, it is saved next
  to them as `name.mp3`. It is the game's own sound (footsteps, the level's music…), not VCT's Music track: add that
  in your video editor. A live player plays differently each time, so use a replay when the sound must match.
  The sound pass plays straight through to the range's end, also when the project loops.
- **Save to**: the folder (`Videos\VCT` at first; **Browse…** to pick another). VCT remembers the last folder.
- **Name**: the clip's name. The file is the name + the format's ending (`.mp4`, `.mov`…); it starts as
  `<project>_<date and time>` and gets a new time after each render unless you typed one. When the render makes more
  than one file (several layers, a separate sound file, a matte), they all go into a folder of that name inside
  **Save to** (`Save to\<name>\<name>.mp4`, `<name>_world.mp4`, `<name>.mp3`…). Render asks before it
  replaces files of the same name. **Open the folder when it is done** shows it.
- The Scene settings act as they do when a shot plays (the hidden player, the game's speed / timer switches).
- While it renders, the in-game hotkeys and VCT's camera buttons wait. Keep the game window open (not minimized) and the
  same size. **Stop** (or closing the window) ends it and keeps the video so far.
- Under the progress bar, one line says how it is going or how it went. The files it wrote, ffmpeg's messages after a
  failure, and sound notes are in **Details ▾** below it (it has its own scroll bar; **Copy** puts them on the clipboard
  for a bug report). It stays open or closed as you left it.
- **Render Screenshot** (beside Render): the frame at the playhead, seen from where you are looking now (Game Cam, Free
  Cam or Path Cam), as 16-bit PNG pictures.
  - It makes each ticked layer: `name_shot_<time>s.png` (Full picture), `_world`, `_runners`, `_sky`, `_fog`, `_planes`
    (when the project has planes), `_path` (when it has a runner), and `_matte` when **Runner matte** is ticked.
  - More than one picture goes in a folder of that name inside **Save to**; one picture goes straight into Save to.
  - World, Runners, Fog, Planes and Path keep their transparency.
  - It uses the window's Size, HUD, shadows, transparency and Fog choices; the Format is not used.
  - The game plays each layer for a moment before its frame (as for a video), so it takes a few seconds.
- The window is never taller than the screen it is on. On a short screen the settings scroll, and **Close / Render
  Screenshot / Render** always stay at the bottom. If it grows past the screen's edge, it moves back onto that screen.
- Afterwards everything is as it was: the camera mode, the playhead, play / pause, the overlay, the HUD and the game's own
  frame rate.
- HDR on in the game: turn it off to render (VCT can't save HDR frames).

## Files

- **Projects**: `*.vct` (New / Open / Save / Save as). The **▾** beside **Open** lists the five projects you opened or saved last;
  point at one for its whole path.
- **Autosave**: every minute to `%APPDATA%\VCT\autosave\`, one file per session (the newest 30 are kept). If VCT or
  Windows went down with unsaved changes, VCT offers that copy at its next start.
- **Sharing a project**: a `.vct` holds the settings and the places of its files, not the files: send the replays, pictures
  and music with it, in the same folder. A project finds its replay here by name when the saved path doesn't exist. Places
  under your Windows user folder are saved without your user name.
- A project from someone else can name files on another computer (`\\server\…`). VCT asks before it opens any of them.
- A project saved by a newer VCT says so when an older one opens it.
- **Undo / redo**: covers every edit.
- **Export**:
  - **Camera CSV**: per frame T, R, X, Y, Z, Pitch, Yaw, Roll, FOV, Focus, Aperture, camera.
  - **Runner path CSV**.
  - **Runner path OBJ (polyline)**: the path as a line, in meters.
  - **Blender JSON**: a per-frame camera with location, rotation in radians and FOV, ready to import onto a Blender camera.

## Shortcuts (editor)

| Key | |
|---|---|
| Space | play / pause |
| K | key the pose |
| Del / Backspace | delete selected keys |
| Ctrl+Z / Ctrl+Y (or Ctrl+Shift+Z) | undo / redo |
| ← / → | step a frame (Shift: 1 s) |
| ↑ / ↓ | previous / next key or cut |
| Num Pad . | frame the selected keys (3D view or curves) |
| Home / End | start / end |
| I / O | loop in / out |
| F | frame all |
| L | look through camera |
| Ctrl+A | select every key of the current camera |
| Ctrl+C / Ctrl+V | copy keys / paste at the playhead |
| Ctrl+S / Ctrl+Shift+S | save / save as |
| Ctrl+O / Ctrl+N | open / new |
| Esc | deselect |
| Ctrl+Tab | Keys / Curves |

## In The Game

Hotkeys work only while the game window has focus and VCT is connected:

| Key | |
|---|---|
| F4 | Game Cam (the game's own camera) |
| F6 | Path Cam / Free Cam: switches between VCT's camera path and the free camera (from Game Cam: Free Cam) |
| F7 | play / pause |
| F3 (hold) | rewind: the timeline runs backwards while held (the replay follows); playing goes on from there when you let go |
| Home | go to the start of the timeline |
| = / - (hold) | free camera: zoom in / out (FOV) |
| F8 | add a key at the current time, from the current camera |
| F9 | overlay on / off |
| F10 | hide / show the game's HUD |
| T | free camera: tracking off → look at → follow |
| F5 | free camera: hands off (you play, the camera keeps tracking) / take the controls back |
| F2 | Record That: save the run you are playing (or just played) as a Custom replay |
| F11 | free camera: next to track (auto → you → the replay → each lobby player; the first Target); also while hands off |

All of them can be changed in **Settings → Hotkeys**.

**Path Cam** blocks the player's controls: while VCT's camera path is on screen, keys and mouse don't reach your
character, so it can't be moved by accident. VCT's hotkeys still work, and so does Alt-Tab. **F4** (Game Cam) gives the
controls back. A gamepad is not blocked.

**The game's pause menu** works in every mode: **Esc** always reaches the game, and while its menu is open, the
keyboard and mouse go to the menu (in the free camera the mouse is let go and the camera holds still). Close the menu
and Path Cam / Free Cam carry on.

**Free camera**

| Input | |
|---|---|
| Mouse | look |
| W A S D | move |
| E / Q | up / down |
| Shift / Ctrl | ×4 / ×¼ speed |
| Mouse wheel | move speed |
| Right mouse + wheel | FOV |
| = / - (hold) | zoom in / out (FOV) |
| Z / C | roll |
| R | reset roll |

While the free camera is on, the game gets no keyboard or mouse input. While the game window has the focus, the mouse is
the camera, like in normal play: the cursor is hidden and stays inside the game window. **Alt-Tab** (or F6 to stop flying)
gives the mouse back. Coming back into the game never turns the view. Mouse sensitivity: **Sensitivity** on the editor's
Settings → Free camera page (1 = 0.07° per mouse count; it gets finer as you zoom in).

**Player tracking** (free camera; **T**, or Settings → Player tracking)
- **Look at**: you fly the camera as usual and it keeps the target in frame. The mouse moves the target around the
  picture instead of turning the view.
- **Follow**: the camera rides along with the target.
  - Mouse or A / D: go around it.
  - W / S or the wheel: distance.
  - E / Q: height.
  - Right mouse + mouse: framing.
  - *Follow turns with the runner* keeps the camera at the same side of the runner when it turns.
  - It starts from where the camera is, or 4.5 m away when the camera is far off. Its height glides over jumps, and the
    view tilts to follow instead.
- **R** centers the target again. A green diamond in the game marks the aim point.
- Tracking lasts for one flight: leaving the free camera (F6, Path, Game Cam) turns it off, and the next free camera starts
  untracked. Inside a flight, **T** goes off → look at → follow → off.
- **Target**:
  - *Auto*: the replay VCT drives (or the one you watch in POV), else you.
  - *Player*: always you.
  - *Ghost* (named after the main runner when the project has one): always the replay.
  - *One of the project's other runners* (by name): that runner's replay (see *Several runners*).
  - *A lobby player* (multiplayer): that player while they're in the level (see *Live runners*). **F11** in the game
    goes to the next one (the project's runners too).
  - **+** / **−**: Target 2 – 8. The camera keeps every target that is in the level in the picture (see *Live runners*).
- *Smooth* takes out jitter (seconds; 0 = none). *Aim* = how high above the feet to aim, in cm.
- **Hands off (F5)**: the game gets the keyboard and mouse back while the camera keeps tracking. Play the level and film
  yourself. Click into the game once so it takes the mouse. F5 again takes the controls back.
- **Record** a tracked take to turn it into keys. For a replay shot that stays editable, use a **Tracking** camera.

### Play in Third Person

**Settings → Scene → Play in third person** (off by default): in **Game Cam** you see your own character from behind while you
play.
- **Distance** (60 – 2000 cm), **Height** and **Side** (−500 – 500 cm; − = to the left) place the camera: 300 behind, 30 up and 0 to
  the side to start.
- Only the picture moves. Running, aiming, jumping and the runs the game records work exactly as in first person, and you still
  aim from your character's eyes, not from the camera.
- The camera comes closer when a wall or the ground is in the way, and goes back out when there is room. In a very tight spot
  you see the first-person view for a moment.
- Free Cam and Path Cam work as always (Free Cam starts from where the third-person camera is). It pauses while the game
  shows somebody else's view.
- With **Head fix** on (Settings → Ghost) your character has its face and hair.
- It is kept for every project, and it ends when VCT disconnects or closes.

### Overlay

**Overlay**: draws in the game view:
- the camera path (orange)
- the runner's trail (blue)
- keys with their view frustums (the selected key in yellow)
- the camera at the current time
- frame guides: letterbox (2.39:1, 1.85:1 or 16:9), rule of thirds, safe frame
- a line of text at the top left (the camera mode, the times, play / pause): **Settings → Overlay → Status text** turns
  off only that. **F9** turns the whole overlay off and on

It hides itself while a shot plays in Path Cam, so recordings come out clean. Disconnecting or closing VCT removes it at
once, and puts back everything VCT hid or switched off.

**Hide player during playback** (Settings → Scene, on by default): your character is hidden while the
timeline plays (Path Cam, or the free camera with the timeline playing) and back when it stops or pauses. VCT hides it
again every frame if the game shows it.

**Hide nameplates during playback** (Settings → Scene, on by default): the names over the runners and the lobby's other
players are hidden while the timeline plays (as above) and back when it stops or pauses. Your nameplate settings in the
game are not changed. (The game itself shows a runner's name only some way from your character: not right beside it, nor
very far away; seen at 10 – 20 m.)

**Player opacity** and **Fog** (Settings → Scene, 0 – 1, 1 = the game's own), in the game itself:
- *Player opacity* makes your own character see-through (0.3: the floor shows through it; 0: gone). It uses the game's own
  fade on the character's materials (the dithered fade the game uses when the camera gets close), so it looks like the game's.
  Ghosts keep *Ghost opacity*.
- *Fog* scales the level's height fog: 0 clears it (the level's backdrop goes dark, as the fog was what lit it), 0.5 halves it.
- Disconnecting, turning VCT off or closing it puts the game's own values back.
- Level geometry has no such setting: its materials are solid in the game and cannot be made see-through.
- All three (and *Ghost opacity*) can be keyed on the timeline, to change during a shot: see *Keyframing*.

**The game's HUD while playing** (Settings → Scene → *Hide speedometer, crosshair and timer while playing*, on by
default): while a shot plays (or a take records in the free camera), the game's own Speedometer, Crosshair and Timer
settings are off, and the input viewer is hidden too. Your own settings come back as soon as it stops, pauses or ends, and
while the game's menu is open. VCT changes them in memory only (it never writes your save file). If the game crashes in the
middle of a shot and one of them stays off, turn it on again in the game's settings. If you turn one on in the game's menu while a shot plays, it
stays on. A Runner POV shot with *Show the HUD and the runner's inputs* shows them instead.

**Ghost look** (Settings → Scene): *Real player* (the default) draws the ghost like a normal player instead of the white
ghost outline (the game's own footage-capture look). It also applies to ghosts loaded later. Back to *Ghost (the game's)* reloads the ghost
in place, at the same time. Disconnecting or closing VCT gives the ghost its normal look back.

**Head fix** (Settings → Ghost, on by default, kept for every project):
- The game's own player look has no face, and shows a black ball for a head. With Head fix on, VCT gives the ghost the player
  character's face and hair instead, as your own character wears them. Any other character the game draws with that black
  ball (a ghost made to look like a player with the game's `GhostFakePlayer` command, say) gets the face too while VCT is loaded.
- Your own face: the game hides your character's head from you, because the game is in first person. With Head fix on, VCT's
  camera shows it while Free Cam or Path Cam is on screen or you play in third person, and the game hides it again in first
  person.
- Unticking it takes the faces VCT added off at once and gives the game's own heads back (the black ball, and your head hidden
  from you). Ticking it again puts them back.

**Replay sounds** (Settings → Ghost, on by default, kept for every project): a replay makes the sounds your character
makes: footsteps (running, and on the wall in a wall run), jumps (wall jumps, wall kicks and quick hops too), landings (with
the thud the game adds), wall runs, wall climbs, mantles (pulling up onto a ledge) and slides, with the game's own sounds for the surface (concrete, metal, sand, water...)
at the game's own volumes, plus the rush of wind that grows with speed and the breathing that gets heavier the longer the
runner keeps moving. They play while VCT plays the replay forward (Path Cam, Free Cam, the timeline), from where the
runner is: farther away is quieter, and a runner far from the camera is out of hearing range. Scrubbing, rewinding and
jumps of the playhead stay silent, and so does the replay you race while you play (the game keeps that one silent); the wind
and breathing stop while the replay is paused. Untick it for the game's silent replays.

**Replays**: VCT uses the game's own ghost system:
- A ghost file must be for the level you are in. The game refuses others.
- While VCT holds the replay, the ghost follows VCT's timeline exactly: scrub, slow motion, loops, ghost POV.
- When paused, the ghost's animation freezes on the right pose.
- In **Game Cam**, with the timeline stopped, the project's ghosts race you: they start with your run and restart with it, as
  in the game without VCT. Move the timeline and they stand at the playhead until your next run starts. Playing the timeline,
  or Path Cam / Free Cam, puts them back on VCT's clock.
- When you restart the level, the game brings back your own best run by itself. It races you in Game Cam, but it isn't in your shots:
  when a VCT camera takes over, only the project's runners stay. To keep it, tick Settings → Ghost → **keep the game's other ghosts**.
- A ghost you pick in the game's leaderboard becomes the project's main replay, with its runner's name. VCT keeps its own copy
  of the run (the game deletes its download), under **Downloaded online runs**.

## Console Commands

**Settings → Console** sends a command to the game's own console. Type it and press Enter; capitals don't matter. What you change lasts
until you close the game. The useful ones:

| Command | What it does |
|---|---|
| `NoSubmit` | The game uploads no runs to any leaderboard. Type it again to turn uploads back on. Nothing on screen tells you which it is. |
| `FOV 60` | Locks the field of view (here to 60), over VCT's cameras too. `FOV 0` lets go of it. |
| `r.Fog 0` | All fog off (`1` = on) |
| `r.VolumetricFog 0` | Only the soft fog that catches the light off (`1` = on) |
| `r.RadialBlur.Enable 0` | The game's speed blur off (`1` = on) |
| `r.MotionBlurQuality 0` | Motion blur off (`4` = on) |
| `t.MaxFPS 60` | Limits the frame rate (`0` = no limit) |
| `stat fps`, `stat unit` | Shows the frame rate / frame times. Type it again to hide it. |
| `InputViewer 1` | The key display on (`0` = off) |
| `Pause` | Freezes the game. Type it again to go on. |
| `RestartLevel` | Starts the level again |
| `GhostLoadDevTier Gold` | Loads the level's dev ghost (`Gold`, `Silver` or `Bronze`) |
| `GhostClearReplays` | Takes every ghost out |
| `GhostFakePlayer` | Ghosts look like real players until the level loads again |
| `GhostNameplate 0` | The names over the ghosts off (`1` = on) |
| `VerifyAndHealAudioNow` | Brings missing sound back after a start |
| `OpenRuntimeConsole` | Opens the game's own console window over the top half of the picture. Loading a level closes it. |

- Commands that only print text show nothing when you send them from VCT.
- **`TAS`** marks the session as tools-assisted: your runs then go to the TAS leaderboards only, until you restart the game.
- **`AchClearAll` wipes every Steam achievement and stat you have in VHOLUME.** Leave the `Ach…` commands alone.
- Unreal's cheats (`fly`, `god`, `slomo`…) do nothing in the released game. Use VCT's Free Cam and Speed row instead.
- The engine has thousands of `r.` settings for graphics. If one spoils the picture, restart the game.

## Troubleshooting
- `vct.log` next to vct.dll records what the DLL did (the previous session's log is `vct.prev.log`). Your Windows user name
  and the players in your lobby are left out. The runner names of the replays you load are in it. Settings →
  Log → **Open log folder** opens it (if VCT's folder isn't writable, the DLL writes to `%LOCALAPPDATA%\VCT\`).
  **Open VCT's settings folder** has `VCT.crash.log`, the settings and the autosaves.
- At start, VCT warns if vct.dll is missing (run from inside the zip, or removed by antivirus), from another build, or
  its folder can't be written to.
- **VCT doesn't connect**:
  - "VHOLUME is not running": start the game first, up to its main menu or a level.
  - "Opening the game failed": VHOLUME runs as administrator (or as another user): start VCT the same way.
  - "did not answer": another VCT window is connected, or the game is minimized.
  - "vct.dll is not next to VCT.exe" or "could not load vct.dll": VCT was started from inside the zip, or an antivirus
    removed the file. Allow VCT's folder and unzip it again.
  - "VCT needs an update": a VHOLUME update changed something VCT relies on. VCT leaves the game alone until there is a
    new VCT.
- **Updating VCT**: close VHOLUME and VCT, then unzip the new build over the old one (a running game keeps vct.dll in use, so
  the file can't be replaced). Into another folder works with the game running: VCT swaps the loaded vct.dll for its own.
- **Removing VCT**: delete its folder, `%APPDATA%\VCT` (settings, autosaves) and `%LOCALAPPDATA%\VCT` (your Custom runs,
  downloaded runs). Nothing else was installed.
- The window fits small screens: the top bar gets shorter by itself (in a narrow window **Save as**, **Export** and
  **Plugins** are in its **⋯** menu); drag the bar above the timeline to resize it (double-click: automatic).
- "an old VCT build is loaded": restart VHOLUME once. Newer builds swap in without a restart.
- Online list errors: Steam must be running and signed in for the game. `vct.log` has a `steam:` line for every request.
- `vct_inject.exe --unload` takes VCT out of the running game.
- Render fails: the Render window shows ffmpeg's own message. "NVIDIA … not available": pick a CPU format. "The game
  stopped showing frames": the game window was minimized. The `render:` lines in `vct.log` say what happened.
