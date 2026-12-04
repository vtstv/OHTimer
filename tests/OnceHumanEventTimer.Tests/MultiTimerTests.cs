// Copyright (c) Murr (https://github.com/vtstv). All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using OnceHumanEventTimer.Core.Localization;
using OnceHumanEventTimer.Core.Models;
using OnceHumanEventTimer.Core.Scheduling;
using Xunit;

namespace OnceHumanEventTimer.Tests;

/// <summary>
/// Unit tests for multi-timer concurrent scheduling, Visional Wheel presets, and -31s default drift offset.
/// </summary>
public class MultiTimerTests
{
    private readonly LocalizationService _loc = new();

    [Fact]
    public void S5TheEcho_DefaultSchedule_HasStartMinute15AndZeroOffset()
    {
        var scheduler = new EventScheduler(_loc);

        Assert.Equal("dissonant-resonance", scheduler.ActiveEvent.Id);
        Assert.Equal("S5: The Echo", scheduler.ActiveEvent.Name);
        Assert.Equal(15, scheduler.ActiveEvent.StartMinute);
        Assert.Equal(0, scheduler.ActiveEvent.StartSecond);
        Assert.Equal(0, scheduler.ActiveEvent.TimeOffsetSeconds);
        Assert.Equal(0, scheduler.TimeOffsetSeconds);
        Assert.Equal("#D946EF", scheduler.ActiveEvent.ColorHex);
        Assert.True(scheduler.ActiveEvent.IsEnabled);
    }

    [Fact]
    public void AllVisionalWheelPresets_AreConfiguredProperly()
    {
        var presets = DefaultEventPresets.CreateDefaultEvents();
        Assert.Equal(15, presets.Count);

        var abyss = presets.Single(e => e.Id == "gravity-abyss");
        Assert.Equal("Gravity Abyss (Legacy)", abyss.Name);
        Assert.Equal(60, abyss.CycleMinutes);
        Assert.Equal(22, abyss.StartMinute);
        Assert.Equal(29, abyss.StartSecond);
        Assert.Equal(30, abyss.DurationMinutes);
        Assert.Equal(0, abyss.TimeOffsetSeconds);
        Assert.Equal("#00F0FF", abyss.ColorHex);
        Assert.False(abyss.IsEnabled);

        var skyripper = presets.Single(e => e.Id == "skyripper");
        Assert.Equal("Skyripper Anomaly", skyripper.Name);
        Assert.Equal(60, skyripper.CycleMinutes);
        Assert.Equal(37, skyripper.StartMinute);
        Assert.Equal(29, skyripper.StartSecond);
        Assert.Equal(20, skyripper.DurationMinutes);
        Assert.False(skyripper.IsEnabled);

        var cargo = presets.Single(e => e.Id == "cargo-scramble");
        Assert.Equal("Cargo Scramble (Sproutlet Truck)", cargo.Name);
        Assert.Equal(60, cargo.CycleMinutes);
        Assert.Equal(0, cargo.StartMinute);
        Assert.Equal(20, cargo.DurationMinutes);
        Assert.Equal(0, cargo.TimeOffsetSeconds);
        Assert.Equal("#F59E0B", cargo.ColorHex);
        Assert.False(cargo.IsEnabled);

        var lunarOracle = presets.Single(e => e.Id == "lunar-oracle");
        Assert.Equal("Lunar Oracle (Blood Moon)", lunarOracle.Name);
        Assert.Equal(60, lunarOracle.CycleMinutes);
        Assert.Equal(45, lunarOracle.StartMinute);
        Assert.Equal(15, lunarOracle.DurationMinutes);
        Assert.Equal("#EF4444", lunarOracle.ColorHex);

        var lunarRevelry = presets.Single(e => e.Id == "lunar-revelry");
        Assert.Equal("Lunar Revelry (Lord of Moonlight)", lunarRevelry.Name);
        Assert.Equal(60, lunarRevelry.CycleMinutes);
        Assert.Equal(40, lunarRevelry.StartMinute);
        Assert.Equal(20, lunarRevelry.DurationMinutes);
        Assert.Equal("#A855F7", lunarRevelry.ColorHex);

        var spore = presets.Single(e => e.Id == "aberrant-progeny");
        Assert.Equal("Aberrant Progeny (Spore Tide)", spore.Name);
        Assert.Equal(60, spore.CycleMinutes);
        Assert.Equal(10, spore.StartMinute);
        Assert.Equal(25, spore.DurationMinutes);
        Assert.Equal("#10B981", spore.ColorHex);

        var resonance = presets.Single(e => e.Id == "dissonant-resonance");
        Assert.Equal("S5: The Echo", resonance.Name);
        Assert.Equal(60, resonance.CycleMinutes);
        Assert.Equal(15, resonance.StartMinute);
        Assert.Equal(30, resonance.DurationMinutes);
        Assert.Equal("#D946EF", resonance.ColorHex);
        Assert.True(resonance.IsEnabled);
        Assert.False(resonance.AlertOnEventStart);
        Assert.True(resonance.EnableExtraAlert);
        Assert.Equal(15, resonance.ExtraAlertMinutes);
        Assert.True(resonance.CountdownToBoss);
        Assert.Equal(30, resonance.BossDurationMinutes);

        var crateReset = presets.Single(e => e.Id == "crate-loot-reset");
        Assert.Equal("Crate Loot Reset (4-Hour)", crateReset.Name);
        Assert.Equal(240, crateReset.CycleMinutes);
        Assert.Equal(0, crateReset.StartMinute);
        Assert.Equal(5, crateReset.DurationMinutes);
        Assert.Equal("#3B82F6", crateReset.ColorHex);

        var custom = presets.Single(e => e.Id == "custom-wheel");
        Assert.Equal("Custom Wheel Event", custom.Name);
        Assert.Equal(60, custom.CycleMinutes);
        Assert.Equal(0, custom.StartMinute);
        Assert.Equal(15, custom.DurationMinutes);
        Assert.Equal("#EAB308", custom.ColorHex);
    }

    [Fact]
    public void MultiTimer_ActiveSnapshots_TracksMultipleEnabledEventsConcurrently()
    {
        var scheduler = new EventScheduler(_loc);
        var presets = DefaultEventPresets.CreateDefaultEvents();

        // Disable all by default then enable Gravity Abyss and Cargo Scramble
        foreach (var p in presets) p.IsEnabled = false;
        presets.Single(e => e.Id == "gravity-abyss").IsEnabled = true;
        presets.Single(e => e.Id == "cargo-scramble").IsEnabled = true;

        scheduler.SetTrackedEvents(presets, activeEventId: "gravity-abyss");

        Assert.Equal(2, scheduler.ActiveSnapshots.Count);
        Assert.Contains(scheduler.ActiveSnapshots, s => s.Event?.Id == "gravity-abyss");
        Assert.Contains(scheduler.ActiveSnapshots, s => s.Event?.Id == "cargo-scramble");

        // At 10:05:00 UTC:
        // Cargo Scramble (starts at 10:00, duration 20) -> Active with 15m remaining
        // Gravity Abyss (starts at 10:22, duration 30, offset -31s) -> Inactive
        var testTime = new DateTimeOffset(2026, 11, 12, 10, 5, 0, TimeSpan.Zero);
        var snapshots = scheduler.CalculateActiveSnapshots(testTime);

        Assert.Equal(2, snapshots.Count);
        var cargoSnap = snapshots.Single(s => s.Event?.Id == "cargo-scramble");
        Assert.Equal(EventPhase.Active, cargoSnap.Phase);
        Assert.Equal(TimeSpan.FromMinutes(15), cargoSnap.TimeRemaining);

        var abyssSnap = snapshots.Single(s => s.Event?.Id == "gravity-abyss");
        Assert.Equal(EventPhase.Inactive, abyssSnap.Phase);
    }

    [Fact]
    public void MultiTimer_DisabledEvents_AreExcludedFromActiveSnapshots()
    {
        var scheduler = new EventScheduler(_loc);
        var presets = DefaultEventPresets.CreateDefaultEvents();

        foreach (var p in presets) p.IsEnabled = false;
        presets.Single(e => e.Id == "lunar-oracle").IsEnabled = true; // only Lunar Oracle enabled

        scheduler.SetTrackedEvents(presets);

        Assert.Single(scheduler.ActiveSnapshots);
        Assert.Equal("lunar-oracle", scheduler.ActiveSnapshots[0].Event?.Id);
    }

    [Fact]
    public void MultiTimer_NotificationEvaluator_FiresAlertsForMultipleEventsIndependently()
    {
        var evaluator = new NotificationEvaluator(_loc);

        var ev1 = new EventDefinition { Id = "ev1", Name = "Event One", StartMinute = 22, DurationMinutes = 30 };
        var ev2 = new EventDefinition { Id = "ev2", Name = "Event Two", StartMinute = 45, DurationMinutes = 15 };

        var snap1 = EventTimeCalculator.CalculateSnapshot(
            new DateTimeOffset(2026, 11, 12, 10, 20, 30, TimeSpan.Zero), ev1); // Starting soon
        var snap2 = EventTimeCalculator.CalculateSnapshot(
            new DateTimeOffset(2026, 11, 12, 10, 20, 30, TimeSpan.Zero), ev2); // Inactive

        var alert1 = evaluator.Evaluate(snap1);
        var alert2 = evaluator.Evaluate(snap2);

        Assert.NotNull(alert1);
        Assert.Null(alert2);
        Assert.Contains("Event One", alert1.Title);
        Assert.Equal(EventPhase.StartingSoon, alert1.Phase);

        // Subsequent evaluation of same cycle does not produce duplicate
        var duplicate = evaluator.Evaluate(snap1);
        Assert.Null(duplicate);
    }

    [Fact]
    public void MultiTimer_SortingOrder_PrioritizesActiveAndClosestToStart()
    {
        var ev1 = new EventDefinition { Id = "ev1", Name = "Event Far Away", StartMinute = 50, DurationMinutes = 10, TimeOffsetSeconds = 0 };
        var ev2 = new EventDefinition { Id = "ev2", Name = "Event Starting Soon", StartMinute = 25, DurationMinutes = 15, TimeOffsetSeconds = 0 };
        var ev3 = new EventDefinition { Id = "ev3", Name = "Event Currently Active", StartMinute = 10, DurationMinutes = 30, TimeOffsetSeconds = 0 };

        var testTime = new DateTimeOffset(2026, 11, 13, 10, 20, 0, TimeSpan.Zero);
        // At 10:20:00:
        // ev3 (10:10 -> 10:40) is ACTIVE (20m remaining)
        // ev2 (10:25) is INACTIVE/STARTING SOON (5m until start)
        // ev1 (10:50) is INACTIVE (30m until start)

        var snap1 = EventTimeCalculator.CalculateSnapshot(testTime, ev1);
        var snap2 = EventTimeCalculator.CalculateSnapshot(testTime, ev2);
        var snap3 = EventTimeCalculator.CalculateSnapshot(testTime, ev3);

        var list = new List<EventSnapshot> { snap1, snap2, snap3 };
        var sorted = list.OrderBy(s => s.IsActive ? 0 : 1).ThenBy(s => s.TimeRemaining).ToList();

        Assert.Equal("ev3", sorted[0].Event?.Id); // Active event first
        Assert.Equal("ev2", sorted[1].Event?.Id); // Starts in 5m
        Assert.Equal("ev1", sorted[2].Event?.Id); // Starts in 30m
    }

    [Fact]
    public void EventDefinition_Clone_CopiesCustomSoundPath()
    {
        var ev = new EventDefinition
        {
            Id = "test-ev",
            Name = "Sound Test Event",
            CustomSoundPath = @"C:\Sounds\alert.wav",
            ColorHex = "#A855F7"
        };

        var clone = ev.Clone();
        Assert.Equal(@"C:\Sounds\alert.wav", clone.CustomSoundPath);
        Assert.Equal("#A855F7", clone.ColorHex);
        Assert.Equal("Sound Test Event", clone.Name);
    }

    [Fact]
    public void UserSettings_DefaultAppearanceOptions_AreMinimalist()
    {
        var settings = new UserSettings();
        Assert.True(settings.CompactMode);
        Assert.Equal(0.6, settings.Opacity);
        Assert.True(settings.IsClickThrough);
        Assert.True(settings.IsLocked);
        Assert.False(settings.ShowBorder);
        Assert.False(settings.ShowBackground);
        Assert.False(settings.ShowProgressRing);
        Assert.False(settings.ShowNextEventTime);
        Assert.False(settings.ShowMiniControls);
    }
}
