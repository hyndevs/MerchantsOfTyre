using System;
using System.Collections.Generic;

namespace MerchantsOfTyre.Sim.Economy
{
    /// <summary>
    /// Integer-only currency utilities in Bronze Prutah (4 P = 1 Sh, 40 P = 1 Gold Stater).
    /// </summary>
    public static class CurrencyFormatter
    {
        public const int PrutahPerShekel = 4;
        public const int ShekelsPerStater = 10;
        public const int PrutahPerStater = 40;
        public const int StartingTreasuryPrutah = 24;

        public readonly struct CurrencyBreakdown
        {
            public CurrencyBreakdown(int totalPrutah, int staters, int shekels, int prutah, bool isNegative)
            {
                TotalPrutah = totalPrutah;
                Staters = staters;
                Shekels = shekels;
                Prutah = prutah;
                IsNegative = isNegative;
            }

            public int TotalPrutah { get; }
            public int Staters { get; }
            public int Shekels { get; }
            public int Prutah { get; }
            public bool IsNegative { get; }
        }

        /// <summary>
        /// Converts Gold Staters, Silver Shekels, and Bronze Prutah into integer Bronze Prutah.
        /// </summary>
        public static int FromDenominations(int staters, int shekels, int prutah)
        {
            checked
            {
                return (staters * PrutahPerStater) + (shekels * PrutahPerShekel) + prutah;
            }
        }

        /// <summary>
        /// Breaks an integer Bronze Prutah amount into Gold Staters, Silver Shekels, and Bronze Prutah.
        /// </summary>
        public static CurrencyBreakdown ToDenominations(int totalPrutah)
        {
            bool isNegative = totalPrutah < 0;
            long abs = Math.Abs((long)totalPrutah);

            int staters = (int)(abs / PrutahPerStater);
            long remainderAfterStaters = abs % PrutahPerStater;
            int shekels = (int)(remainderAfterStaters / PrutahPerShekel);
            int prutah = (int)(remainderAfterStaters % PrutahPerShekel);

            return new CurrencyBreakdown(totalPrutah, staters, shekels, prutah, isNegative);
        }

        /// <summary>
        /// Formats an integer Bronze Prutah amount using compact canonical denominations (S, Sh, P),
        /// omitting zero components except when totalPrutah is 0 ("0 P").
        /// </summary>
        public static string FormatCompact(int totalPrutah)
        {
            if (totalPrutah == 0)
            {
                return "0 P";
            }

            CurrencyBreakdown breakdown = ToDenominations(totalPrutah);
            var parts = new List<string>(3);

            if (breakdown.Staters > 0)
            {
                parts.Add($"{breakdown.Staters} S");
            }

            if (breakdown.Shekels > 0)
            {
                parts.Add($"{breakdown.Shekels} Sh");
            }

            if (breakdown.Prutah > 0)
            {
                parts.Add($"{breakdown.Prutah} P");
            }

            string joined = string.Join(" ", parts);
            return breakdown.IsNegative ? "-" + joined : joined;
        }

        /// <summary>
        /// Formats compact denominations plus raw Prutah count when magnitude is at least 1 Shekel.
        /// </summary>
        public static string FormatWithRawPrutah(int totalPrutah)
        {
            string compact = FormatCompact(totalPrutah);
            if (Math.Abs((long)totalPrutah) < PrutahPerShekel)
            {
                return compact;
            }

            return $"{compact} ({totalPrutah} P)";
        }

        /// <summary>
        /// Formats a signed currency delta with explicit '+' for positive values.
        /// </summary>
        public static string FormatSignedDelta(int deltaPrutah)
        {
            if (deltaPrutah == 0)
            {
                return "0 P";
            }

            string formatted = FormatCompact(deltaPrutah);
            return deltaPrutah > 0 ? "+" + formatted : formatted;
        }
    }
}
