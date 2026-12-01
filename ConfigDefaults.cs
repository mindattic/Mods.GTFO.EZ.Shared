using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace MindAttic.GTFO.Shared;

// BepInEx keeps whatever value is already in an existing .cfg, so when a mod changes a default, installs that
// already have the setting never pick up the new one. A mod hands Migrate its table of changed defaults; each
// entry moves a setting still sitting on its old default over to its new one (read off the Bind call itself, so
// the new value lives in one place), once - only for configs that haven't reached that entry's version yet - so
// a value a player set deliberately is never overwritten. Changing a default: the mod adds a line with the next
// version number and the old default. Every family mod's own table, one scheme (GES-T30).
internal static class ConfigDefaults
{
    // Call after every setting is bound. `logName` names the mod in the log.
    internal static void Migrate(
        ConfigFile config, IEnumerable<(int Version, string Section, string Key, object OldDefault)> migrations,
        string logName)
    {
        var version = config.Bind("Internal", "Config Migration Version", 0,
            "Internal bookkeeping - do not edit. Tracks which one-time default migrations have already run.");
        var reached = version.Value;
        var latest = reached;
        foreach (var (target, section, key, oldDefault) in migrations)
        {
            latest = Math.Max(latest, target);
            if (reached >= target) continue;
            var definition = new ConfigDefinition(section, key);
            if (!config.ContainsKey(definition)) continue;
            var entry = config[definition];
            if (!Equals(entry.BoxedValue, oldDefault)) continue;
            entry.BoxedValue = entry.DefaultValue;
            SharedOwner.Log.LogInfo($"{logName} config: [{section}] {key} moved from its old default {oldDefault} to {entry.DefaultValue}.");
        }
        if (latest != reached) version.Value = latest;
    }
}
