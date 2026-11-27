using System;

namespace MerchantsOfTyre.Sim.Time
{
    public enum GameSpeed
    {
        Paused = 0,
        Speed1x = 1,
        Speed2x = 2,
        Speed3x = 3,
        Speed5x = 5
    }

    public enum Season
    {
        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3
    }

    /// <summary>
    /// Real-Time-with-Pause (RTwP) simulation clock driving daily, bi-weekly, monthly, seasonal, and annual ticks.
    /// </summary>
    public sealed class GameClock
    {
        public const int DaysPerBiWeek = 15;
        public const int DaysPerMonth = 30;
        public const int DaysPerSeason = 90;
        public const int DaysPerYear = 365;

        public const double SecondsPerDay1x = 2.0;
        public const double SecondsPerDay2x = 1.0;
        public const double SecondsPerDay3x = 0.5;
        public const double SecondsPerDay5x = 0.15;

        private const double Epsilon = 1e-9;

        private double _dayAccumulatorSeconds;
        private GameSpeed _lastActiveSpeed = GameSpeed.Speed1x;

        public GameClock(GameSpeed initialSpeed = GameSpeed.Paused)
        {
            if (initialSpeed != GameSpeed.Paused)
            {
                _lastActiveSpeed = initialSpeed;
            }

            CurrentSpeed = initialSpeed;
        }

        public int DaysElapsed { get; private set; }
        public int CurrentDay => 1 + DaysElapsed;
        public int Year => (DaysElapsed / DaysPerYear) + 1;
        public int DayOfYear => (DaysElapsed % DaysPerYear) + 1;
        public Season CurrentSeason => (Season)((DaysElapsed / DaysPerSeason) % 4);
        public GameSpeed CurrentSpeed { get; private set; }
        public bool IsPaused => CurrentSpeed == GameSpeed.Paused;

        public double DayProgressNormalized
        {
            get
            {
                if (IsPaused)
                {
                    return 0.0;
                }

                double secondsPerDay = GetSecondsPerDay(CurrentSpeed);
                if (secondsPerDay <= 0.0)
                {
                    return 0.0;
                }

                double normalized = _dayAccumulatorSeconds / secondsPerDay;
                if (normalized < 0.0)
                {
                    return 0.0;
                }

                return normalized > 1.0 ? 1.0 : normalized;
            }
        }

        public event Action<int> OnDayAdvanced;
        public event Action<int> OnBiWeeklyTick;
        public event Action<int> OnMonthlyTick;
        public event Action<int, Season> OnSeasonalTick;
        public event Action<int> OnYearCompleted;
        public event Action<GameSpeed> OnSpeedChanged;

        public static double GetSecondsPerDay(GameSpeed speed)
        {
            switch (speed)
            {
                case GameSpeed.Paused:
                    return 0.0;
                case GameSpeed.Speed1x:
                    return SecondsPerDay1x;
                case GameSpeed.Speed2x:
                    return SecondsPerDay2x;
                case GameSpeed.Speed3x:
                    return SecondsPerDay3x;
                case GameSpeed.Speed5x:
                    return SecondsPerDay5x;
                default:
                    throw new ArgumentOutOfRangeException(nameof(speed), speed, "Unsupported game speed.");
            }
        }

        public void SetSpeed(GameSpeed speed)
        {
            // Validate speed enum even if unchanged.
            GetSecondsPerDay(speed);

            if (speed != GameSpeed.Paused)
            {
                _lastActiveSpeed = speed;
            }

            if (CurrentSpeed == speed)
            {
                return;
            }

            CurrentSpeed = speed;
            OnSpeedChanged?.Invoke(CurrentSpeed);
        }

        public void Pause()
        {
            SetSpeed(GameSpeed.Paused);
        }

        public void Resume()
        {
            if (IsPaused)
            {
                SetSpeed(_lastActiveSpeed);
            }
        }

        public void TogglePause()
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        /// <summary>
        /// Advances real-time accumulation and triggers simulation ticks as days elapse.
        /// Stops immediately if a subscriber calls Pause() during a tick event.
        /// </summary>
        public void Update(double deltaSeconds)
        {
            if (deltaSeconds < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds), deltaSeconds, "Delta seconds cannot be negative.");
            }

            if (IsPaused || deltaSeconds == 0.0)
            {
                return;
            }

            _dayAccumulatorSeconds += deltaSeconds;

            while (!IsPaused)
            {
                double secondsPerDay = GetSecondsPerDay(CurrentSpeed);
                if (secondsPerDay <= 0.0 || _dayAccumulatorSeconds + Epsilon < secondsPerDay)
                {
                    break;
                }

                _dayAccumulatorSeconds -= secondsPerDay;
                if (_dayAccumulatorSeconds < 0.0)
                {
                    _dayAccumulatorSeconds = 0.0;
                }

                AdvanceSingleDay();
            }
        }

        /// <summary>
        /// Deterministically advances a fixed number of days for headless or soak testing.
        /// </summary>
        public void AdvanceDays(int days)
        {
            if (days < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(days), days, "Days to advance cannot be negative.");
            }

            for (int i = 0; i < days; i++)
            {
                AdvanceSingleDay();
            }
        }

        private void AdvanceSingleDay()
        {
            DaysElapsed++;
            int day = CurrentDay;

            OnDayAdvanced?.Invoke(day);

            if (DaysElapsed % DaysPerBiWeek == 0)
            {
                OnBiWeeklyTick?.Invoke(day);
            }

            if (DaysElapsed % DaysPerMonth == 0)
            {
                OnMonthlyTick?.Invoke(day);
            }

            if (DaysElapsed % DaysPerSeason == 0)
            {
                OnSeasonalTick?.Invoke(day, CurrentSeason);
            }

            if (DaysElapsed % DaysPerYear == 0)
            {
                int completedYear = DaysElapsed / DaysPerYear;
                OnYearCompleted?.Invoke(completedYear);
            }
        }
    }
}
