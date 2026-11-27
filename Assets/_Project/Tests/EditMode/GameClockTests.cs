using MerchantsOfTyre.Sim.Time;
using NUnit.Framework;

namespace MerchantsOfTyre.Tests
{
    [TestFixture]
    public sealed class GameClockTests
    {
        [Test]
        public void InitialState_StartsAtDay1Year1SpringPaused()
        {
            var clock = new GameClock();

            Assert.AreEqual(1, clock.CurrentDay);
            Assert.AreEqual(0, clock.DaysElapsed);
            Assert.AreEqual(1, clock.Year);
            Assert.AreEqual(1, clock.DayOfYear);
            Assert.AreEqual(Season.Spring, clock.CurrentSeason);
            Assert.AreEqual(GameSpeed.Paused, clock.CurrentSpeed);
            Assert.IsTrue(clock.IsPaused);
            Assert.AreEqual(0.0, clock.DayProgressNormalized);
        }

        [Test]
        public void PausedClock_DoesNotAdvanceOnUpdate()
        {
            var clock = new GameClock(GameSpeed.Paused);
            int dailyCount = 0;
            clock.OnDayAdvanced += _ => dailyCount++;

            clock.Update(100.0);

            Assert.AreEqual(1, clock.CurrentDay);
            Assert.AreEqual(0, clock.DaysElapsed);
            Assert.AreEqual(0, dailyCount);
        }

        [TestCase(GameSpeed.Speed1x, 2.0)]
        [TestCase(GameSpeed.Speed2x, 1.0)]
        [TestCase(GameSpeed.Speed3x, 0.5)]
        [TestCase(GameSpeed.Speed5x, 0.15)]
        public void SpeedSettings_AdvanceOneDayAtExactStepDuration(GameSpeed speed, double secondsPerDay)
        {
            var clock = new GameClock(speed);
            Assert.AreEqual(secondsPerDay, GameClock.GetSecondsPerDay(speed), 1e-9);

            clock.Update(secondsPerDay * 0.5);
            Assert.AreEqual(1, clock.CurrentDay);
            Assert.AreEqual(0.5, clock.DayProgressNormalized, 1e-6);

            clock.Update(secondsPerDay * 0.5);
            Assert.AreEqual(2, clock.CurrentDay);
            Assert.AreEqual(1, clock.DaysElapsed);
        }

        [Test]
        public void Speed5x_AdvancesTenDaysInOnePointFiveSeconds()
        {
            var clock = new GameClock(GameSpeed.Speed5x);
            int daysFired = 0;
            clock.OnDayAdvanced += _ => daysFired++;

            clock.Update(1.5);

            Assert.AreEqual(10, daysFired);
            Assert.AreEqual(10, clock.DaysElapsed);
            Assert.AreEqual(11, clock.CurrentDay);
        }

        [Test]
        public void CadenceRollovers_FireOnExactDayBoundaries()
        {
            var clock = new GameClock();
            int daily = 0;
            int biWeekly = 0;
            int monthly = 0;
            int seasonal = 0;
            int yearly = 0;
            Season lastSeason = clock.CurrentSeason;

            clock.OnDayAdvanced += _ => daily++;
            clock.OnBiWeeklyTick += _ => biWeekly++;
            clock.OnMonthlyTick += _ => monthly++;
            clock.OnSeasonalTick += (_, s) =>
            {
                seasonal++;
                lastSeason = s;
            };
            clock.OnYearCompleted += _ => yearly++;

            clock.AdvanceDays(14);
            Assert.AreEqual(14, daily);
            Assert.AreEqual(0, biWeekly);
            Assert.AreEqual(0, monthly);
            Assert.AreEqual(0, seasonal);

            clock.AdvanceDays(1); // Total 15 days
            Assert.AreEqual(15, daily);
            Assert.AreEqual(1, biWeekly);
            Assert.AreEqual(0, monthly);

            clock.AdvanceDays(15); // Total 30 days
            Assert.AreEqual(30, daily);
            Assert.AreEqual(2, biWeekly);
            Assert.AreEqual(1, monthly);
            Assert.AreEqual(0, seasonal);

            clock.AdvanceDays(60); // Total 90 days
            Assert.AreEqual(90, daily);
            Assert.AreEqual(6, biWeekly);
            Assert.AreEqual(3, monthly);
            Assert.AreEqual(1, seasonal);
            Assert.AreEqual(Season.Summer, lastSeason);
            Assert.AreEqual(Season.Summer, clock.CurrentSeason);
            Assert.AreEqual(0, yearly);
        }

        [Test]
        public void FullYear365Days_FiresAllCadencesAndRollsOverToYear2Day1()
        {
            var clock = new GameClock();
            int daily = 0;
            int biWeekly = 0;
            int monthly = 0;
            int seasonal = 0;
            int yearCompletedCount = 0;
            int completedYearValue = 0;

            clock.OnDayAdvanced += _ => daily++;
            clock.OnBiWeeklyTick += _ => biWeekly++;
            clock.OnMonthlyTick += _ => monthly++;
            clock.OnSeasonalTick += (_, _) => seasonal++;
            clock.OnYearCompleted += y =>
            {
                yearCompletedCount++;
                completedYearValue = y;
            };

            clock.AdvanceDays(365);

            Assert.AreEqual(365, daily);
            Assert.AreEqual(24, biWeekly);
            Assert.AreEqual(12, monthly);
            Assert.AreEqual(4, seasonal);
            Assert.AreEqual(1, yearCompletedCount);
            Assert.AreEqual(1, completedYearValue);
            Assert.AreEqual(2, clock.Year);
            Assert.AreEqual(1, clock.DayOfYear);
            Assert.AreEqual(366, clock.CurrentDay);
            Assert.AreEqual(Season.Spring, clock.CurrentSeason);
        }

        [Test]
        public void AutoPauseDuringDayEvent_HaltsFurtherTicksInSameUpdate()
        {
            var clock = new GameClock(GameSpeed.Speed5x);
            int daysFired = 0;

            clock.OnDayAdvanced += day =>
            {
                daysFired++;
                if (day == 4)
                {
                    clock.Pause();
                }
            };

            clock.Update(1.5); // Would otherwise advance 10 days

            Assert.IsTrue(clock.IsPaused);
            Assert.AreEqual(3, daysFired);
            Assert.AreEqual(4, clock.CurrentDay);
        }

        [Test]
        public void TogglePauseAndResume_RestorePreviousActiveSpeed()
        {
            var clock = new GameClock(GameSpeed.Speed3x);

            clock.TogglePause();
            Assert.IsTrue(clock.IsPaused);
            Assert.AreEqual(GameSpeed.Paused, clock.CurrentSpeed);

            clock.TogglePause();
            Assert.IsFalse(clock.IsPaused);
            Assert.AreEqual(GameSpeed.Speed3x, clock.CurrentSpeed);

            clock.Pause();
            clock.Resume();
            Assert.AreEqual(GameSpeed.Speed3x, clock.CurrentSpeed);
        }
    }
}
