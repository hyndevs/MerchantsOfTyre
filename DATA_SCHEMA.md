# Data Schema, Plugin Boundaries & Economy Math

## 1. Assembly & Plugin Boundaries
| Assembly | UnityEngine Ref? | Allowed Plugins | Responsibility |
| :--- | :--- | :--- | :--- |
| `MerchantsOfTyre.Sim` | **NO** (`noEngineReferences: true`) | **NONE** | Pure C# clock, economy, AI rivals, Dijkstra travel, Wasta, JSON save/load. |
| `MerchantsOfTyre.Unity` | Yes | **Dialogue System**, **Flat Kit**, **Feel** | UI Toolkit screens, 126 BC map, `TyreFeedbackRouter`, Dialogue System event bridge. |
| `MerchantsOfTyre.Editor` | Yes (Editor only) | **Odin Inspector** | `TyreEconomyWindow` (`[TableList]`), data validation, JSON import/export, runtime AI inspector. |
| `MerchantsOfTyre.Tests` | EditMode NUnit | None | Automated unit tests & headless 365-day economy soak tests. |

---

## 2. Pricing & Profit Formulas (Integer Prutah)
- `1 Silver Shekel = 4 Prutah` | `1 Gold Stater = 40 Prutah`.
- **Raw Material Lookup:** `marketPricesPrutah[marketIndex + 1]` (index `0=M-1` through `4=M+3`).
- **Guild Crafting Fee:**
  - `standing >= 71` (Happy): `guild.happyFeePrutah` (`1 P`)
  - `standing >= 31` (Neutral): `guild.neutralFeePrutah` (`2–3 P`)
  - `standing <= 30` (Angry): `guild.angryFeePrutah` (`4–5 P`)
- **Primary Buyer Bonus:** `+10%` (minimum `+1 P`) over `sellPricesPrutah[linkedMarketIndex + 1]`.

---

## 3. Pure C# Simulation Contracts (`MerchantsOfTyre.Sim.Data`)
```csharp
namespace MerchantsOfTyre.Sim.Data
{
    public enum MarketZone { InnerCity, NorthPort_Sidon, SouthPort_Melqart }
    public enum GuildType { MetalWorking, LeatherWorking, DyeVats, MarketCraftsman, ShipBuilding, WoodWorking, Glassworks }
    public enum DistrictType { Temple, MarketPlace, SidonPort, MelqartPort, Harbour, LandBridge, Residential, InlandEstates, AgriculturalZone, TavernsInns, GuildDistrict }
    public enum RivalArchetype { Industrialist, LuxuryMonopolist, Schemer, Arbitrageur, Politician }
    public enum WastaActionType { SpyLedger, SpeedUpJob, SabotageRival, PoachContract, ShiftMarket, SourceSecretContract }

    [System.Serializable]
    public class CommodityDef
    {
        public string id;
        public string displayName;
        public MarketZone originZone;
        public string primaryUses;
        public int baseBuyPrutah;
        public int baseSellPrutah;
        public int[] marketPricesPrutah; // [M-1, M0, M+1, M+2, M+3]
        public int baseDailyStock;
    }

    [System.Serializable]
    public class IngredientQty
    {
        public string commodityId;
        public int quantity;
    }

    [System.Serializable]
    public class RecipeContractDef
    {
        public int contractNumber;
        public string id;
        public string displayName;
        public GuildType guild;
        public MarketZone marketEffectZone;
        public int timeBlocks; // DurationDays = timeBlocks * 15
        public IngredientQty[] inputs;
        public int[] sellPricesPrutah; // [Sell-1, Sell0, Sell+1, Sell+2]
        public string primaryBuyerDistrictId;
        public string secondaryBuyerDistrictId;
    }

    [System.Serializable]
    public class SecretContractDef
    {
        public string id;
        public string contractName;
        public string clientName;
        public string originLocation;
        public string flavorText;
        public string dialogueConversationTitle; // Maps to Dialogue System for Unity entry
        public IngredientQty[] requiredItems;
        public int fixedRewardPrutah;
        public int bonusWasta;
        public int scandalRiskPercent;
        public int expiryDays;
    }

    [System.Serializable]
    public class DistrictDef
    {
        public string id;
        public string displayName;
        public DistrictType districtType;
        public GuildType? linkedGuild;
        public MarketZone? linkedMarket;
        public float mapNormX;
        public float mapNormY;
        public string[] adjacentDistrictIds;
        public int transitTollPrutah; // 1 for Temple / Port ferry
    }

    [System.Serializable]
    public class AgentState
    {
        public string agentId;
        public string name;
        public bool isPlayerCharacter;
        public int monthlySalaryPrutah;
        public string currentDistrictId;
        public string targetDistrictId;
        public int travelDaysRemaining;
        public string assignedTaskId;
    }

    [System.Serializable]
    public class ActiveCraftingJob
    {
        public string jobId;
        public string ownerHouseId;
        public string recipeId;
        public GuildType guild;
        public int startDay;
        public int completionDay;
        public bool isSabotaged;
    }

    [System.Serializable]
    public class MerchantHouseState
    {
        public string houseId;
        public string displayName;
        public bool isPlayer;
        public RivalArchetype? archetype;
        public int treasuryPrutah; // Starts at 24P
        public int wastaPoints;    // 0..100, starts at 25
        public int shophetAbdimelqartFavor;
        public int shophetHerakleidesFavor;
        public bool isCouncilMember; // DLC / Sandbox hook
        public System.Collections.Generic.Dictionary<string, int> inventory;
        public System.Collections.Generic.Dictionary<GuildType, int> guildStanding;
        public System.Collections.Generic.List<AgentState> agents;
        public System.Collections.Generic.List<ActiveCraftingJob> activeJobs;
    }
}
```

## 4. Sim-to-Unity Event Bus (Feeds Feel & Dialogue System)
`MerchantsOfTyre.Sim` raises plain C# events (`event Action<...>`) that `TyreFeedbackRouter` (Feel) and `NarrativeEventBridge` (Dialogue System) subscribe to:
- `OnDayAdvanced(int day)`
- `OnTradeExecuted(string houseId, string commodityId, int qty, int deltaPrutah)`
- `OnAgentDispatched(string agentId, string fromDistrict, string toDistrict, int tollPrutah)`
- `OnCraftingCompleted(ActiveCraftingJob job)`
- `OnSecretContractTriggered(SecretContractDef contract)` -> Pauses `GameClock`, starts Dialogue System conversation.
- `OnWastaSchemeResolved(string attackerId, string targetId, WastaActionType action, bool detected)`
