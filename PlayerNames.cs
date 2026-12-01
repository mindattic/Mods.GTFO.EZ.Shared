using System;
using SNetwork;

namespace MindAttic.GTFO.Shared;

// A player's nickname for a message, from an SNet player or their lookup, or the caller's own word for "someone"
// when there isn't one (GES-T43). The family wrote this lookup in every mod: InfiniteToggles' own, GTFO.EZ three times,
// AbsurdWeapons, AbsurdItems and AbsurdMoves. Every copy read the same: SNet.TryGetPlayer, a blank (whitespace-only)
// nickname counts as none, and anything throwing just gives the fallback, since it is only a label. Only the fallback
// word differed ("a player", "A teammate", "Someone"...), so each caller still passes its own. A lookup of 0 is
// "nobody" in the family's messages (AbsurdMoves' copy checked it first), so it gives the fallback without asking SNet.
internal static class PlayerNames
{
    internal static string Of(SNet_Player? player, string fallback)
    {
        try
        {
            return player != null && !string.IsNullOrWhiteSpace(player.NickName) ? player.NickName : fallback;
        }
        catch (Exception)
        {
            return fallback;
        }
    }

    internal static string Of(ulong lookup, string fallback)
    {
        try
        {
            return lookup != 0 && SNet.TryGetPlayer(lookup, out var player) ? Of(player, fallback) : fallback;
        }
        catch (Exception)
        {
            return fallback;
        }
    }
}
