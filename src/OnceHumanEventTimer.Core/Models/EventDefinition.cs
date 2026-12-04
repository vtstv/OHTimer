// Copyright (c) Murr (https://github.com/vtstv). All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace OnceHumanEventTimer.Core.Models;

/// <summary>
/// Defines a recurring in-game event schedule and display profile.
/// </summary>
public class EventDefinition
{
    /// <summary>
    /// Unique identifier for the event (e.g., "gravity-abyss", "cargo-scramble").
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the event.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Total duration of one recurrence cycle in minutes (default: 60 for hourly events).
    /// </summary>
    public int CycleMinutes { get; set; } = 60;

    /// <summary>
    /// Hour past the cycle anchor when the event begins (0 to (CycleMinutes / 60) - 1).
    /// </summary>
    public int StartHour { get; set; } = 0;

    /// <summary>
    /// Minute past the start hour when the event begins (0 to 59).
    /// </summary>
    public int StartMinute { get; set; } = 22;

    /// <summary>
    /// Second past the start minute when the event begins (0 to 59).
    /// </summary>
    public int StartSecond { get; set; } = 0;

    /// <summary>
    /// Active duration of the event window in minutes.
    /// </summary>
    public int DurationMinutes { get; set; } = 30;

    /// <summary>
    /// Offset in seconds applied to synchronize with game server time drift.
    /// </summary>
    public int TimeOffsetSeconds { get; set; } = 0;

    /// <summary>
    /// Hex color code used for accents and HUD badges (e.g., "#00E5FF", "#A855F7", "#F59E0B").
    /// </summary>
    public string ColorHex { get; set; } = "#00E5FF";

    /// <summary>
    /// Brief description of the event, objectives, and mechanics.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Whether this event is enabled for multi-timer tracking in the overlay.
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Specific sound preset assigned to this event.
    /// </summary>
    public SoundPreset SoundPreset { get; set; } = SoundPreset.CosmicPulse;

    /// <summary>
    /// Optional file path to a custom WAV audio alert specifically for this event.
    /// </summary>
    public string? CustomSoundPath { get; set; }

    /// <summary>
    /// Whether to display this event on the HUD overlay only when it is approaching or active.
    /// Useful for long-cycle events (e.g. 4-hour loot resets or 3-hour bosses) to avoid screen clutter.
    /// </summary>
    public bool ShowOnlyWhenUpcoming { get; set; } = false;

    /// <summary>
    /// Threshold in minutes before event start to display it on the HUD overlay when ShowOnlyWhenUpcoming is enabled.
    /// </summary>
    public int UpcomingThresholdMinutes { get; set; } = 10;

    /// <summary>
    /// Whether to trigger an audio/toast notification when this event becomes active.
    /// </summary>
    public bool AlertOnEventStart { get; set; } = true;

    /// <summary>
    /// Whether an extra alert (e.g. boss portal opening) should trigger during the event window.
    /// </summary>
    public bool EnableExtraAlert { get; set; } = false;

    /// <summary>
    /// The minute offset after event start when the extra alert triggers (default: 15).
    /// </summary>
    public int ExtraAlertMinutes { get; set; } = 15;

    /// <summary>
    /// When true, the HUD overlay timer counts down directly to the boss portal opening (ExtraAlertMinutes)
    /// rather than to the initial event start.
    /// </summary>
    public bool CountdownToBoss { get; set; } = false;

    /// <summary>
    /// Optional duration in minutes for the boss portal window when CountdownToBoss is enabled.
    /// When 0 or less, the boss window closes at the end of the main event duration.
    /// </summary>
    public int BossDurationMinutes { get; set; } = 0;

    /// <summary>
    /// Creates an exact clone of the event definition.
    /// </summary>
    public EventDefinition Clone()
    {
        return new EventDefinition
        {
            Id = Id,
            Name = Name,
            CycleMinutes = CycleMinutes,
            StartHour = StartHour,
            StartMinute = StartMinute,
            StartSecond = StartSecond,
            DurationMinutes = DurationMinutes,
            TimeOffsetSeconds = TimeOffsetSeconds,
            ColorHex = ColorHex,
            Description = Description,
            IsEnabled = IsEnabled,
            SoundPreset = SoundPreset,
            CustomSoundPath = CustomSoundPath,
            ShowOnlyWhenUpcoming = ShowOnlyWhenUpcoming,
            UpcomingThresholdMinutes = UpcomingThresholdMinutes,
            AlertOnEventStart = AlertOnEventStart,
            EnableExtraAlert = EnableExtraAlert,
            ExtraAlertMinutes = ExtraAlertMinutes,
            CountdownToBoss = CountdownToBoss,
            BossDurationMinutes = BossDurationMinutes
        };
    }
}
