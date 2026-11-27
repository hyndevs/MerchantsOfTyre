using System;
using System.Collections.Generic;
using System.IO;
using MerchantsOfTyre.Sim.Data;
using MerchantsOfTyre.Sim.Economy;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace MerchantsOfTyre.Editor
{
    public sealed class TyreEconomyWindow : OdinMenuEditorWindow
    {
        private readonly CommodityBalancePage _commoditiesPage = new CommodityBalancePage();

        [MenuItem("Merchants of Tyre/Economy Balance Window")]
        private static void OpenWindow()
        {
            TyreEconomyWindow window = GetWindow<TyreEconomyWindow>();
            window.titleContent = new GUIContent("Tyre Economy");
            window.Show();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            _commoditiesPage.ReloadJson();
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree
            {
                { "Commodities", _commoditiesPage }
            };
            return tree;
        }

        [Serializable]
        private sealed class CommodityBalancePage
        {
            [ReadOnly]
            [LabelText("Seed JSON Path")]
            public string JsonPath = string.Empty;

            [ShowInInspector]
            [ReadOnly]
            [LabelText("Status")]
            public string StatusMessage { get; private set; } = "Not loaded yet.";

            [TableList(ShowIndexLabels = true, AlwaysExpanded = true)]
            public List<CommodityRow> Commodities = new List<CommodityRow>();

            private int _schemaVersion = 1;
            private string _currencyNote = "All values are integers in Bronze Prutah. 4 Prutah = 1 Silver Shekel. 40 Prutah = 1 Gold Stater.";
            private string[] _marketIndexOrder = { "M-1", "M0", "M+1", "M+2", "M+3" };

            [HorizontalGroup("Actions")]
            [Button("Reload JSON", ButtonSizes.Medium)]
            public void ReloadJson()
            {
                JsonPath = ResolveSeedJsonPath();

                try
                {
                    CommodityDatabase db = CommodityDatabase.LoadFromFile(JsonPath);
                    _schemaVersion = db.SchemaVersion;
                    _currencyNote = db.CurrencyNote;
                    _marketIndexOrder = CopyMarketOrder(db.MarketIndexOrder);

                    Commodities.Clear();
                    for (int i = 0; i < db.All.Count; i++)
                    {
                        Commodities.Add(CommodityRow.FromDef(db.All[i]));
                    }

                    StatusMessage = $"Loaded {Commodities.Count} commodities from seed JSON.";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Reload failed: {ex.Message}";
                    Debug.LogError($"[TyreEconomyWindow] Failed to reload '{JsonPath}': {ex}");
                }
            }

            [HorizontalGroup("Actions")]
            [Button("Save JSON", ButtonSizes.Medium)]
            public void SaveJson()
            {
                JsonPath = ResolveSeedJsonPath();

                try
                {
                    var defs = new CommodityDef[Commodities.Count];
                    for (int i = 0; i < Commodities.Count; i++)
                    {
                        defs[i] = Commodities[i].ToDef();
                    }

                    var seedFile = new CommoditySeedFile
                    {
                        schemaVersion = _schemaVersion,
                        currencyNote = _currencyNote,
                        marketIndexOrder = (string[])_marketIndexOrder.Clone(),
                        commodities = defs
                    };

                    CommodityDatabase validated = CommodityDatabase.FromSeedFile(seedFile);
                    validated.SaveToFile(JsonPath);

                    StatusMessage = $"Saved {validated.Count} commodities to seed JSON.";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Save failed: {ex.Message}";
                    Debug.LogError($"[TyreEconomyWindow] Failed to save '{JsonPath}': {ex}");
                }
            }

            private static string ResolveSeedJsonPath()
            {
                return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "data", "commodities_seed.json"));
            }

            private static string[] CopyMarketOrder(IReadOnlyList<string> source)
            {
                if (source == null || source.Count == 0)
                {
                    return new[] { "M-1", "M0", "M+1", "M+2", "M+3" };
                }

                var copy = new string[source.Count];
                for (int i = 0; i < source.Count; i++)
                {
                    copy[i] = source[i];
                }

                return copy;
            }
        }

        [Serializable]
        private sealed class CommodityRow
        {
            [TableColumnWidth(120)]
            public string Id;

            [TableColumnWidth(130)]
            public string DisplayName;

            [TableColumnWidth(135)]
            public MarketZone OriginZone;

            [TableColumnWidth(170)]
            public string PrimaryUses;

            [TableColumnWidth(65, Resizable = false)]
            [LabelText("Buy (P)")]
            public int BaseBuyPrutah;

            [TableColumnWidth(65, Resizable = false)]
            [LabelText("Sell (P)")]
            public int BaseSellPrutah;

            [TableColumnWidth(52, Resizable = false)]
            [LabelText("M-1")]
            public int PriceMMinus1;

            [TableColumnWidth(52, Resizable = false)]
            [LabelText("M0")]
            public int PriceM0;

            [TableColumnWidth(52, Resizable = false)]
            [LabelText("M+1")]
            public int PriceMPlus1;

            [TableColumnWidth(52, Resizable = false)]
            [LabelText("M+2")]
            public int PriceMPlus2;

            [TableColumnWidth(52, Resizable = false)]
            [LabelText("M+3")]
            public int PriceMPlus3;

            [TableColumnWidth(75, Resizable = false)]
            [LabelText("Daily Stock")]
            public int BaseDailyStock;

            public static CommodityRow FromDef(CommodityDef def)
            {
                return new CommodityRow
                {
                    Id = def.id,
                    DisplayName = def.displayName,
                    OriginZone = def.originZone,
                    PrimaryUses = def.primaryUses,
                    BaseBuyPrutah = def.baseBuyPrutah,
                    BaseSellPrutah = def.baseSellPrutah,
                    PriceMMinus1 = def.GetPriceAtMarketIndex(-1),
                    PriceM0 = def.GetPriceAtMarketIndex(0),
                    PriceMPlus1 = def.GetPriceAtMarketIndex(1),
                    PriceMPlus2 = def.GetPriceAtMarketIndex(2),
                    PriceMPlus3 = def.GetPriceAtMarketIndex(3),
                    BaseDailyStock = def.baseDailyStock
                };
            }

            public CommodityDef ToDef()
            {
                return new CommodityDef
                {
                    id = Id,
                    displayName = DisplayName,
                    originZone = OriginZone,
                    primaryUses = PrimaryUses,
                    baseBuyPrutah = BaseBuyPrutah,
                    baseSellPrutah = BaseSellPrutah,
                    marketPricesPrutah = new[]
                    {
                        PriceMMinus1,
                        PriceM0,
                        PriceMPlus1,
                        PriceMPlus2,
                        PriceMPlus3
                    },
                    baseDailyStock = BaseDailyStock
                };
            }
        }
    }
}
