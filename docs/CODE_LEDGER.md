# Code ledger: Mods.GTFO.EZ.Shared

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger Mods.GTFO.EZ.Shared`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 13 of 13 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `Blast.cs` | GES-T40 | assigned | the family's one grenade blast: damage with falloff, locks, bang and effect (S1.4.1) |
| `BlastFalloff.cs` | GES-T40 | assigned | the blast's falloff, game-free so tests link it (S1.4.1) |
| `ConfigDefaults.cs` | GES-T30 | assigned | read: the changed-defaults migration (S2.2.1) |
| `DataBlockCopy.cs` | GES-T41 | assigned | datablock and data-object copies (S1.4.2) |
| `GameSounds.cs` | GES-T32 | assigned | read: sounds by name and loops (S2.2.3) |
| `HostValues.cs` | GES-T31 | assigned | read: the in-memory host-value swap (S2.2.2) |
| `InfiniteToggles.cs` | GES-T25 | assigned | the team toggles: health, ammo and their host sync (S1.1.1 to S1.1.4), one feature; classes split by concern inside one file because every consumer includes it by name |
| `MessageHelper.cs` | GES-T35 | assigned | one message API for the HUD |
| `ModdedName.cs` | GES-T41 | assigned | the " (!)" name mark, game-free (S1.4.2) |
| `NonNegative.cs` | GES-T41 | assigned | the 0-or-more float setting range (S1.4.2) |
| `OwnPlayer.cs` | GES-T41 | assigned | own player, not a host bot (S1.4.2) |
| `RemoteEvents.cs` | GES-T36 | assigned | throw-safe GTFO-API events |
| `SharedOwner.cs` | GES-T28 | assigned | R12: history credited GES-T14 (team sync); the file is the newest-copy-owns election and cross-copy state (S1.2.2) |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `Blast.cs` | accounted | GES-T40 | assigned |  |
| `BlastFalloff.cs` | accounted | GES-T40 | assigned |  |
| `ConfigDefaults.cs` | accounted | GES-T30 | assigned |  |
| `DataBlockCopy.cs` | accounted | GES-T41 | assigned |  |
| `GameSounds.cs` | accounted | GES-T32 | assigned |  |
| `HostValues.cs` | accounted | GES-T31 | assigned |  |
| `InfiniteToggles.cs` | accounted | GES-T25 | assigned |  |
| `MessageHelper.cs` | accounted | GES-T35 | assigned |  |
| `ModdedName.cs` | accounted | GES-T41 | assigned |  |
| `NonNegative.cs` | accounted | GES-T41 | assigned |  |
| `OwnPlayer.cs` | accounted | GES-T41 | assigned |  |
| `RemoteEvents.cs` | accounted | GES-T36 | assigned |  |
| `SharedOwner.cs` | accounted | GES-T28 | assigned |  |
