using System;
using System.IO;
using System.Reflection;
using MerchantsOfTyre.Sim.Data;
using MerchantsOfTyre.Sim.Economy;
using NUnit.Framework;
using UnityEngine;

namespace MerchantsOfTyre.Tests
{
    [TestFixture]
    public sealed class CommodityDatabaseTests
    {
        private static string GetSeedFilePath()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "data", "commodities_seed.json"));
        }

        [Test]
        public void LoadFromFile_LoadsAll13CommoditiesAndZones()
        {
            string seedPath = GetSeedFilePath();
            Assert.IsTrue(File.Exists(seedPath), $"Expected seed file at '{seedPath}'.");

            CommodityDatabase db = CommodityDatabase.LoadFromFile(seedPath);

            Assert.AreEqual(1, db.SchemaVersion);
            Assert.AreEqual(13, db.Count);
            Assert.AreEqual(5, db.GetByZone(MarketZone.InnerCity).Count);
            Assert.AreEqual(4, db.GetByZone(MarketZone.NorthPort_Sidon).Count);
            Assert.AreEqual(4, db.GetByZone(MarketZone.SouthPort_Melqart).Count);
        }

        [Test]
        public void LoadedCommodities_HaveExactExpectedPricesAndMarketIndices()
        {
            CommodityDatabase db = CommodityDatabase.LoadFromFile(GetSeedFilePath());

            CommodityDef cedar = db.GetById("cedar_timber");
            Assert.AreEqual("Cedar Timber", cedar.displayName);
            Assert.AreEqual(MarketZone.InnerCity, cedar.originZone);
            Assert.AreEqual(8, cedar.baseBuyPrutah);
            Assert.AreEqual(9, cedar.baseSellPrutah);
            Assert.AreEqual(6, cedar.baseDailyStock);
            Assert.AreEqual(6, cedar.GetPriceAtMarketIndex(-1));
            Assert.AreEqual(8, cedar.GetPriceAtMarketIndex(0));
            Assert.AreEqual(8, cedar.GetPriceAtMarketIndex(1));
            Assert.AreEqual(10, cedar.GetPriceAtMarketIndex(2));
            Assert.AreEqual(11, cedar.GetPriceAtMarketIndex(3));

            CommodityDef wood = db.GetById("wood");
            Assert.AreEqual(1, wood.baseBuyPrutah);
            Assert.AreEqual(2, wood.baseSellPrutah);
            Assert.AreEqual(16, wood.baseDailyStock);
            Assert.AreEqual(4, wood.GetPriceAtMarketIndex(3));

            CommodityDef iron = db.GetById("iron");
            Assert.AreEqual(MarketZone.NorthPort_Sidon, iron.originZone);
            Assert.AreEqual(3, iron.baseBuyPrutah);
            Assert.AreEqual(4, iron.baseSellPrutah);
            Assert.AreEqual(2, iron.GetPriceAtMarketIndex(-1));
            Assert.AreEqual(6, iron.GetPriceAtMarketIndex(3));

            CommodityDef alchemy = db.GetById("alchemy");
            Assert.AreEqual(MarketZone.SouthPort_Melqart, alchemy.originZone);
            Assert.AreEqual(4, alchemy.baseBuyPrutah);
            Assert.AreEqual(5, alchemy.baseSellPrutah);
            Assert.AreEqual(3, alchemy.GetPriceAtMarketIndex(-1));
            Assert.AreEqual(7, alchemy.GetPriceAtMarketIndex(3));

            CommodityDef textiles = db.GetById("textiles");
            Assert.AreEqual(MarketZone.SouthPort_Melqart, textiles.originZone);
            Assert.AreEqual(2, textiles.baseBuyPrutah);
            Assert.AreEqual(3, textiles.baseSellPrutah);
            Assert.AreEqual(12, textiles.baseDailyStock);

            Assert.Throws<ArgumentOutOfRangeException>(() => cedar.GetPriceAtMarketIndex(-2));
            Assert.Throws<ArgumentOutOfRangeException>(() => cedar.GetPriceAtMarketIndex(4));
        }

        [Test]
        public void ToJsonAndLoadFromJson_RoundTripsWithoutEscapingPlusOrLosingData()
        {
            CommodityDatabase original = CommodityDatabase.LoadFromFile(GetSeedFilePath());
            string json = original.ToJson();

            Assert.That(json, Does.Contain("\"M+1\""));
            Assert.That(json, Does.Not.Contain("\\u002B"));

            CommodityDatabase reloaded = CommodityDatabase.LoadFromJson(json);
            Assert.AreEqual(original.Count, reloaded.Count);
            Assert.AreEqual(original.SchemaVersion, reloaded.SchemaVersion);

            for (int i = 0; i < original.All.Count; i++)
            {
                CommodityDef a = original.All[i];
                CommodityDef b = reloaded.GetById(a.id);

                Assert.AreEqual(a.displayName, b.displayName);
                Assert.AreEqual(a.originZone, b.originZone);
                Assert.AreEqual(a.primaryUses, b.primaryUses);
                Assert.AreEqual(a.baseBuyPrutah, b.baseBuyPrutah);
                Assert.AreEqual(a.baseSellPrutah, b.baseSellPrutah);
                Assert.AreEqual(a.baseDailyStock, b.baseDailyStock);
                CollectionAssert.AreEqual(a.marketPricesPrutah, b.marketPricesPrutah);
            }
        }

        [Test]
        public void SimAssembly_HasZeroUnityOrThirdPartyPluginReferences()
        {
            Assembly simAssembly = typeof(CommodityDatabase).Assembly;
            AssemblyName[] referenced = simAssembly.GetReferencedAssemblies();

            for (int i = 0; i < referenced.Length; i++)
            {
                string name = referenced[i].Name ?? string.Empty;
                Assert.IsFalse(name.StartsWith("UnityEngine", StringComparison.OrdinalIgnoreCase), $"Forbidden reference: {name}");
                Assert.IsFalse(name.StartsWith("UnityEditor", StringComparison.OrdinalIgnoreCase), $"Forbidden reference: {name}");
                Assert.IsFalse(name.StartsWith("Sirenix", StringComparison.OrdinalIgnoreCase), $"Forbidden reference: {name}");
                Assert.IsFalse(name.StartsWith("PixelCrushers", StringComparison.OrdinalIgnoreCase), $"Forbidden reference: {name}");
                Assert.IsFalse(name.StartsWith("MoreMountains", StringComparison.OrdinalIgnoreCase), $"Forbidden reference: {name}");
            }
        }
    }
}
