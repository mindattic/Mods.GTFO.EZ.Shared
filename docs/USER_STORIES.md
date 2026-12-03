---
codex: 1
project: Mods.GTFO.EZ.Shared
code: GES
layer: stories
status: living
updated: 2026-10-20
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# Mods.GTFO.EZ.Shared — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| GES-T1 | 2026-10-20 | docs | closed | Start the permanent ticket log in the workflow database | — |
| GES-T2 | 2026-10-20 | docs | closed | Publish GTFO.EZ.Shared docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/GTFO.EZ.Shared/ returns 200. Depends on MAT-T8. | .github/workflows/docs.yml |
| GES-T3 | 2026-10-20 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | e42845204bb3ec7dc8e7c2707b2c6a875c4d99d7 |
| GES-T4 | 2026-10-21 | chore | closed | Add docs | — |
| GES-T5 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| GES-T6 | 2026-10-24 | feature | closed | Insert/Delete toggle announcements always log to the console too, not just as a fallback when the event-log message fails | InfiniteToggles.cs |
| GES-T7 | 2026-10-24 | feature | closed | Swap Insert and Delete: Insert is now infinite health, Delete is now infinite ammo | InfiniteToggles.cs |
| GES-T8 | 2026-10-24 | docs | closed | Put GTFO.EZ.Shared on the GTFO.EZ family's vN versioning scheme, starting at v16: new CHANGELOG.md, README Versioning section | CHANGELOG.md |
| GES-T9 | 2026-10-24 | chore | closed | v17: drop MindAttic.GTFO.CrashTestDummies from SharedOwner.Order (it no longer carries this code); refresh README to reflect the 4-mod family and GTFO.CrashTestDummies/GTFO.SkipDrop joining the vN scheme | SharedOwner.cs |
| GES-T10 | 2026-11-01 | chore | closed | Rename repo to Mods.GTFO.EZ.Shared for mod organization (GitHub + folder + refs) | 0ef398838c13c840ee6fd5127e955b858a607254 |
| GES-T11 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| GES-T12 | 2026-11-06 | fix | closed | Infinite health (Insert) only protects the player who pressed it; it must cover the whole team | 07d78df |
| GES-T13 | 2026-11-06 | fix | closed | Infinite ammo: turning it on should top off all ammo first, and it should also cover throwables (grenades) and tool ammo | 62cb97a |
| GES-T14 | 2026-11-06 | fix | closed | Infinite toggles' team sync: confirm through the host before announcing 'whole team' (warn when the host has no sync / a peer is missing it), no permanent latch-off on one NetworkAPI error, always-on host heartbeat + state on join, per-toggle grace, owner chosen by highest ProtocolVersion not fixed mod order, protocol version in messages | 39b34a4 |
| GES-T15 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| GES-T16 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: open-ended bughunt loop, no concrete defect |
| GES-T17 | 2026-11-26 | fix | closed | InfiniteSync.Pressed marks a client press pending before sending to the host; if the send throws, the press stays pending and a second false 'host doesn't have team sync' message follows | e428452 |
| GES-T18 | 2026-11-27 | feature | closed | The shared source the four mods compile is one pinned, documented version | children done |
| GES-T19 | 2026-11-27 | feature | closed | Every mod pins Shared HEAD and the CHANGELOG and README describe that version | children done |
| GES-T20 | 2026-11-27 | chore | closed | Move external/GTFO.EZ.Shared in Mods.GTFO.EZ, AbsurdWeapons, AbsurdItems and AbsurdMoves from 39b34a4 to Shared HEAD (e428452, GES-T17 fix) and build each with build.ps1, before the v22 family release (G.EZ-T143) | done by G.EZ-T164 f806c99, G.AWPN-T273 53f5e6f, GAI-T64 aec2e98, GAM-T100 135383e |
| GES-T21 | 2026-11-27 | docs | closed | Release the CHANGELOG Unreleased section as 22.0.0 with the family release and confirm docs/overview.md file table and SharedOwner.ProtocolVersion note match the code | 6e4da6c |
| GES-T22 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | 9fe8dfb |
| GES-T23 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| GES-T24 | 2026-11-30 | feature | closed | Built: the source the four GTFO.EZ mods compile in, with the team infinite toggles | built: docs/overview.md; compiled into the four family mods as external/GTFO.EZ.Shared |
| GES-T25 | 2026-11-30 | feature | closed | Built: Insert and Delete sync through the host for the whole team | built: 07d78df, 62cb97a, 39b34a4, e428452 |
| GES-T26 | 2026-11-30 | feature | closed | Built: one copy of the shared code runs however many family mods are installed | built: docs/overview.md; compiled into the four family mods as external/GTFO.EZ.Shared |
| GES-T27 | 2026-11-30 | feature | closed | As a mod author, I want the shared code compiled into each mod from the git submodule, so that there is no extra DLL to install | built: docs/overview.md; compiled into the four family mods as external/GTFO.EZ.Shared |
| GES-T28 | 2026-11-30 | feature | closed | As a mod author, I want the installed mod with the highest SharedOwner.ProtocolVersion to own the shared features, so that two mods never run them twice | built: cf1d02f, 39b34a4 (owner = highest protocol version) |
| GES-T29 | 2026-11-30 | feature | closed | The config and sound plumbing every family mod needs lives here once instead of being copied into each mod | children done |
| GES-T30 | 2026-11-30 | feature | closed | ConfigDefaults.Migrate: a family mod hands its (version, section, key, old default) table and a setting still on its old default moves to the new one once, a player's own value never touched | 2089e3d |
| GES-T31 | 2026-11-30 | feature | closed | HostValues: a family mod's shared numeric and bool settings take the host's values in memory (never saved to its .cfg) and get the player's own back on Clear; the master switch, migration marker and any sections a mod names stay its own | 64297f0 |
| GES-T32 | 2026-11-30 | feature | closed | GameSounds.Play and LoopSoundSet: a family mod plays a Wwise event by name (2D events only for the local player, a failing event warned once) and runs looping sounds that stop shortly after they stop being touched; the mod keeps only a MonoBehaviour that ticks the set | 99740fc |
| GES-T33 | 2026-11-30 | chore | closed | Remove KitLoot.cs from GTFO.EZ.Shared: only AbsurdItems compiles it, so it is that product's code, not family code; after AbsurdItems carries its own copy, and before the pins move to HEAD (debt, build-up comb) | 3f4d61a |
| GES-T34 | 2026-11-30 | feature | closed | Built: the HUD message and network-event plumbing every family mod calls lives here once | bf30b4d, 7cb08ed |
| GES-T35 | 2026-11-30 | feature | closed | As a family mod author, I want one MessageHelper.Show(text, type, seconds) for the warden panel, event log, center line or subtitle, so that every mod tells the local player things the same way and ours never cut the game's own short | bf30b4d, fd164e6, f0a8af5 |
| GES-T36 | 2026-11-30 | feature | closed | As a family mod author, I want RemoteEvents to register GTFO-API network events whose handler can't throw, so that a failing handler never hands our packet to the game's own receive | 7cb08ed |
| GES-T37 | 2026-11-30 | feature | closed | The consumed shared source is one thing: the family plumbing (GES-T29: ConfigDefaults, HostValues, GameSounds) ships inside the pinned, documented HEAD (GES-T19), so a mod that adopts it compiles the exact code the changelog names | run recorded in note; F2.1 GES-T19, F2.2 GES-T29 |
| GES-T38 | 2026-11-30 | feature | closed | The pin and the docs say the same version: once KitLoot has left (GES-T33), every family mod pins that Shared HEAD (GES-T20) and builds, and CHANGELOG 22.0.0 and docs/overview.md's file table (GES-T21) describe exactly the files those mods compile | run recorded in note; parts GES-T33 3f4d61a, GES-T20, GES-T21 6e4da6c |
| GES-T39 | 2026-12-01 | feature | closed | The GTFO.EZ family's grenade blast and four small helpers live once in Shared, so siblings stop carrying drifting copies (pulled forward from AbsurdItems' comb, R35) | children done |
| GES-T40 | 2026-12-01 | feature | closed | Shared holds one grenade blast (area damage and falloff) taken from AbsurdWeapons' copy, including its fix that keeps a blast from reaching through a low ceiling; AbsurdItems and AbsurdWeapons then consume it | 004971c |
| GES-T41 | 2026-12-01 | feature | closed | Shared holds the four helpers the family copies: datablock clone, own-player check, NonNegative, and the ' (!)' name mark | 3010be8 |
| GES-T42 | 2026-12-01 | feature | closed | The blast (GES-T40) and the four helpers (GES-T41) meet when one consumer links all six Shared files with SharedOwner.cs and builds against both in one assembly: no name clash between them or with a mod's own types, and each API is callable as its handoff names it | run recorded in note; parts GES-T40 004971c, GES-T41 3010be8 |
| GES-T43 | 2026-12-01 | chore | closed | The family's SNet player-name lookup lives once in Shared, so EZ and the Absurd mods stop carrying copies (pulled forward, R35) | dc25f9e |
| GES-T44 | 2026-12-01 | feature | open | Config migration, host value swap and game sounds meet in one consumer start (membrane, repair for P2 B3) | — |
| GES-T45 | 2026-12-03 | chore | closed | Commit the regenerated docs/USER_STORIES.md before the workspace reset (MAT-T541) | 71b58cc |
| GES-T46 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| GES-T47 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
