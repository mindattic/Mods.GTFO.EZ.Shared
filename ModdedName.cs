namespace MindAttic.GTFO.Shared;

// What players see in the loadout and HUD for a family mod's own item or weapon: its name marked " (!)" so it can't
// be mistaken for a vanilla one (GES-T41). Block names (lookup keys) stay unmarked. Free of game types, so a mod's
// unit tests can link it.
internal static class ModdedName
{
    internal static string Mark(string name) => name + " (!)";
}
