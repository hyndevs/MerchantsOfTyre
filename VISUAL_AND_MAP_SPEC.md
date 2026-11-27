# Visual Aesthetic & 126 BC Map Specification (Lightweight PC + Mobile)

## 1. Historical Geography of Ancient Tyre (126 BC)
By 126 BC, **Alexander the Great's Causeway (Land Bridge)** had silted into a permanent sandy neck connecting the former island to mainland Palaetyrus:
- **West / Center (The Ancient Island):** Elongated north-south limestone island ringed by sea walls.
  - **North Tip — Sidonian Port (North Port):** Enclosed northern harbor; **Metal Imports** (Bronze, Copper, Iron, Lead) & **Ship Building Site**.
  - **South Tip — Melqart / Egyptian Port (South Port):** Southern harbor; **Technical & Alchemical Imports** (Alchemy, Pigments, Aromatics, Textiles) & **Glassworks**.
  - **Center-West — Temple of Melqart:** Monumental sanctuary and starting node for all merchants.
  - **Center — Market Place (Agora) & Taverns/Inns:** Commercial core and rumor/Wasta hub.
  - **Industrial Quarters:** **Dye Vats / Tailoring** (positioned downwind on the southern/eastern edge), **Metal Working** (near Sidon Port), **Wood Working**, **Leather Working**, and **Residential Area**.
- **East Neck — The Land Bridge (Causeway):** Trade & military chokepoint; primary buyer for weapons, armor, and leather gear.
- **East Mainland — Tyrian Inland Estates & Agricultural Zone:** Patrician villas (luxury buyers) and cedar/timber supply routes from Mount Lebanon.

---

## 2. Lightweight Visual Direction (Flat Kit + Blender 5.3)
- **Zero 3D Character Rigs:** Keep mobile memory and build size tiny. Represent the Shophetim, 5 Rivals, and Secret Contract clients with crisp **2D illustrated portraits/busts** and heraldic house crests.
- **3D Map & Water:**
  - Low-poly stylized 126 BC Tyre peninsula modeled in **Blender 5.3** with crisp bevels and miniature architectural landmarks (Temple columns, harbor breakwaters, dye vats, causeway).
  - **Flat Kit Water** for the Levantine Sea (`#1E4D6B` deep azure to `#2E6F8E` coastal shoals, subtle stylized foam along the sea walls and causeway).
  - **Flat Kit Toon Shading** on landmarks and tiny animated trade galleys sailing into Sidon & Melqart ports (SRP Batcher friendly for 60 FPS mobile).
- **UI Color Palette (UI Toolkit USS):**
  - **Tyrian Purple:** `#5B1E4A` / `#7A2863` (headers, Council seals, player crest).
  - **Burnished Bronze & Gold:** `#C49A45` / `#8C6239` (coins, active district borders).
  - **Warm Parchment / Vellum:** `#F2E6D0` with `#2B2118` dark sepia ink text.

---

## 3. Shared PC & Mobile UI Layout (UI Toolkit)
- **Top Bar:** House Crest, Treasury (`G / Sh / P`), Rank (`#1/5`), Wasta (`25/100`), Calendar & Speed (`|| 1x 2x 3x 5x`), Shophetim Favor, Settings/Save.
- **Action Dock:** `Markets` | `Guild Ledger` | `Agents` | `Contracts` | `Wasta` | `Rivals`.
- **Responsive Drawers:** Side-docked on 16:9 PC; swipeable bottom/side sheets on Mobile (`>= 48dp` buttons, one-tap "Auto-Buy Missing Materials", live profit-per-day badges).
