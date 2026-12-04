# Changelog

All notable changes to **Once Human: Event Timer** will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.7.4] - 2026-12-04

### Fixed
- **Event Extra Alert & Boss Countdown Persistence Regression**: Fixed a critical regression in `EventScheduler.ConfigureSchedule` (called during app startup and **Save & Apply**) that cleared `CountdownToBoss` and `EnableExtraAlert` on the active event right before persisting `settings.json`, causing boss portal settings not to save and reverting the HUD countdown back to the base event start.

---

## [1.7.3] - 2026-12-04

### Changed
- **Minimalist Default Overlay Layout**: Out-of-the-box HUD defaults are now tuned for a clean, unobtrusive gaming experience (`CompactMode = true`, `Opacity = 0.6`, `IsClickThrough = true`, `IsLocked = true`, `ShowBorder = false`, `ShowBackground = false`, `ShowProgressRing = false`, `ShowNextEventTime = false`, `ShowMiniControls = false`).
- **Streamlined Alert Defaults**: Disabled intrusive OS toast popups (`ShowToastAlert = false`) and pre-end warnings (`AlertMinutesBeforeEnd = 0`) by default, using `CelestialBell` as the default chime.
- **S5: The Echo Boss-First Default**: Enabled `CountdownToBoss = true` by default on `S5: The Echo` alongside `DurationMinutes = 30`, `ExtraAlertMinutes = 15`, and `BossDurationMinutes = 30`, tracking the Boss Portal opening and full 30-minute boss window directly out of the box.

---

## [1.7.2] - 2026-12-04

### Added
- **Independent Boss Portal Duration (`BossDurationMinutes`)**: Added an optional boss portal duration setting in Event Settings (`Countdown to Boss Portal only`), allowing the boss portal phase to run for its own configured duration (e.g., 30 minutes) independently of the main event duration and safely wrap across hour rollovers.

### Changed
- **S5: The Echo (Patch 3.2.2 Schedule Update)**: Updated the built-in `S5: The Echo` preset, automatic preset migration, and onboarding documentation for Once Human Version 3.2.2 (Dec 2 PT / Dec 3 CN), extending *The Echo War* boss availability window from 15 minutes to **30 minutes** (`XX:30:00`–`XX:00:00`, `DurationMinutes = 45`, `BossDurationMinutes = 30`).

---

## [1.7.1] - 2026-11-20

### Added
- **Anti-Cheat Safe Global Hotkeys (`RegisterHotKey`)**: Default hotkeys for Boss Respawn Timer and Kill Counter are now configured with `Alt+NumPad` combinations (`Alt+NumPad 1` for Boss Timer, `Alt+NumPad +` for Increment, `Alt+NumPad -` for Decrement), ensuring 100% reliable in-game registration without being swallowed by DirectX / DirectInput exclusive mode.
- **Dedicated Persistent Hotkey Host (`HWND_MESSAGE`)**: `Win32HotkeyService` now hosts a dedicated message-only window (`OnceHumanHotkeyHost`) decoupled from the visual overlay, ensuring hotkeys remain responsive even when the overlay is hidden, minimized, or out of focus.
- **Modular Component Website Architecture**: Modular component layout for the official website (`website/src/components/`, `website/src/build.js`) synchronized directly with `docs/` for native zero-configuration GitHub Pages hosting at `https://ohtimer.murr.li/`.

### Fixed
- **In-Game Hotkey Capture Under ACE Anti-Cheat**: Resolved in-game bare key suppression by switching default hotkeys to system modifier combinations (`Alt+NumPad`), eliminating the need for invasive low-level hooks.
- **Zero Process Hooks Policy**: Removed all `WH_KEYBOARD_LL` low-level keyboard hooks, preserving strict anti-cheat compliance ("Zero memory injection, zero process hooks").
- **Screenshot Configuration Pollution**: Sandboxed `--capture-screenshots` execution to isolated temporary directories, preventing screenshot mock data from overwriting user profile settings.

---

## [1.7.0] - 2026-11-20

### Added
- **Smart Farm & Kill Tracker Feature**:
  - Dedicated Kill Counter engine (`IKillCounterTracker`, `KillCounterTracker`, `KillCounterSettings`, `KillCounterSnapshot`) with thread-safe session tracking, all-time totals, run goals, and global hotkeys.
  - Seamless Full HUD & Mini-HUD cards featuring custom neon glow, dynamic percentage badges, mini progress bars, and interactive `[-]` / `[+]` micro-buttons when hovered.
  - Global hotkeys (`Alt+NumPad +` to increment, `Alt+NumPad -` to undo) with interactive hotkey recording in both Kill Counter and Hotkeys tabs.
  - Audio & Celebration feedback: crisp confirmation clicks on count change, triumphant chime on goal completion, and optional HUD flash animation.
  - Chained Boss Timer automation: auto-starts active Boss Respawn Timer upon kill increment for seamless farm loops.
  - Zero-scroll 2-column cyberpunk configuration tab with quick target presets (*Treant*, *Hound*, *Arachsiam*, *Silo*, *Prime War*), goal controls, and native color picker.
  - 100% strict localization parity across English, German, and Russian catalogs.

---

## [1.6.2] - 2026-11-20

### Added
- **Manual Start & Stop Controls**: Added direct `[ ▶ Start Countdown ]` and `[ ⏹ Stop Countdown ]` action buttons in Settings, guaranteed immediate cancellation when disabling the feature, and integrated a `✕` dismiss button in Mini-HUD.

### Changed
- **Logical Tab Order**: Relocated `Boss Timer` tab to immediately follow `Alerts & Audio` (preserving natural grouping since `Alerts & Audio` handles `Events & Presets`).

### Fixed
- **UI Readability & Text Overlap Resolution**: Cleaned text overlap in repeat alert settings across all languages, formatted repeat count and interval into an indented sub-row, and removed redundant `(Default)` tags.
- **Stopping Timer Guarantee**: Disabling `Enable Boss Respawn Timer` now immediately halts any active countdown and dismisses the HUD card.
- **Updated Screenshots**: Updated documentation and README with high-resolution captures of the reordered tabs, dedicated Boss Timer, and Hotkeys settings.

---

## [1.6.1] - 2026-11-20

### Added
- **Dedicated Boss Respawn Timer Feature**: Added on-demand boss respawn timer driven by a global shortcut (default: `Alt+NumPad 1`). Displays remaining respawn countdown, progress bar, and dynamic badges (`[🎯 RESPAWN]`, `[⚠️ APPROACHING]`, `[✨ SPAWNED!]`) across both Full HUD and Mini-HUD.
- **Compact Zero-Scroll 2-Column Layout**: Redesigned the Boss Timer configuration tab into a balanced 2-column grid layout that fits all controls without requiring any vertical scrolling or clipping.
- **Interactive HotkeyBox Recording Control**: Upgraded all system hotkeys (`Toggle Overlay Visibility`, `Toggle Click-Through / Lock`, `Toggle Pause Alerts`, and `Boss Respawn Timer`) to interactive recording boxes with neon cyan glow, click-to-record behavior, Esc cancel, and individual `↺` reset buttons.
- **Configurable Repress Actions & Audio**: Supports configurable behavior when re-pressing the hotkey (`Restart`, `Toggle`, `Stop`), custom boss name, minutes/seconds stepper, quick presets (3m, 5m, 10m, 15m, 20m, 30m), warning chime before spawn, spawn siren, repeat alerts, and native OS palette color picker.
- **Full Localization Parity**: Updated English, German, and Russian catalogs with comprehensive translations for all boss timer and unified hotkey controls.

---

## [1.6.0] - 2026-11-19

### Added
- **Minimalist Dark System Tray Menu**: Complete redesign of the notification area context menu to seamlessly match the Once Human Stardust cyberpunk aesthetic (`#F50B0F17` obsidian background, `#333D4D` border, `#00F0FF` neon cyan hover highlight, `#263142` separator line, and smooth drop shadow).
- **Dedicated Tray Host Window**: Isolated tray notification message host (`OnceHumanTrayHost`) that eliminates activation conflicts with game overlay windows.
- **Low-Level Outside Click Tracking**: Implemented on-demand `WH_MOUSE_LL` hook active only while the tray menu is open, ensuring instant, seamless dismissal on any outside click across multi-monitor setups.
- **Centralized Version Management**: Centralized all project assembly and file versions in root `Directory.Build.props`, with dynamic reflection in Settings About tab and automated packaging.

### Fixed
- **Shell Message Double-Trigger**: Debounced duplicate Windows Shell `WM_RBUTTONUP` and `WM_CONTEXTMENU` messages delivered within 5ms of each other, preventing immediate first-click closure.

## [1.5.9] - 2026-11-19

### Changed
- **Presets Priority Reordering**: Moved `Cargo Scramble (Sproutlet Truck)` to index 0 (top meta priority) and `S5: The Echo` (Dissonant Resonance) to index 1. Moved concluded `Gravity Abyss (Legacy)` to the very end of the presets list and disabled it by default.
- **Automatic Settings Migration for Existing Users**: `EnsureDefaultPresets()` in `UserSettings.Events.cs` now automatically reorders existing preset collections so Sproutlet and S5: The Echo appear at the top, disables legacy Gravity Abyss, moves it to the bottom, and persists the migration to disk via `FileSettingsService`.
- **Dynamic Event Color Matching in HUD**: Replaced hardcoded cyan `#00E5FF` in `OverlayViewModel` waiting states with each event's configured neon accent (`#F59E0B` for Cargo Scramble, `#D946EF` for S5: The Echo, `#10B981` for Drift Greenhouse), eliminating visual tracking confusion.
- **Active Event Title in Compact HUD**: Compact Mini-HUD now displays the active event name directly in the header and on badge hover, making the tracked event immediately clear.

### Added
- **Rich Visual Onboarding Wizard**: Rebuilt the interactive first-run tutorial wizard with a 2-column layout featuring rich visual preview mockups for all 5 core features:
  1. *Frameless HUD Overlay & Controls*: Drag handle, lock toggle, compact mode, and DirectFlip MPO performance badges.
  2. *Multi-Timer & Priority Presets*: Visual preset list with checkboxes, reordering buttons, and top Sproutlet/S5 highlights.
  3. *Season 5: The Echo Boss Portal*: 3-phase timeline (XX:15 start -> XX:30 boss portal siren -> XX:45 end) and countdown-to-boss mode.
  4. *Fast In-Game Map Calibration*: Server sync preview demonstrating natural countdown string parsing (`1h 3m 29s` -> zero-drift compensation).
  5. *Global Hotkeys & System Tray*: In-game hotkey cards (`Ctrl+Alt+S`, `Ctrl+Alt+L`, `Ctrl+Alt+P`) and silent background tray.
- **Topmost & Foreground Reliability for Onboarding**: Ensured `OnboardingWindow` is set to `Topmost="True"`, properly centered, and calls `Activate()` and `Focus()` so it never appears behind Once Human or borderless game windows.
- **Multilingual Localization Parity**: Updated English, German, and Russian catalogs with complete parity across all 5 visual onboarding steps.
- **Unit Test Coverage**: Added `PresetMigrationAndOnboardingTests`, bringing the test suite to 134 passing unit tests.

---

## [1.5.8] - 2026-11-19

### Added
- **Visional Wheel S5 Preset — The Echo (`dissonant-resonance`)**: Added official built-in preset for Season 5 *Visional Wheel: The Echo* (Dissonant Resonance) with a 60-minute cycle, 30-minute duration, electric magenta accent (`#D946EF`), Emergency Siren sound preset, and pre-configured 15-minute mid-event boss portal alert with silenced start alert.
- **Mid-Event Checkpoint Alert (Boss Portal Opening)**: Added `EnableExtraAlert` and `ExtraAlertMinutes` (default 15 minutes) to `EventDefinition`. In `NotificationEvaluator`, when an event reaches the configured elapsed threshold during its active window (such as the 15-minute mark when The Echo War boss dungeon portal opens), a dedicated audio notification and desktop toast ("Boss Portal Open!") fires once per cycle.
- **Per-Event Start Alert Suppression (`AlertOnEventStart`)**: Added per-event toggle allowing players to silence audio/toast notifications on initial event start while keeping mid-event boss alerts active, keeping focus on critical dungeon timers without start chime interruptions.
- **Preset Duplication (`DuplicateEventCommand`)**: Added a dedicated `[ Duplicate ]` button in Settings under the events presets list. Creates an immediate deep clone of the selected event definition with unique ID generation, localized `(Copy)` naming, and automatic selection, making multi-world setup (e.g., World 1–12 calibration) effortless.
- **Full Multilingual Localization Parity**: Extended `EnglishCatalog`, `GermanCatalog`, and `RussianCatalog` with strict key parity for duplicate presets, start alerts, mid-event boss alerts, and portal opening notifications.
- **Unit Test Coverage Expansion**: Added `ExtraAlertAndDuplicateTests` validating mid-event threshold evaluation, start alert suppression, deduplication, and cloning consistency, bringing test pass count to 122 tests.

---

## [1.5.7] - 2026-11-14

### Added
- **Hour-Precision Cycle Start Timing (HH:MM:SS)**: Added `StartHour` property to `EventDefinition` and updated `EventTimeCalculator` to compute `(StartHour * 60) + StartMinute`, clamped to `cycleMinutes - 1`. Replaced the separate minute/second input rows with a unified `[ Cycle Start Time (HH:MM:SS) ]` editor containing `[ Hour ] : [ Min ] : [ Sec ]` textboxes in `SettingsWindow.xaml`. Players can now configure exact multi-hour start times for events with cycles longer than 60 minutes (such as 4-hour Public Crisis events like Drift Greenhouse, Prime War, or world boss resets).
- **Event Reordering & Priority Sorting (Move Up / Down / To Top)**: Added `MoveEventUpCommand`, `MoveEventDownCommand`, and `MoveEventToTopCommand` with reactive `CanMoveSelectedEventUp` and `CanMoveSelectedEventDown` states. Added dedicated reordering buttons (`🔝 To Top`, `▲ Move Up`, `▼ Move Down`) beneath the events presets list in the Settings window. Frequently adjusted or synchronized events can now be prioritized at the top of the list for quick access.
- **Universal Multi-Lingual Game Time Parser (`GameTimeParser`)**: Introduced `GameTimeParser` in `OnceHumanEventTimer.Core.Scheduling` supporting natural in-game countdown strings in English (`2h 29m 4s`, `2 h 54 m 4 s`, `1h 3m 29s`), German (`1 Std 3 Min 29 Sek`, `1 Std. 3 Min. 29 Sek.`, `2 Stunden 15 Minuten`), Russian (`1ч 3м 29с`, `1 ч 3 м 29 с`, `2 часа 15 минут 30 секунд`), standard colon formats (`08:23`, `01:03:29`), and automatic stripping of game prompt prefixes (`Opens at ...`, `Öffnet in ...`, `Откроется через ...`).
- **Unit Test Coverage Expansion**: Added 39 new unit test cases covering multi-lingual parsing, in-game prefix tolerance, `StartHour` serialization, and list reordering, bringing total test suite pass count to 110 tests.

### Fixed
- **German and Multilingual Sync Input Formatting**: Resolved issue where German in-game countdown format (`1 Std 3 Min 29 Sek`) was rejected by the game sync parser, and updated sync UI input labels across all catalogs with localized formatting hints.

---

## [1.5.3] - 2026-11-14

### Added
- **Hybrid Settings Storage (True Portable & AppData Dual Mode)**: Added intelligent storage detection in `FileSettingsService`. If `settings.json` or a `portable` / `portable.txt` marker file is present alongside `OnceHumanEventTimer.exe` (and the directory is writable), the application runs in True Portable mode, saving and loading all settings locally. Otherwise, it gracefully falls back to `%APPDATA%\OnceHumanEventTimer`. When activating portable mode via marker file, existing settings are automatically migrated from AppData without data loss.
- **Settings Storage Inspector**: Added a dedicated "Settings Storage" card in the System tab displaying the active mode (Portable vs. Standard AppData), configuration file path, and a one-click "Open Folder" button.
- **Approaching Event HUD Filter ("Show Only When Upcoming")**: Added a per-event configurable filter option (`ShowOnlyWhenUpcoming`) with custom threshold minutes (`UpcomingThresholdMinutes`). Long-cycle events (e.g. 4-hour loot resets or boss encounters) are hidden from the active HUD overlay during long inactive countdowns, keeping the screen clean and automatically appearing only when approaching the start threshold (e.g. 10 minutes prior) or actively running.
- **Drift Greenhouse [Manual Sync] Preset**: Added built-in preset for the *Isles of Abyss* Public Crisis event «Drifting Greenhouse» (`drift-greenhouse`). Marked as `[Manual Sync]` with detailed descriptions across English, German, and Russian explaining per-world dynamic spawn mechanics (World 1–12) and calibrating via `Sync to Game Time`.
- **Flexible Natural Duration Parser for Game Sync**: Enhanced the `Sync to Game Time` input parser to support natural in-game time formats such as `2h 54m 4s`, `2h 29m`, `15m 30s`, `45s`, as well as standard `mm:ss` and `hh:mm:ss`.

### Fixed
- **Multi-Hour Event Daily Anchor Skew**: Switched scheduler time reference to local wall-clock time (`DateTimeOffset.Now`), preventing 1-hour timezone drift on cycles longer than 60 minutes (120m, 180m, 240m) previously caused by UTC midnight anchoring.

---

## [1.5.2] - 2026-11-14

### Fixed
- **NVIDIA Overlay Global Hotkey Conflict (Error 1409)**: Switched the default Pause/Resume Alerts hotkey from `Ctrl+Alt+M` to `Ctrl+Alt+P`. NVIDIA App / GeForce Experience exclusively captures `Ctrl+Alt+M` system-wide for microphone muting, which prevented Once Human Event Timer from registering the hotkey (Win32 Error 1409: `ERROR_HOTKEY_ALREADY_REGISTERED`). Added automatic fallback to `Ctrl+Alt+P` for existing configurations with `Ctrl+Alt+M` and added fallback logic for `MOD_NOREPEAT` support.
- **WPF ScrollViewer & ListBox Dark Theme Integration**: Added application-wide implicit `ScrollViewer` template and dark `ListBox` ControlTemplate ensuring the sleek dark cyberpunk scrollbar (`Styles/ScrollBars.xaml`) consistently applies across all list boxes, dropdowns, and scrollable panels, eliminating bright default Windows Aero chrome.
- **Event Presets Column Width & Button Spacing**: Expanded presets list column width to 300px to guarantee ample breathing room for button labels across all languages (English, German, Russian).

### Added
- **Mini-HUD Miniature Mute Indicator**: Added a dedicated glowing muted indicator (`🔕`) in both Single-Timer and Multi-Timer Mini-HUD views. Even when Mini-HUD header controls are hidden (`ShowMiniControls: false`), players can immediately see when alerts and notifications are temporarily muted.

---

## [1.5.1] - 2026-11-14

### Performance & Optimizations
- **Hardware DirectFlip & MPO Compatibility (`WS_EX_NOACTIVATE`)**: Added the `WS_EX_NOACTIVATE` Win32 extended window style to the HUD overlay. Informs Windows DWM and GPU drivers that the overlay will never steal input focus, allowing DirectX 11/12 hardware presentation models (Independent Flip / DirectFlip / Multi-Plane Overlays) to stay fully engaged in *Once Human*, preventing in-game frame rate drops, G-Sync/FreeSync stutter, and flip queue interruptions.
- **Zero-CPU Foreground Window Detection in `GameFocusMonitor`**: Eliminated recurring 350ms process inspections (`Process.GetProcessById`). Implemented fast-path foreground window handle caching (`_lastForegroundHwnd`) and lightweight Win32 title matching, reducing background polling CPU usage and garbage collection allocations to virtually 0% during gameplay.

### Added
- **Global Hotkey to Pause/Resume Alerts (`Ctrl+Alt+M`)**: Added configurable hotkey (`TogglePauseAlertsHotkey`), overlay quick button, right-click context menu option, and system tray toggle allowing players to immediately mute or resume audio alerts and desktop notifications on demand without leaving the game.
- **Confirmation Dialogs for Destructive & Reset Actions**: Added modal confirmation prompts to "Delete Event" and "Restore Presets" in the Event Manager to protect against accidental clicks, fully localized in English, German, and Russian.
- **Custom Cyberpunk ScrollBar Styling**: Implemented a sleek dark slate track with neon cyan hover glow (`Styles/ScrollBars.xaml`) replacing standard bright Windows scrollbars across all scrollable panels.
- **Responsive 2-Row Event Manager Button Layout**: Reorganized Event actions (`Add New Event`, `Delete Event`, `Restore Presets`) into a clean 2-row layout, completely eliminating button text truncation across all languages.
- **Overlay Visual Showcase in Documentation**: Updated `README.md` to showcase actual in-game HUD overlay and floating Mini-HUD screenshots.

---

## [1.5.0] - 2026-11-13

### Added
- **Second-Precision Event Scheduling Engine (`StartSecond`)**: Extended `EventDefinition` and `EventTimeCalculator` with sub-minute resolution. Configured `Gravity Abyss` to start at exact in-game server cycle **XX:22:29** with **0s default offset**, providing drift-free zero-calibration countdown accuracy immediately out-of-the-box matching Once Human server ticks.
- **Dedicated System Settings Tab**: Added a clean cyberpunk-styled **System** tab to the Settings window organizing OS-level and application lifecycle preferences.
- **Windows Autostart Integration**: Added user-configurable toggle "Start with Windows" in System settings using `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, allowing the timer to seamlessly launch on computer boot.
- **Auto-Hide Overlay when Game is Out of Focus (Default: ON)**: Added real-time foreground window detection via Win32 `GetForegroundWindow` and process checking. When the player Alt-Tabs away from *Once Human* to a browser or desktop app, the overlay automatically hides itself to keep the screen clear, and instantly reappears when switching back to Once Human.
- **Expanded Once Human Event Presets**: Expanded built-in event templates library to 14 authentic Once Human events (Gravity Abyss, Skyripper Anomaly, Cargo Scramble, Prime War, Public Crisis, Chiron the Centaur, Extraction Workshop Defense, Blackfell Stronghold Loot Run, Lunar Oracle, Lunar Revelry, Aberrant Progeny, Dissonant Resonance, Crate Loot Reset, Custom Wheel Event).
- **Multi-Package Distribution Channel**: Introduced 3 distribution formats for releases:
  1. *Portable (Framework-Dependent)*: Ultra-lightweight (~0.38 MB ZIP) for users with .NET 8 Desktop Runtime.
  2. *Standalone (Self-Contained)*: Plug-and-play (~63 MB ZIP) with bundled runtime, zero dependencies required.
  3. *Full Windows Setup Installer*: Setup wizard (`OnceHumanTimer-v1.5.0-Setup.exe`) with Start Menu & Desktop shortcuts, clean uninstaller in Windows Settings, and multilingual support (EN/DE/RU).
- **Multilingual Support**: Fully localized all new System settings, descriptions, and second-precision inputs across English (`en-US`), German (`de-DE`), and Russian (`ru-RU`).

### Fixed
- **Persistent Red Border on Sound Selection ComboBox**: Fixed WPF data binding validation error where clicking "Save & Apply" caused the sound preset ComboBoxes to turn red. Converted `SoundPresetOption` into an observable model and updated display titles in-place without clearing the item collection, preventing null coercion and type conversion validation faults.
- **GitHub Updater Repository Discovery**: Fixed in-app updater handling when checking for releases on repositories before first release publication, displaying a clear status message instead of throwing an unhandled request error. Differentiated update targets so standalone builds download standalone updates.

---

## [1.4.0] - 2026-11-13

### Added
- **Full-Spectrum Native Color Picker**: Replaced predefined color swatch buttons with a sleek interactive Color Picker button displaying the live color swatch and HEX code. Clicking opens the modal Windows color palette dialog (`ChooseColor`), enabling selection of any color across the entire RGB/HSV color space with persistent custom color slots.
- **Mini-HUD Maximum Minimization**: Added "Show Mini-HUD Header & Controls" appearance option (`ShowMiniControls`). When unchecked, completely collapses the header bar (`MINI HUD` label and control buttons `[🗖] [⚙] [✕]`), yielding an ultra-clean floating widget showing strictly the event status badge and countdown timer.
- **HUD Context Menu & Double-Click Gesture**: Added high-tech dark styled right-click ContextMenu on the HUD overlay (Settings, Toggle Mini/Full HUD, Lock Position, Exit) and double-click to toggle between Mini and Full HUD, ensuring effortless widget control even when header buttons are hidden.
- **Procedural Synthesized Sound Library**: Expanded alert audio options with 7 procedural in-memory sound presets (`Celestial Bell`, `Cosmic Pulse`, `Stardust Ping`, `Quantum Chord`, `Deep Resonance`, `Cyber Warning`, `Emergency Siren`) plus custom WAV file support.
- **Audio Sound Selectors & Instant Preview**: Added dropdown selectors and instant "Preview" test buttons for both default audio alerts and individual event presets.
- **Multilingual Support**: Fully localized new options, presets, and menus across English (`en-US`), German (`de-DE`), and Russian (`ru-RU`).

### Fixed
- **Transparent Dragging Issue**: Resolved bug where unchecking "Show Overlay Background" and "Show Outer Border" caused drag-and-drop to fail. Replaced fully transparent hit-test drop (`Transparent` / alpha=0) with `#01000000` (invisible alpha=1) on container borders, guaranteeing 100% solid hit-testing to the WPF engine while remaining completely invisible to the human eye.
- **Draggable Cursor Feedback**: Added `SizeAll` cursor when overlay is unlocked to provide immediate visual feedback that the widget is draggable.

---

## [1.3.0] - 2026-11-13

### Added
- **Custom Dark Titlebar**: Replaced standard OS title bar on Settings dialog with a sleek dark title bar (`WindowChrome`), matching the Once Human theme with custom minimize, maximize, and close buttons.
- **Dynamic Event Ordering**: Multi-timer list automatically reorders events dynamically so that active events appear first, followed by events closest to starting.
- **Visual Accent Color Picker**: Added neon palette swatch buttons (Cyan, Purple, Amber, Emerald, Rose, Blue, Gold, Coral) with live preview box and custom HEX input in Events & Presets tab.
- **HUD Minimization & Appearance Options**: Added toggles for outer border, background transparency, circular progress ring, and next event footer, enabling ultra-minimal floating badges.
- **Per-Event Custom Audio**: Added custom WAV audio alert assignment for individual events with browse, test, and clear controls.
- **Clickable About Links**: Made author and repository links in About tab clickable to open directly in the default browser.

### Fixed
- **Graceful GitHub Update Handling**: Handled 404 response on empty or newly created GitHub repositories gracefully with informative status message instead of failing with a generic error.

### Changed
- **Simplified User Documentation**: Replaced technical architectural documentation in `README.md` with a clean, user-oriented gamer guide.
- **Repository Hygiene**: Untracked `AGENTS.md` and added to `.gitignore` to prevent committing internal agent files.

---

## [1.2.1] - 2026-11-13

### Fixed
- **Startup Crash Fix (`0xE0434352` / `XamlParseException`)**: Removed direct `Icon` pack references in XAML for frameless `OverlayWindow` and added safe runtime icon loader with fallback in `SettingsWindow` to eliminate single-file publish crash.

### Changed
- **Solution & Namespace Rebranding**: Renamed solution, projects, assemblies, and root namespaces from `StarfallTimer` to `OnceHumanEventTimer`.
- **Primary Executable**: Published binary is now `OnceHumanEventTimer.exe`.
- **Application Storage**: Updated default local state storage directory to `%APPDATA%\OnceHumanEventTimer` with seamless backwards-compatible configuration migration.
- **Repository & Release Integration**: Updated self-updater API and git remote origin to `https://github.com/vtstv/OHTimer.git`.

---

## [1.2.0] - 2026-11-12

### Added
- **Multi-Timer HUD**: Simultaneously monitor multiple active in-game events with stacked cards in Full Mode or clean rows in Compact Mini-HUD mode.
- **Visional Wheel Event Presets**: Added 8 pre-configured event schedules:
  - *Gravity Abyss (Starfall Inversion)*: 60m cycle, XX:22 start, 30m duration, -31s calibrated offset.
  - *Cargo Scramble (Sproutlet Truck)*: 60m cycle, XX:00 start, 20m duration.
  - *Lunar Oracle (Blood Moon)*: 60m cycle, XX:45 start, 15m duration.
  - *Lunar Revelry (Lord of Moonlight)*: 60m cycle, XX:40 start, 20m duration.
  - *Aberrant Progeny (Spore Tide)*: 60m cycle, XX:10 start, 25m duration.
  - *Dissonant Resonance*: 60m cycle, XX:15 start, 30m duration.
  - *Crate Loot Reset (4-Hour)*: 240m cycle, XX:00 start, 5m duration.
  - *Custom Wheel Event*: 60m cycle, XX:00 start, 15m duration.
- **Compact Mini-HUD Mode**: Minimalist floating pill display mode showing only event badges and active countdowns.
- **Seamless GitHub Self-Updater**: Integrated update detection against GitHub Releases API, changelog viewer, download progress tracking, and detached Windows in-place executable replacement with automatic restart.
- **Dark ComboBox Theme**: Custom high-contrast cyberpunk dark ControlTemplate for dropdown selectors.
- **Live Opacity Adjustment**: Overlay transparency changes update immediately in real-time.

### Changed
- Re-calibrated default time offset for *Gravity Abyss* to -31 seconds to achieve zero drift with live Once Human game servers.
- Expanded Settings dialog dimensions to 780x660 for improved usability.
- Streamlined main overlay title bar: Moved version credits to the About tab in Settings.
- Full localization parity for English (`en-US`), German (`de-DE`), and Russian (`ru-RU`).

### Fixed
- System tray icon now reliably extracts and renders the application icon from the embedded PE resource.
- Resolved overlay lock state visual rendering issues.

---

## [1.1.0] - 2026-11-12

### Added
- **Universal Event Scheduling Engine**: Configurable cycle period, start minute, duration, and accent colors.
- **Dynamic Game Time Sync**: One-click sync matching in-game timer readouts to eliminate clock drift.
- **German (`de-DE`) Localization**: Added full German language catalog.
- **Stardust Cosmic Diamond Icon**: Multi-resolution application icon assets.

### Changed
- Refactored UI controls to custom dark Cyberpunk / Stardust theme.
- Removed legacy Chinese (`zh-CN`) translation catalog.

---

## [1.0.0] - 2026-11-11

### Added
- Initial release of Starfall Inversion Timer for Once Human.
- Hourly Gravity Abyss countdown and phase transitions.
- Frameless transparent overlay with click-through and position locking.
- Audio synthesis alerts and Windows toast notifications.
- Win32 tray menu and customizable global hotkeys.

---

*Authored by [Murr](https://github.com/vtstv). Distributed under the MIT License.*
