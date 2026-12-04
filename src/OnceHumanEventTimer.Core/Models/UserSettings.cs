// Copyright (c) Murr (https://github.com/vtstv). All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace OnceHumanEventTimer.Core.Models;

/// <summary>
/// User configuration settings for overlay appearance, timing, and alerts.
/// </summary>
public partial class UserSettings
{
    /// <summary>
    /// X coordinate of the overlay window.
    /// </summary>
    public double OverlayPositionX { get; set; } = 40;

    /// <summary>
    /// Y coordinate of the overlay window.
    /// </summary>
    public double OverlayPositionY { get; set; } = 40;

    /// <summary>
    /// Background opacity of the HUD overlay (0.2 to 1.0).
    /// </summary>
    public double Opacity { get; set; } = 0.6;

    /// <summary>
    /// HUD UI Scale factor (0.7 to 2.0).
    /// </summary>
    public double Scale { get; set; } = 1.0;

    /// <summary>
    /// When true, mouse clicks pass through the overlay to the game underneath.
    /// </summary>
    public bool IsClickThrough { get; set; } = true;

    /// <summary>
    /// When true, the overlay position is locked and cannot be dragged.
    /// </summary>
    public bool IsLocked { get; set; } = true;

    /// <summary>
    /// When true, overlay stays above all other windows.
    /// </summary>
    public bool AlwaysOnTop { get; set; } = true;

    /// <summary>
    /// When true, compact HUD view is rendered (smaller footprint).
    /// </summary>
    public bool CompactMode { get; set; } = true;

    /// <summary>
    /// When true, renders an outer glow/border around the overlay card.
    /// </summary>
    public bool ShowBorder { get; set; } = false;

    /// <summary>
    /// When true, renders the card background brush. When false, the card background is completely transparent.
    /// </summary>
    public bool ShowBackground { get; set; } = false;

    /// <summary>
    /// When true, renders circular progress indicator ring for active/waiting events.
    /// </summary>
    public bool ShowProgressRing { get; set; } = false;

    /// <summary>
    /// When true, displays footer next event time and details.
    /// </summary>
    public bool ShowNextEventTime { get; set; } = false;

    /// <summary>
    /// When true, renders top header bar and quick control buttons on the Mini-HUD. When false, provides ultra-minimalist view.
    /// </summary>
    public bool ShowMiniControls { get; set; } = false;

    /// <summary>
    /// Master volume for sound notifications (0.0 to 1.0).
    /// </summary>
    public double Volume { get; set; } = 0.8;

    /// <summary>
    /// Selected UI language code (e.g., "en-US", "ru-RU", "de-DE").
    /// </summary>
    public string Language { get; set; } = "en-US";

    /// <summary>
    /// The minute past the hour when the legacy/active event starts (default: 22).
    /// </summary>
    public int StartMinute { get; set; } = 22;

    /// <summary>
    /// The second past the start minute when the legacy/active event starts (default: 29).
    /// </summary>
    public int StartSecond { get; set; } = 29;

    /// <summary>
    /// When true, Once Human Event Timer automatically starts with Windows.
    /// </summary>
    public bool StartWithWindows { get; set; } = false;

    /// <summary>
    /// When true, automatically conceals the overlay when Once Human is not the focused foreground window.
    /// </summary>
    public bool AutoHideWhenGameOutOfFocus { get; set; } = true;

    /// <summary>
    /// The duration of the legacy/active event in minutes (default: 30).
    /// </summary>
    public int DurationMinutes { get; set; } = 30;

    /// <summary>
    /// Global time offset in seconds applied across all timers.
    /// </summary>
    public int GlobalTimeOffsetSeconds { get; set; } = 0;

    /// <summary>
    /// Minutes before event start to trigger early notification (default: 2).
    /// </summary>
    public int AlertMinutesBefore { get; set; } = 2;

    /// <summary>
    /// Minutes before event end to trigger warning (default: 0, disabled).
    /// </summary>
    public int AlertMinutesBeforeEnd { get; set; } = 0;

    /// <summary>
    /// Whether sound alerts are played.
    /// </summary>
    public bool PlayAlertSound { get; set; } = true;

    /// <summary>
    /// Whether Windows toast notifications are shown.
    /// </summary>
    public bool ShowToastAlert { get; set; } = false;

    /// <summary>
    /// Play chime sound when event actually starts.
    /// </summary>
    public bool PlayOnEventStart { get; set; } = true;

    /// <summary>
    /// Default procedural sound preset for alerts.
    /// </summary>
    public SoundPreset AlertSoundPreset { get; set; } = SoundPreset.CelestialBell;

    /// <summary>
    /// Optional path to custom sound file (.wav).
    /// </summary>
    public string? CustomSoundPath { get; set; }

    /// <summary>Global hotkey string to toggle overlay visibility.</summary>
    public string ToggleVisibilityHotkey { get; set; } = "Ctrl+Alt+S";

    /// <summary>Global hotkey string to toggle click-through lock.</summary>
    public string ToggleClickThroughHotkey { get; set; } = "Ctrl+Alt+L";

    /// <summary>Global hotkey string to toggle pause/mute for alerts (default: Ctrl+Alt+P).</summary>
    public string TogglePauseAlertsHotkey { get; set; } = "Ctrl+Alt+P";

    private string _toggleSettingsHotkey = "Ctrl+Alt+O";
    /// <summary>Global hotkey string to toggle (open/close) the Settings window (default: Ctrl+Alt+O).</summary>
    public string ToggleSettingsHotkey
    {
        get => string.IsNullOrWhiteSpace(_toggleSettingsHotkey) ? "Ctrl+Alt+O" : _toggleSettingsHotkey;
        set => _toggleSettingsHotkey = string.IsNullOrWhiteSpace(value) ? "Ctrl+Alt+O" : value;
    }

    /// <summary>Whether all audio alerts and toast notifications are temporarily paused/muted.</summary>
    public bool AreAlertsPaused { get; set; } = false;

    /// <summary>Whether the user has completed or dismissed the first-run interactive onboarding wizard.</summary>
    public bool HasCompletedOnboarding { get; set; } = false;

    private BossTimerSettings _bossTimer = new();

    /// <summary>Configuration options for the dedicated Boss Respawn Timer.</summary>
    public BossTimerSettings BossTimer
    {
        get => _bossTimer ??= new();
        set => _bossTimer = value ?? new();
    }
}
