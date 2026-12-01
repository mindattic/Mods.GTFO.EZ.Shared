using System;

namespace MindAttic.GTFO.Shared;

// A blast's damage falloff (GES-T40), free of game and Unity types so a mod's unit tests can link and test it.
internal static class BlastFalloff
{
    /// <summary>
    /// The fraction of a blast's damage at `distance` from its center: 1 out to `inner`, then falling linearly to
    /// `edgeFraction` at `outer` (Halo's grenade falloff). `inner` 0 falls off from the center; `outer` at or below
    /// `inner` (or 0) is full damage everywhere.
    /// </summary>
    internal static float At(float distance, float inner, float outer, float edgeFraction)
    {
        if (distance <= inner || outer <= inner) return 1f;
        var t = Math.Clamp((distance - inner) / (outer - inner), 0f, 1f);
        return 1f + (edgeFraction - 1f) * t;
    }
}
