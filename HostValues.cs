using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace MindAttic.GTFO.Shared;

// G.EZ-T145: the host's values for a family mod's shared settings (every number and switch outside the sections
// that are each player's own), while you're in someone else's lobby. Every machine runs a mod from its own
// settings, so a team must play one set. While host values are held they replace the matching entries' values in
// memory - never in your .cfg, which is not saved while they do; Clear puts your own values back. A mod keeps a
// public static HostLevelSettings (GTFO.EZ finds it by reflection) that hands its calls to one of these (GES-T31).
internal sealed class HostValues
{
    private readonly Dictionary<ConfigEntryBase, object> _own = new();
    private readonly ConfigFile _config;
    private readonly string _logName;
    private readonly HashSet<string> _ownSections;

    // `ownSections`: sections besides the master switch and the migration marker that stay each player's own
    // (a hotkey section, say).
    internal HostValues(ConfigFile config, string logName, params string[] ownSections)
    {
        _config = config;
        _logName = logName;
        _ownSections = new HashSet<string>(ownSections) { SharedOwner.MasterSection, "Internal" };
    }

    /// <summary>Whether host values are held (in someone else's lobby, after the host sent them).</summary>
    internal bool Active { get; private set; }

    /// <summary>
    /// The host's values, keyed "Section/Key" as in the mod's .cfg (a bool as 1/0). A setting the host didn't send
    /// keeps your own value. Null or empty clears. Returns whether anything changed.
    /// </summary>
    internal bool Set(IDictionary<string, float>? values)
    {
        if (values == null || values.Count == 0) return Clear();
        var applied = Swap(entry => values.TryGetValue($"{entry.Definition.Section}/{entry.Definition.Key}", out var host) ? host : null);
        Active = true;
        SharedOwner.Log.LogInfo($"Level settings: using the host's values for {applied} {_logName} setting(s).");
        return true;
    }

    /// <summary>Back to your own values (left the lobby, or hosting yourself). Returns whether anything changed.</summary>
    internal bool Clear()
    {
        if (!Active) return false;
        Swap(_ => null);
        _own.Clear();
        Active = false;
        SharedOwner.Log.LogInfo($"Level settings: back to your own {_logName} settings.");
        return true;
    }

    // Puts `host(entry)` into each shared numeric or bool entry that has one, and your own value back into the
    // rest. Returns how many entries hold a host value.
    private int Swap(Func<ConfigEntryBase, float?> host)
    {
        var saveOnSet = _config.SaveOnConfigSet;
        _config.SaveOnConfigSet = false;
        var applied = 0;
        try
        {
            foreach (var pair in _config)
            {
                var entry = pair.Value;
                if (_ownSections.Contains(pair.Key.Section)) continue;
                if (!(entry.SettingType == typeof(float) || entry.SettingType == typeof(int) || entry.SettingType == typeof(bool))) continue;
                var wanted = host(entry);
                if (wanted == null || float.IsNaN(wanted.Value))
                {
                    if (_own.Remove(entry, out var own)) entry.BoxedValue = own;
                    continue;
                }
                _own.TryAdd(entry, entry.BoxedValue);
                entry.BoxedValue = entry.SettingType == typeof(bool) ? wanted.Value != 0f
                    : entry.SettingType == typeof(int) ? (object)(int)MathF.Round(wanted.Value)
                    : wanted.Value;
                applied++;
            }
        }
        finally
        {
            _config.SaveOnConfigSet = saveOnSet;
        }
        return applied;
    }
}
