// Copyright (c) Murr (https://github.com/vtstv). All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Text.Json;
using OnceHumanEventTimer.Core.Localization;
using OnceHumanEventTimer.Core.Models;
using OnceHumanEventTimer.Core.Utils;
using Xunit;

namespace OnceHumanEventTimer.Tests;

public class SettingsAndPresetsTests
{
    private readonly LocalizationService _loc = new();

    [Fact]
    public void UserSettings_DefaultValues_AreCorrect()
    {
        var settings = new UserSettings();

        Assert.False(settings.ShowMiniControls);
        Assert.True(settings.CompactMode);
        Assert.Equal(SoundPreset.CelestialBell, settings.AlertSoundPreset);
        Assert.False(settings.ShowBorder);
        Assert.False(settings.ShowBackground);
        Assert.False(settings.ShowToastAlert);
        Assert.Equal(0, settings.AlertMinutesBeforeEnd);
        Assert.True(settings.IsLocked);
        Assert.True(settings.IsClickThrough);
        Assert.Equal(0.6, settings.Opacity);
    }

    [Fact]
    public void EventDefinition_Clone_CopiesSoundPresetCorrectly()
    {
        var original = new EventDefinition
        {
            Id = "test-event",
            Name = "Test Event",
            CycleMinutes = 45,
            StartMinute = 10,
            DurationMinutes = 15,
            TimeOffsetSeconds = 12,
            ColorHex = "#A855F7",
            IsEnabled = true,
            SoundPreset = SoundPreset.EmergencySiren,
            CustomSoundPath = "C:\\test.wav"
        };

        var clone = original.Clone();

        Assert.Equal(original.Id, clone.Id);
        Assert.Equal(original.Name, clone.Name);
        Assert.Equal(original.CycleMinutes, clone.CycleMinutes);
        Assert.Equal(original.StartMinute, clone.StartMinute);
        Assert.Equal(original.DurationMinutes, clone.DurationMinutes);
        Assert.Equal(original.TimeOffsetSeconds, clone.TimeOffsetSeconds);
        Assert.Equal(original.ColorHex, clone.ColorHex);
        Assert.Equal(original.IsEnabled, clone.IsEnabled);
        Assert.Equal(SoundPreset.EmergencySiren, clone.SoundPreset);
        Assert.Equal("C:\\test.wav", clone.CustomSoundPath);
    }

    [Fact]
    public void DefaultEvents_HaveConfiguredSoundPresets()
    {
        var events = DefaultEventPresets.CreateDefaultEvents();

        Assert.NotEmpty(events);
        Assert.Equal(15, events.Count);

        var greenhouse = events.FirstOrDefault(e => e.Id == "drift-greenhouse");
        Assert.NotNull(greenhouse);
        Assert.Equal("Drift Greenhouse [Manual Sync]", greenhouse.Name);
        Assert.Equal(240, greenhouse.CycleMinutes);
        Assert.Equal(4, greenhouse.StartMinute);
        Assert.Equal(4, greenhouse.StartSecond);
        Assert.Equal(30, greenhouse.DurationMinutes);
        Assert.False(greenhouse.IsEnabled);
        Assert.True(greenhouse.ShowOnlyWhenUpcoming);
        Assert.Equal(10, greenhouse.UpcomingThresholdMinutes);
        Assert.Equal("#10B981", greenhouse.ColorHex);

        var gravityAbyss = events.FirstOrDefault(e => e.Id == "gravity-abyss");
        Assert.NotNull(gravityAbyss);
        Assert.Equal("Gravity Abyss (Legacy)", gravityAbyss.Name);
        Assert.Equal(SoundPreset.CelestialBell, gravityAbyss.SoundPreset);

        var skyripper = events.FirstOrDefault(e => e.Id == "skyripper");
        Assert.NotNull(skyripper);
        Assert.Equal("Skyripper Anomaly", skyripper.Name);
        Assert.Equal(SoundPreset.EmergencySiren, skyripper.SoundPreset);

        var primeWar = events.FirstOrDefault(e => e.Id == "prime-war");
        Assert.NotNull(primeWar);
        Assert.Equal("Manibus (Prime War)", primeWar.Name);
        Assert.Equal(SoundPreset.DeepResonance, primeWar.SoundPreset);

        var cargoScramble = events.FirstOrDefault(e => e.Id == "cargo-scramble");
        Assert.NotNull(cargoScramble);
        Assert.Equal(SoundPreset.CyberWarning, cargoScramble.SoundPreset);

        var lunarOracle = events.FirstOrDefault(e => e.Id == "lunar-oracle");
        Assert.NotNull(lunarOracle);
        Assert.Equal(SoundPreset.EmergencySiren, lunarOracle.SoundPreset);

        foreach (var ev in events)
        {
            Assert.True(Enum.IsDefined(typeof(SoundPreset), ev.SoundPreset));
        }
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ru-RU")]
    public void SoundPresets_AreTranslatedAcrossAllLanguages(string langCode)
    {
        _loc.SetLanguage(langCode);

        foreach (SoundPreset preset in Enum.GetValues<SoundPreset>())
        {
            string key = $"SoundPreset_{preset}";
            string translated = _loc.GetString(key);

            Assert.False(string.IsNullOrWhiteSpace(translated), $"Missing translation for {key} in {langCode}");
            Assert.DoesNotContain("[", translated);
        }
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ru-RU")]
    public void NewKeys_AreTranslatedAcrossAllLanguages(string langCode)
    {
        _loc.SetLanguage(langCode);

        string[] keys =
        [
            "Settings_ShowMiniControls",
            "Settings_DefaultSound",
            "Settings_PreviewSound",
            "HUD_ToggleMini"
        ];

        foreach (var key in keys)
        {
            string translated = _loc.GetString(key);
            Assert.False(string.IsNullOrWhiteSpace(translated), $"Missing translation for {key} in {langCode}");
            Assert.DoesNotContain("[", translated);
        }
    }

    [Theory]
    [InlineData("#00F0FF", "#00F0FF")]
    [InlineData("00f0ff", "#00F0FF")]
    [InlineData("#FFF", "#FFFFFF")]
    [InlineData("#FF00F0FF", "#00F0FF")]
    [InlineData("", "#00F0FF")]
    [InlineData("invalid", "#00F0FF")]
    public void ColorUtility_NormalizeHex_HandlesVariousFormats(string input, string expected)
    {
        string actual = ColorUtility.NormalizeHex(input);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ColorUtility_TryParseRgb_ParsesComponentsCorrectly()
    {
        bool success = ColorUtility.TryParseRgb("#37FBEC", out byte r, out byte g, out byte b);
        Assert.True(success);
        Assert.Equal(0x37, r);
        Assert.Equal(0xFB, g);
        Assert.Equal(0xEC, b);

        string hex = ColorUtility.ToHex(r, g, b);
        Assert.Equal("#37FBEC", hex);
    }

    [Fact]
    public void UserSettings_JsonSerialization_PreservesAllNewProperties()
    {
        var settings = new UserSettings
        {
            ShowMiniControls = false,
            AlertSoundPreset = SoundPreset.EmergencySiren,
            CompactMode = true,
            ShowBackground = false,
            ShowBorder = false
        };

        string json = JsonSerializer.Serialize(settings);
        var deserialized = JsonSerializer.Deserialize<UserSettings>(json);

        Assert.NotNull(deserialized);
        Assert.False(deserialized.ShowMiniControls);
        Assert.Equal(SoundPreset.EmergencySiren, deserialized.AlertSoundPreset);
        Assert.True(deserialized.CompactMode);
        Assert.False(deserialized.ShowBackground);
        Assert.False(deserialized.ShowBorder);
    }

    [Fact]
    public void EventDefinition_StartHour_ClonesAndSerializesProperly()
    {
        var ev = new EventDefinition
        {
            Id = "four-hour-boss",
            Name = "Four Hour Boss",
            CycleMinutes = 240,
            StartHour = 1,
            StartMinute = 3,
            StartSecond = 29,
            DurationMinutes = 30
        };

        var clone = ev.Clone();
        Assert.Equal(1, clone.StartHour);
        Assert.Equal(3, clone.StartMinute);
        Assert.Equal(29, clone.StartSecond);

        string json = JsonSerializer.Serialize(ev);
        var deserialized = JsonSerializer.Deserialize<EventDefinition>(json);
        Assert.NotNull(deserialized);
        Assert.Equal(1, deserialized.StartHour);
        Assert.Equal(3, deserialized.StartMinute);
        Assert.Equal(29, deserialized.StartSecond);
    }

    [Fact]
    public void EventList_Reorder_MovesItemsCorrectly()
    {
        var list = new System.Collections.ObjectModel.ObservableCollection<string> { "First", "Second", "Third" };

        // Move "Third" to top
        list.Move(2, 0);
        Assert.Equal(new[] { "Third", "First", "Second" }, list);

        // Move "First" down
        list.Move(1, 2);
        Assert.Equal(new[] { "Third", "Second", "First" }, list);
    }
}
