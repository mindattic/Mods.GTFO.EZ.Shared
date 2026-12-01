# Code ledger: Mods.GTFO.EZ.Shared

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`powershell -File MindAttic.Agency/shared/buildup/code-ledger.ps1 -Repo Mods.GTFO.EZ.Shared`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 8 of 8 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `ConfigDefaults.cs` | GES-T30 | assigned | read: the changed-defaults migration (S2.2.1) |
| `GameSounds.cs` | GES-T32 | assigned | read: sounds by name and loops (S2.2.3) |
| `HostValues.cs` | GES-T31 | assigned | read: the in-memory host-value swap (S2.2.2) |
| `InfiniteToggles.cs` | GES-T25 | assigned | the team toggles: health, ammo and their host sync (S1.1.1 to S1.1.4), one feature; classes split by concern inside one file because every consumer includes it by name |
| `KitLoot.cs` | GES-T33 | assigned | debt: only AbsurdItems compiles it; it leaves for that repo (GAI-T63) |
| `MessageHelper.cs` | GES-T35 | assigned | one message API for the HUD |
| `RemoteEvents.cs` | GES-T36 | assigned | throw-safe GTFO-API events |
| `SharedOwner.cs` | GES-T28 | assigned | R12: history credited GES-T14 (team sync); the file is the newest-copy-owns election and cross-copy state (S1.2.2) |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `ConfigDefaults.cs` | accounted | GES-T30 | assigned |  |
| `GameSounds.cs` | accounted | GES-T32 | assigned |  |
| `HostValues.cs` | accounted | GES-T31 | assigned |  |
| `InfiniteToggles.cs` | accounted | GES-T25 | assigned |  |
| `KitLoot.cs` | accounted | GES-T33 | assigned |  |
| `MessageHelper.cs` | accounted | GES-T35 | assigned |  |
| `RemoteEvents.cs` | accounted | GES-T36 | assigned |  |
| `SharedOwner.cs` | accounted | GES-T28 | assigned |  |
