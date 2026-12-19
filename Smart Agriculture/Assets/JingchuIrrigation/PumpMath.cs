using System;

namespace Jingchu.Irrigation
{
    /// <summary>Single-outlet calculations. All times refer to simulated pumping seconds.</summary>
    public static class PumpMath
    {
        public static double BudgetM3(double tankM3, double flowM3PerHour, double remainingSeconds)
        {
            CheckNonNegative(tankM3, nameof(tankM3));
            CheckNonNegative(flowM3PerHour, nameof(flowM3PerHour));
            CheckNonNegative(remainingSeconds, nameof(remainingSeconds));
            return Math.Min(tankM3, flowM3PerHour * (remainingSeconds / 3600));
        }

        public static double DurationSeconds(double volumeM3, double flowM3PerHour)
        {
            CheckNonNegative(volumeM3, nameof(volumeM3));
            CheckNonNegative(flowM3PerHour, nameof(flowM3PerHour));
            if (volumeM3 == 0)
                return 0;
            if (flowM3PerHour == 0)
                throw new ArgumentOutOfRangeException(nameof(flowM3PerHour), "Positive flow required.");

            return 3600 * (volumeM3 / flowM3PerHour);
        }

        // Rain or wind can suspend sprinkling while the field weather clock keeps advancing.
        public static (double volumeM3, double seconds) Measure(double outletRemainingM3,
            double tankM3, double flowM3PerHour, double remainingSeconds, double elapsedSeconds,
            FieldWeather weather)
        {
            CheckNonNegative(elapsedSeconds, nameof(elapsedSeconds));
            return Measure(outletRemainingM3, tankM3, flowM3PerHour, remainingSeconds,
                weather.HoldSprinklers ? 0 : elapsedSeconds);
        }

        // Return only the actual volume for this outlet, and time consumed before a limit was hit.
        public static (double volumeM3, double seconds) Measure(double outletRemainingM3,
            double tankM3, double flowM3PerHour, double remainingSeconds, double elapsedSeconds)
        {
            CheckNonNegative(outletRemainingM3, nameof(outletRemainingM3));
            CheckNonNegative(elapsedSeconds, nameof(elapsedSeconds));
            double budget = BudgetM3(tankM3, flowM3PerHour, remainingSeconds);
            double offered = flowM3PerHour * (elapsedSeconds / 3600);
            double delivered = Math.Min(outletRemainingM3, Math.Min(offered, budget));
            return (delivered, DurationSeconds(delivered, flowM3PerHour));
        }

        private static void CheckNonNegative(double value, string parameter)
        {
            if (!(value >= 0 && value < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(parameter);
        }
    }
}
