---
layer: release
status: living
---
# GTFO.EZ.Shared — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
The shared C# source the four GTFO.EZ mods compile in from a git submodule.

## 2. The milestone: Shared source v22 {#milestone}
- **Milestone:** MS-64, "Mods.GTFO.EZ.Shared source v22"
- **Published means:** not shipped on its own; a finished internal library. It is "published" when GTFO.EZ,
  AbsurdWeapons, AbsurdItems and AbsurdMoves all compile the same Shared commit in their v22 release.
- **The natural stopping point:** today the mods pin 39b34a4 while HEAD is e428452 (the GES-T17 fix). One
  pinned, documented version for v22 is what the mods consume.

## 3. Done when (acceptance checks)
1. exists — CHANGELOG.md has a 22.0.0 section.
2. signoff — all four mods' `external/GTFO.EZ.Shared` pin the same commit at the v22 release and each builds.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | GES-T18 Consumed shared source | One pinned, documented version | GES-T19 Consumers pinned and documented (990): GES-T20, GES-T21 |

G.EZ-T143 (the family release) requires GES-T20. The whole product, built and unbuilt, is in
[`SPEC.md`](SPEC.md); this milestone is its last.

## 5. Out of scope (not before this milestone)
None: this milestone finishes the product. Ideas rejected for good are in `docs/SPEC.md` §2.2 "Never in the
product".

## 6. Current verified state
HEAD e428452: host-confirmed team toggles (39b34a4 GES-T14), team-wide ammo and health (62cb97a, 07d78df).

## 7. Decision record
- 2026-11-27 — charter drafted from README/CHANGELOG/git log/tickets; Legion vote: Approve, plurality quorum
  reached, 9 of 9 voters answered, consensus 1.0, no dissent.
- Triage (G.EZ-T147): 1 open → done 0, duplicate 0, wont-do 1 (GES-T16), kept 0, new tasks 2 (GES-T20, GES-T21).
- 2026-11-30 — MAT-T360 consolidation: 4 open → done 0, superseded 0, wont-do 0, kept 4 (GES-T21 reworded to
  `docs/overview.md`); spec: built 6, active 2, next milestones 0 stories (MS-64 is the finished product).
