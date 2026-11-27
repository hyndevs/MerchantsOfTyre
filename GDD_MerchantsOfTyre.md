# Game Design Document: Merchants of Tyre (126 BC)

## 1. High Concept & Setting
- **Title:** *Merchants of Tyre*
- **Genre:** Real-Time-with-Pause (RTwP) Economic, Political & Intrigue Grand Strategy (CK2-style)
- **Platforms:** PC (Windows/macOS) & Mobile (Android/iOS) — designed to be ultra-lightweight.
- **Setting:** The ancient Phoenician peninsula city-state of **Tyre in 126 BC**, immediately after assassinating the fleeing Seleucid king and declaring an autonomous republic.
- **Core Premise ("The Trial of the First Year"):**
  Two elected supreme magistrates (*Shophetim*)—**Abdimelqart** (devout traditionalist High Priest) and **Herakleides** (shrewd Hellenized merchant)—announce *The Trial of the First Year* to fill a tie-breaking lifetime seat on the deadlocked Council of Elders. Competing merchants forfeit their fortunes to the Temple of Melqart and start from scratch with **5 Silver Shekels and 4 Bronze Prutah (`24 Prutah`)**. Whoever holds the highest net wealth at Day 365 wins the seat.
- **Endless Sandbox & DLC Readiness:**
  - Winning at Day 365 grants `isCouncilMember = true` and unlocks **Endless Sandbox Mode** (Year 2+).
  - Core systems (`IWorldRegion`, `ExternalTradeNode`, `ICouncilMechanic`) are cleanly abstracted so future DLCs can unlock the broader Phoenician/Mediterranean trade network (Sidon, Byblos, Cyprus, Antioch, Alexandria, Carthage) and Council legislation without refactoring the base game.

---

## 2. Core Loop & RTwP Tick Architecture
- **Time Speeds:** `Paused (0x)`, `1x` (1 day / 2.0s), `2x` (1 day / 1.0s), `3x` (1 day / 0.5s), `5x` (1 day / 0.15s).
- **Auto-Pause Triggers (Configurable):** Secret Contract events (Dialogue System pop-ups), Public Tender announcements, Wasta sabotage alerts, crafting completions.
- **Calendar Conversion:** 1 Year = 365 Days. `1 Legacy Time Block = 15 Days` (e.g., 2 blocks = 30 days; 8 blocks = 120 days).

| Cadence | Simulated Systems |
| :--- | :--- |
| **Daily Tick** | Agent travel countdowns, active crafting progress, Wasta scheme timers, AI rival daily utility checks, stock replenishment. |
| **Bi-Weekly (15 Days)** | Market Index recalculation (`M-1` to `M+3`), new Tier 2 Guild Ledger contracts, Secret Contract event rolls, Public Tender updates. |
| **Monthly (30 Days)** | Hired Factor salaries deducted, guild standing drift, Shophetim approval audit, auto-save. |
| **Seasonal (90 Days)** | Sailing season effects (Winter storms restrict North/South port imports; Summer festivals boost luxury demand). |

---

## 3. Currency & Economy Engine
- **Integer Currency (Prutah):** Stored strictly as `int` in **Bronze Prutah (P)** to prevent float rounding bugs.
  - `4 P = 1 Silver Shekel (Sh)` | `10 Sh = 1 Gold Stater (S) = 40 P`.
  - Starting Treasury: `24 P` (`5 Sh, 4 P`).
- **3 Regional Markets (`M-1` to `M+3`):**
  1. **Inner City (Local Harvest & Estates):** Cedar Timber, Wood, Gem stones, Raw Hides / Fur, Murex Sea Snails.
  2. **Sidon Port — North Port (Metal Imports):** Bronze, Copper, Iron, Lead.
  3. **Melqart Port — South Port (Technical & Alchemical Imports):** Alchemy, Pigments, Aromatics, Textiles.
- **Bottleneck Commodities (from Economy Analysis):** *Wood* (23.2% of recipes), *Alchemy* (20.2%), and *Raw Hides/Fur* (19.2%).
- **7 Craft Guilds & Relationship Meters (`0–100`):**
  - **Angry (`0–30`):** Surcharge fee | **Neutral (`31–70`):** Standard fee | **Happy (`71–100`):** Discounted fee & occasional bonus yield.
  - Guilds: *Metal Working* (North), *Leather Working* (Inner), *Dye Vats / Tailoring* (Inner), *Market / Craftsman* (South), *Ship Building Site* (North), *Wood Working* (Inner), *Glassworks* (South).

---

## 4. Contracts & Narrative Events (Dialogue System for Unity)
- **Tier 1 (Raw Materials):** Instant buy/sell arbitrage at districts where an Agent is stationed.
- **Tier 2 (Guild Contracts — ~140 Recipes):** Require Tier 1 materials + Guild fee + `15–90 days`. Guild Ledger UI auto-calculates live profit margin, Primary vs. Secondary Buyer bonus, and Day 365 Trial Cutoff warnings (unfinished goods liquidate at 50%).
- **Tier 3 (Shophetim Public Tenders):** City-wide commissions from Abdimelqart & Herakleides combining Tier 1 + Tier 2 goods; first house to deliver wins coin + Shophetim Favor.
- **Secret Contracts (37 Narrative Events):** Delivered via **Dialogue System for Unity** (UI Toolkit overlay, auto-pauses clock). Players can **Accept** (fixed market-proof payout + scandal risk), **Negotiate** (spend Wasta for bonus coin), or **Report to Shophetim** (gain Favor/Wasta).

---

## 5. CK2-Style Agent Movement
- Click any district on the 126 BC Tyre map → dispatch the **Player Character** (free upkeep, Wasta bonus) or a **Hired Factor** (monthly salary `4 P / 1 Sh`).
- Shortest path and travel days (`1–3 days`) computed by a lightweight pure-C# Dijkstra over the ~15-node district graph.
- Crossing the **Temple of Melqart** or ferrying between **Sidon Port** and **Melqart Port** automatically deducts `1 Prutah` toll.

---

## 6. Five Named AI Rival Houses
3 to 5 rivals spawn per campaign, driven by pure-C# archetype utility scorers:
1. **House of Barca (Hamilcar Barca) — *The Industrialist*:** Metal Working, Ship Building, Tier 3 Public Tenders; corners bronze and cedar.
2. **House of Eshmun (Jezebel of the Vats) — *The Luxury Monopolist*:** Dye Vats (Tyrian Purple) & Glassworks; maximizes Guild Happiness.
3. **House of Melqart's Shadow (Bodashtart) — *The Schemer*:** Taverns, Secret Contracts, and aggressive Wasta sabotage against the wealth leader.
4. **House of Hellas (Nikias the Rhodian) — *The Arbitrageur*:** Hires multiple Factors early to flip Tier 1 commodities across ports on market swings.
5. **House of the Causeway (Sicharbas) — *The Politician*:** Chases Shophetim Favor and Public Tenders to sway civic decrees and tariffs.

---

## 7. Wasta — Intrigue & Favor System
Regenerating Influence meter (`0–100`, starts at `25`) earned via Secret Contracts, Temple donations, Public Tenders, and Tavern networking:
1. **Spy on Ledger** — Reveal a rival's active jobs and Secret Contracts.
2. **Grease the Wheels** — Speed up your active crafting job by `15 days`.
3. **Guild Sabotage** — Delay a rival's job by `30–60 days` & drop their guild standing.
4. **Poach Contract** — Steal an unfulfilled Tier 2 or Secret Contract from a rival.
5. **Whisper in the Market** — Shift a target market zone by `+1` or `-1` for `30 days`.
6. **"I Know a Guy"** — Trigger a high-value Secret Contract event immediately.
Aggressive actions carry a detection roll; being caught reduces Shophetim/Guild standing and opens a retaliation window.
