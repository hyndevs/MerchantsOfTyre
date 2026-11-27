using MerchantsOfTyre.Sim.Economy;
using NUnit.Framework;

namespace MerchantsOfTyre.Tests
{
    [TestFixture]
    public sealed class CurrencyFormatterTests
    {
        [Test]
        public void Constants_MatchGddSpec()
        {
            Assert.AreEqual(4, CurrencyFormatter.PrutahPerShekel);
            Assert.AreEqual(10, CurrencyFormatter.ShekelsPerStater);
            Assert.AreEqual(40, CurrencyFormatter.PrutahPerStater);
            Assert.AreEqual(24, CurrencyFormatter.StartingTreasuryPrutah);
        }

        [Test]
        public void StartingTreasury_EqualsFiveShekelsFourPrutahAndSixShekels()
        {
            int fromFiveShFourP = CurrencyFormatter.FromDenominations(0, 5, 4);
            int fromSixSh = CurrencyFormatter.FromDenominations(0, 6, 0);

            Assert.AreEqual(24, fromFiveShFourP);
            Assert.AreEqual(24, fromSixSh);
            Assert.AreEqual(CurrencyFormatter.StartingTreasuryPrutah, fromFiveShFourP);
            Assert.AreEqual("6 Sh", CurrencyFormatter.FormatCompact(24));
            Assert.AreEqual("6 Sh (24 P)", CurrencyFormatter.FormatWithRawPrutah(24));
        }

        [TestCase(0, "0 P")]
        [TestCase(1, "1 P")]
        [TestCase(3, "3 P")]
        [TestCase(4, "1 Sh")]
        [TestCase(5, "1 Sh 1 P")]
        [TestCase(24, "6 Sh")]
        [TestCase(40, "1 S")]
        [TestCase(44, "1 S 1 Sh")]
        [TestCase(45, "1 S 1 Sh 1 P")]
        [TestCase(83, "2 S 3 P")]
        [TestCase(-1, "-1 P")]
        [TestCase(-4, "-1 Sh")]
        [TestCase(-24, "-6 Sh")]
        [TestCase(-45, "-1 S 1 Sh 1 P")]
        public void FormatCompact_FormatsExpectedDenominations(int prutah, string expected)
        {
            Assert.AreEqual(expected, CurrencyFormatter.FormatCompact(prutah));
        }

        [TestCase(0, "0 P")]
        [TestCase(3, "3 P")]
        [TestCase(-3, "-3 P")]
        [TestCase(4, "1 Sh (4 P)")]
        [TestCase(24, "6 Sh (24 P)")]
        [TestCase(45, "1 S 1 Sh 1 P (45 P)")]
        [TestCase(-24, "-6 Sh (-24 P)")]
        public void FormatWithRawPrutah_FormatsExpectedString(int prutah, string expected)
        {
            Assert.AreEqual(expected, CurrencyFormatter.FormatWithRawPrutah(prutah));
        }

        [TestCase(0, "0 P")]
        [TestCase(1, "+1 P")]
        [TestCase(45, "+1 S 1 Sh 1 P")]
        [TestCase(-1, "-1 P")]
        [TestCase(-4, "-1 Sh")]
        [TestCase(-45, "-1 S 1 Sh 1 P")]
        public void FormatSignedDelta_FormatsExpectedSign(int delta, string expected)
        {
            Assert.AreEqual(expected, CurrencyFormatter.FormatSignedDelta(delta));
        }

        [Test]
        public void ToDenominations_RoundTripsForPositiveAndNegativeValues()
        {
            for (int value = -200; value <= 200; value++)
            {
                CurrencyFormatter.CurrencyBreakdown breakdown = CurrencyFormatter.ToDenominations(value);
                int magnitude = CurrencyFormatter.FromDenominations(breakdown.Staters, breakdown.Shekels, breakdown.Prutah);
                int reconstructed = breakdown.IsNegative ? -magnitude : magnitude;

                Assert.AreEqual(value, reconstructed);
                Assert.AreEqual(value < 0, breakdown.IsNegative);
                Assert.That(breakdown.Shekels, Is.InRange(0, 9));
                Assert.That(breakdown.Prutah, Is.InRange(0, 3));
            }
        }
    }
}
