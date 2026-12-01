# Code ledger: Mods.GTFO.EZ.Shared

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger Mods.GTFO.EZ.Shared`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 9 of 9 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `Blast.cs` | GES-T40 | assigned | the family's one grenade blast: damage with falloff, locks, bang and effect (S1.4.1) |
| `BlastFalloff.cs` | GES-T40 | assigned | the blast's falloff, game-free so tests link it (S1.4.1) |
| `ConfigDefaults.cs` | GES-T30 | assigned | read: the changed-defaults migration (S2.2.1) |
| `GameSounds.cs` | GES-T32 | assigned | read: sounds by name and loops (S2.2.3) |
| `HostValues.cs` | GES-T31 | assigned | read: the in-memory host-value swap (S2.2.2) |
| `InfiniteToggles.cs` | GES-T25 | assigned | the team toggles: health, ammo and their host sync (S1.1.1 to S1.1.4), one feature; classes split by concern inside one file because every consumer includes it by name |
| `MessageHelper.cs` | GES-T35 | assigned | one message API for the HUD |
| `RemoteEvents.cs` | GES-T36 | assigned | throw-safe GTFO-API events |
| `SharedOwner.cs` | GES-T28 | assigned | R12: history credited GES-T14 (team sync); the file is the newest-copy-owns election and cross-copy state (S1.2.2) |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `Blast.cs` | accounted | GES-T40 | assigned |  |
| `BlastFalloff.cs` | accounted | GES-T40 | assigned |  |
| `ConfigDefaults.cs` | accounted | GES-T30 | assigned |  |
| `GameSounds.cs` | accounted | GES-T32 | assigned |  |
| `HostValues.cs` | accounted | GES-T31 | assigned |  |
| `InfiniteToggles.cs` | accounted | GES-T25 | assigned |  |
| `MessageHelper.cs` | accounted | GES-T35 | assigned |  |
| `RemoteEvents.cs` | accounted | GES-T36 | assigned |  |
| `SharedOwner.cs` | accounted | GES-T28 | assigned |  |
