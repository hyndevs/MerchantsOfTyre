# Merchants of Tyre — Antigravity Handover Package v2 (Unity 6.6 | PC & Mobile)

## Overview
Complete design, architecture, plugin integration, and phased build plan for **Merchants of Tyre**, a lightweight Crusader Kings II–style real-time-with-pause (RTwP) economic and intrigue strategy game set in **126 BC Ancient Tyre**.

## Approved Tech Stack (Lightweight Mobile + PC)
- **Engine:** Unity 6.6 (Universal 3D / URP) + **UI Toolkit (UXML/USS)**
- **3D/2D Art Pipeline:** Blender 5.3 (stylized 126 BC Tyre peninsula, miniature landmarks, galleys, orthographic icons)
- **Core 4 Plugins Only:**
  1. **Odin Inspector & Serializer** — Editor balance window (`TyreEconomyWindow`) & runtime AI debugger.
  2. **Dialogue System for Unity** — CK2-style branching event pop-ups (37 Secret Contracts & Shophetim decrees) with UI Toolkit integration.
  3. **Flat Kit: Toon Shading & Water** — Stylized Mediterranean water & crisp mobile-friendly landmark shading (skip `Demos` folder).
  4. **Feel** — Event-driven `TyreFeedbackRouter` (coin rolls, crafting chimes, wax-seal thumps, sabotage alerts).
- **Excluded for Mobile Weight:** No BoZo 3D character packs, no Quibli, no Behavior Designer, no A* Pathfinding Pro, no Malbers, no Final IK.

## Package Contents
1. `AGENTS.md` — Drop in your Unity project root so Antigravity enforces Pure C# Sim isolation and mobile-first guardrails automatically.
2. `GDD_MerchantsOfTyre.md` — Complete game design (Trial of the First Year, Endless Sandbox/DLC hooks, RTwP ticks, 3 markets, 7 guilds, 5 named AI rivals, Wasta intrigue).
3. `DATA_SCHEMA.md` — Pure C# data structures, integer Prutah math, Odin editor integration, and versioned JSON save/load contract.
4. `MVP_ROADMAP.md` — 6-phase vertical slice plan (Phases 0–5) with verification gates.
5. `VISUAL_AND_MAP_SPEC.md` — Historically accurate 126 BC Tyre peninsula geography (Alexander's Causeway, Sidon & Melqart ports), Flat Kit water/palette direction, and PC/Mobile UI layout.
6. `data/commodities_seed.json` — All 13 Tier 1 raw materials ported from `Economy.xlsx` into exact integer Prutah values.
7. `git_templates/.gitignore` & `git_templates/.gitattributes` — Ready-to-use Unity + Git LFS config that keeps third-party Asset Store folders out of GitHub LFS to stay within free limits.

## Recommended Phase 0 Kickoff Prompt for Google Antigravity
> "Read `AGENTS.md`, `GDD_MerchantsOfTyre.md`, `DATA_SCHEMA.md`, `MVP_ROADMAP.md`, and `data/commodities_seed.json`. Execute **Phase 0** strictly following `AGENTS.md`: create the `_Project` folder structure and Assembly Definitions (`MerchantsOfTyre.Sim` with `noEngineReferences: true`, `MerchantsOfTyre.Unity`, `MerchantsOfTyre.Editor`, and `MerchantsOfTyre.Tests`). Implement `CurrencyFormatter` (Prutah), `GameClock` (RTwP daily/bi-weekly/monthly/seasonal ticks), and `CommodityDatabase` loading `commodities_seed.json`. Add an Odin `TyreEconomyWindow` in `MerchantsOfTyre.Editor` displaying the 13 commodities in a `[TableList]` with a Save/Reload JSON button. Write and run NUnit EditMode tests verifying currency math, clock rollovers, and JSON loading before building any map or UI."
