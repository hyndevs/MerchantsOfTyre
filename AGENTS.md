# AGENTS.md — Merchants of Tyre (Unity 6.6 | PC & Mobile)

## 1. Strict Architecture Boundaries (DO NOT VIOLATE)
This project uses strict Unity Assembly Definitions (`.asmdef`) to isolate pure C# simulation logic from Unity and third-party plugins:

1. **`MerchantsOfTyre.Sim` (`Assets/_Project/Scripts/Sim/`)**
   - **MUST remain 100% Pure C#.**
   - **FORBIDDEN:** `using UnityEngine;`, `using Sirenix.OdinInspector;`, `using PixelCrushers.DialogueSystem;`, `using MoreMountains.Feedbacks;`, or any MonoBehaviour / ScriptableObject reference.
   - All economy math, RTwP `GameClock`, market indices, guild fees, Dijkstra district travel/tolls, 5 AI rival utility scorers, Wasta schemes, and JSON save/load live here.
   - Must pass headless NUnit EditMode tests and 365-day soak tests without launching Play Mode.

2. **`MerchantsOfTyre.Unity` (`Assets/_Project/Scripts/Unity/`)**
   - References `MerchantsOfTyre.Sim`.
   - Owns **UI Toolkit** (`UXML`/`USS`) views, the 126 BC Tyre map camera/pins, **Flat Kit** water/stylized visuals, **Dialogue System for Unity** event bridge (for Secret Contracts & Shophetim decrees), and **Feel** (`TyreFeedbackRouter` listening to `Sim` C# events).

3. **`MerchantsOfTyre.Editor` (`Assets/_Project/Scripts/Editor/`)**
   - Editor-only (`includePlatforms: ["Editor"]`).
   - Owns **Odin Inspector** tools (`TyreEconomyWindow`, `[TableList]` balance editors, JSON import/export sync, and live runtime AI debugger).

## 2. Mobile-First & Lightweight Guardrails
- **Target Platforms:** Windows/macOS (PC) and Android/iOS (Mobile).
- **NO 3D Character Rigs:** Do not import or instantiate rigged 3D characters (no BoZo, no humanoid animators). Use crisp 2D portraits/crests and lightweight stylized map landmarks/galleys.
- **UI Stack (STRICT — UI Toolkit Only):** ALWAYS use **Unity 6.6 UI Toolkit (`ui-uitk`, `.uxml`, `.uss`, `UIDocument`)** for all runtime screens, HUDs, ledgers, drawers, and Dialogue System UI overlays. **FORBIDDEN:** Do NOT create uGUI `Canvas`, `RectTransform`, or `TextMeshPro` UI prefabs, even when optimizing for mobile. Minimum mobile touch target: `48dp`.
- **Currency:** Always store and compute currency as `int` in **Bronze Prutah** (`4 P = 1 Sh`, `40 P = 1 Gold Stater`). Never use `float`/`double` for money.
- **No Unapproved Plugins:** Only use the 4 approved packages (**Odin Inspector**, **Dialogue System for Unity**, **Flat Kit**, **Feel**). Do not add A*, Behavior Designer, or Quibli.

## 3. Verification Rule
Before marking any phase in `MVP_ROADMAP.md` complete:
1. Run EditMode NUnit tests in `MerchantsOfTyre.Tests`.
2. Confirm `MerchantsOfTyre.Sim.asmdef` has `noEngineReferences: true` and compiles with zero warnings.
