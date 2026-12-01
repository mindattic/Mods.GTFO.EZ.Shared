using Player;

namespace MindAttic.GTFO.Shared;

// The host's bots have a Dam_PlayerDamageLocal too, so its Setup and Update run once per bot as well as for you:
// one Shift+E deployed several bots' tools, and a bot joining mid-level wiped buffs or reset effects. Every hook on
// it checks this first so only your own component counts (GES-T41).
internal static class OwnPlayer
{
    internal static bool IsMine(Dam_PlayerDamageLocal damage)
    {
        var agent = damage.Owner;
        return agent != null && agent.Owner != null && !agent.Owner.IsBot;
    }
}
