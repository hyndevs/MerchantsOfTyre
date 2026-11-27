using System;

namespace MerchantsOfTyre.Sim.Data
{
    [Serializable]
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

        /// <summary>
        /// Returns the market price in Bronze Prutah for a market index in [-1, 3].
        /// </summary>
        public int GetPriceAtMarketIndex(int marketIndex)
        {
            if (marketPricesPrutah == null || marketPricesPrutah.Length != 5)
            {
                throw new InvalidOperationException(
                    $"Commodity '{id}' must define exactly 5 market prices [M-1..M+3].");
            }

            if (marketIndex < -1 || marketIndex > 3)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(marketIndex),
                    marketIndex,
                    "Market index must be between -1 (M-1) and 3 (M+3).");
            }

            return marketPricesPrutah[marketIndex + 1];
        }
    }

    [Serializable]
    public class CommoditySeedFile
    {
        public int schemaVersion = 1;
        public string currencyNote = "All values are integers in Bronze Prutah. 4 Prutah = 1 Silver Shekel. 40 Prutah = 1 Gold Stater.";
        public string[] marketIndexOrder = { "M-1", "M0", "M+1", "M+2", "M+3" };
        public CommodityDef[] commodities = Array.Empty<CommodityDef>();
    }
}
