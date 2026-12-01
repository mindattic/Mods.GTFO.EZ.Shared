using System;
using System.Collections.Generic;
using UnityEngine;

namespace MindAttic.GTFO.Shared;

// The game's own Wwise events, played by name, for every family mod (GES-T32). A mod's sound settings are config
// entries holding an event's name, so they can be re-picked without a rebuild; empty plays nothing.
internal static class GameSounds
{
    private static readonly HashSet<string> Failed = new();

    // `local`: whether the event's source is the local player (a "2D" event only plays for them).
    // `logName` names the mod in the one warning a failing event gets.
    internal static void Play(string eventName, Vector3 position, string logName, bool local = true)
    {
        if (string.IsNullOrWhiteSpace(eventName)) return;
        if (!local && eventName.IndexOf("2D", StringComparison.OrdinalIgnoreCase) >= 0) return;
        try
        {
            CellSound.Post(eventName.Trim(), position);
        }
        catch (Exception e)
        {
            if (Failed.Add(eventName)) SharedOwner.Log.LogWarning($"{logName} couldn't play sound '{eventName}': {e.Message}");
        }
    }
}

// Looping sounds that run while something keeps "touching" them and stop a moment after the touches stop. One per
// key, each on its own sound player so it can be moved and stopped. Not a MonoBehaviour: Il2Cpp type injection is
// by full name, and every family mod compiles its own copy of this code, so each mod keeps a small MonoBehaviour of
// its own that calls Tick every frame (GES-T32).
internal sealed class LoopSoundSet
{
    private const float StopAfter = 0.25f;

    private sealed class Loop
    {
        public CellSoundPlayer Player = null!;
        public string StopEvent = "";
        public Vector3 Position;
        public float LastTouch;
    }

    private readonly Dictionary<string, Loop> _loops = new();
    private readonly HashSet<string> _failed = new();
    private readonly string _logName;

    internal LoopSoundSet(string logName) => _logName = logName;

    internal void Touch(string key, string startEvent, string stopEvent, Vector3 position)
    {
        if (string.IsNullOrWhiteSpace(startEvent) || _failed.Contains(startEvent)) return;
        CellSoundPlayer? created = null;
        try
        {
            if (!_loops.TryGetValue(key, out var loop))
            {
                created = new CellSoundPlayer(position);
                loop = new Loop { Player = created, StopEvent = stopEvent };
                loop.Player.Post(startEvent.Trim(), position);
                _loops[key] = loop;
            }
            else
            {
                loop.Player.UpdatePosition(position);
            }
            loop.Position = position;
            loop.LastTouch = Time.time;
        }
        catch (Exception e)
        {
            // Touched every frame: a sound that can't play is given up on, not retried (and leaked) each frame.
            if (_failed.Add(startEvent)) SharedOwner.Log.LogWarning($"{_logName} couldn't run loop sound '{startEvent}': {e.Message}");
            // An existing loop that failed to update is dropped too: stop it, or it plays on forever.
            if (created == null && _loops.Remove(key, out var orphan))
            {
                try { orphan.Player.Stop(); orphan.Player.Recycle(); } catch { }
            }
            else _loops.Remove(key);
            try { created?.Recycle(); } catch { }
        }
    }

    // Call every frame: stops the loops nothing touched for a moment.
    internal void Tick()
    {
        if (_loops.Count == 0) return;
        List<string>? stale = null;
        foreach (var (key, loop) in _loops)
            if (Time.time - loop.LastTouch > StopAfter) (stale ??= new List<string>()).Add(key);
        if (stale == null) return;
        foreach (var key in stale)
        {
            var loop = _loops[key];
            _loops.Remove(key);
            try
            {
                if (!string.IsNullOrWhiteSpace(loop.StopEvent)) loop.Player.Post(loop.StopEvent.Trim(), loop.Position);
                else loop.Player.Stop();
                loop.Player.Recycle();
            }
            catch (Exception e)
            {
                SharedOwner.Log.LogWarning($"{_logName} couldn't stop a loop sound: {e.Message}");
            }
        }
    }
}
