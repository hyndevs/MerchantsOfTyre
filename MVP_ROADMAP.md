# MVP Roadmap v2 — Antigravity Build Plan (Unity 6.6 | PC & Mobile)

Follow phases sequentially. Do not advance until the verification checklist passes.

---

## Phase 0: Scaffold, Pure C# Sim Core & Odin Balance Window
- Create Assembly Definitions:
  - `MerchantsOfTyre.Sim.asmdef` (`noEngineReferences: true`)
  - `MerchantsOfTyre.Unity.asmdef` (references `Sim`, Dialogue System, Feel)
  - `MerchantsOfTyre.Editor.asmdef` (Editor-only; references `Sim`, Odin Inspector)
  - `MerchantsOfTyre.Tests.asmdef` (EditMode NUnit)
- Implement `CurrencyFormatter` (Prutah), `GameClock` (Pause / 1x / 2x / 3x / 5x), and JSON `CommodityDatabase` loading `data/commodities_seed.json`.
- Build Odin `TyreEconomyWindow` (`OdinMenuEditorWindow`) with `[TableList]` for the 13 commodities and Reload/Save JSON buttons.
- **Verify:** NUnit EditMode tests pass for `24P`, day/month/season ticks, and JSON loading. `Sim` assembly compiles with zero Unity references.

## Phase 1: 126 BC Map of Tyre, Flat Kit Water, Agents & Feel Router
- Set up the 126 BC Tyre peninsula scene with **Flat Kit Water** (ensure URP Opaque & Depth Textures are enabled) and pan/zoom camera (mouse + mobile touch/pinch).
- Place ~15 clickable district pins matching `VISUAL_AND_MAP_SPEC.md` (Temple, Sidon Port, Melqart Port, Market, Land Bridge, 7 Guilds, Taverns, Estates).
- Implement pure-C# Dijkstra routing + `AgentController` (1–3 day travel, automatic `1P` Temple/Port toll).
- Wire `TyreFeedbackRouter` (Feel `MMF_Player` hooks) to `OnAgentDispatched` and `OnDayAdvanced`.
- **Verify:** Player starts at Temple (`24P`), dispatches to Sidon Port, arrives on schedule, pays `1P` toll, and triggers Feel pin feedback.

## Phase 2: 3 Regional Markets & UI Toolkit Drawer
- Implement `MarketSimulator` (stock + Market Index `-1` to `+3` for Inner City, North Port, South Port) with bi-weekly drift and seasonal modifiers.
- Build responsive **UI Toolkit (UXML/USS)** Market Drawer (docked side panel on PC, bottom sheet on Mobile, min `48dp` touch targets).
- Wire `OnTradeExecuted` to Feel coin-roll feedback.
- **Verify:** Buy Iron at Sidon Port during `M-1`, fast-forward at `5x` until market shifts, sell at profit, confirm treasury and net worth update.

## Phase 3: 7 Guilds, Crafting Queue & Guild Ledger
- Seed 21 Tier 2 recipes (3 per guild) into `data/recipes_seed.json`, viewable in Odin `TyreEconomyWindow` (later expand to all ~140).
- Implement Guild Relationship Meters (`0–100`) and crafting fee tiers.
- Build **Guild Ledger** (UI Toolkit) auto-displaying Material Cost + Guild Fee vs. Projected Sell Price (Primary/Secondary Buyer) + Completion Day (with Day 365 Trial Cutoff warning).
- **Verify:** Submit 30-day Copper Jewellery job, verify material/Prutah deduction, progress ring on map pin, Feel completion chime, and sale at Market Place.

## Phase 4: 5 AI Rivals, Dialogue System Secret Contracts & Wasta
- Implement pure-C# `RivalAIController` for the 5 named merchant houses (archetype utility scoring) + Odin live runtime AI debug view.
- Integrate **Dialogue System for Unity** (UI Toolkit Dialogue UI) wired to `OnSecretContractTriggered` for Secret Contracts (accept/negotiate/report choices) and Tier 3 Shophetim Public Tenders.
- Build **Wasta Intrigue Panel** (Spy, Speed Up, Sabotage, Poach, Shift Market, Source Secret Contract) with detection/backlash rolls and Feel alert feedback.
- **Verify:** Headless 365-day soak test completes in NUnit with zero exceptions; all 5 AI rivals accumulate wealth and react to market/Wasta events.

## Phase 5: Trial Verdict, Endless Sandbox & Mobile/PC Polish
- Implement Day 365 **Trial of the First Year Verdict** leaderboard (liquidating unfinished jobs at 50%) and **"Continue as Council Member (Endless Sandbox)"** button (`isCouncilMember = true`).
- Implement versioned JSON Save/Load (monthly auto-save + 3 manual slots).
- Finalize Flat Kit lighting, Blender 5.3 stylized Tyre landmarks/galleys, 2D portraits/icons (zero 3D character rigs), audio SFX/music, and mobile build profiling (target <150 MB APK/IPA, 60 FPS).
