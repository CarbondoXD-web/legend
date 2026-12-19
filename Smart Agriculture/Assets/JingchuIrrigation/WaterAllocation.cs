using System;
using System.Collections.Generic;

namespace Jingchu.Irrigation
{
    public enum AllocationStrategy
    {
        FixedOrder,
        DriestFirst,
        Balanced,
        PrecisionBalanced
    }

    public static class WaterAllocation
    {
        /// <summary>
        /// Returns additional m³ in input ID order. All plots must have the same area and
        /// efficiency so sorting by remaining m³ also sorts by remaining deficit in mm.
        /// </summary>
        public static double[] Allocate(IReadOnlyList<double> demandM3, double budgetM3,
            AllocationStrategy strategy)
        {
            if (demandM3 == null)
                throw new ArgumentNullException(nameof(demandM3));
            if (!(budgetM3 >= 0 && budgetM3 < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(budgetM3));
            if (strategy < AllocationStrategy.FixedOrder || strategy > AllocationStrategy.PrecisionBalanced)
                throw new ArgumentOutOfRangeException(nameof(strategy));

            var remaining = new double[demandM3.Count];
            var allocated = new double[demandM3.Count];
            for (int i = 0; i < demandM3.Count; i++)
            {
                if (!(demandM3[i] >= 0 && demandM3[i] < double.PositiveInfinity))
                    throw new ArgumentOutOfRangeException(nameof(demandM3));

                // Suppress conversion noise in the original three planning modes.
                remaining[i] = strategy == AllocationStrategy.PrecisionBalanced
                    ? demandM3[i] : Math.Round(demandM3[i], 9);
            }

            if (strategy == AllocationStrategy.PrecisionBalanced)
            {
                double level = ResidualLevel(remaining, budgetM3);
                int last = demandM3.Count - 1;
                while (last >= 0 && demandM3[last] <= level)
                    last--;

                double used = 0;
                for (int i = 0; i <= last; i++)
                {
                    // Let the final active plot absorb division roundoff, capped at its demand.
                    double share = i == last ? demandM3[i] : Math.Max(0, demandM3[i] - level);
                    allocated[i] = Math.Min(share, Math.Max(0, budgetM3 - used));
                    used += allocated[i];
                }
                return allocated;
            }

            // Only the planning step is quantized. Each outlet gets one combined volume.
            while (budgetM3 > 0)
            {
                int next = NextPlot(remaining, strategy);
                if (next < 0)
                    break;

                double amount = Math.Min(remaining[next], budgetM3);
                if (strategy == AllocationStrategy.Balanced)
                    amount = Math.Min(amount, 1);

                allocated[next] += amount;
                remaining[next] -= amount;
                budgetM3 -= amount;
            }

            return allocated;
        }

        // Lower the largest deficits together until the next plot joins them or the budget runs out.
        private static double ResidualLevel(double[] sorted, double budget)
        {
            Array.Sort(sorted);
            for (int i = sorted.Length - 1; i >= 0; i--)
            {
                int count = sorted.Length - i;
                double next = i == 0 ? 0 : sorted[i - 1];
                double cost = (sorted[i] - next) * count;
                if (budget < cost)
                    return sorted[i] - budget / count;
                budget -= cost;
            }
            return 0;
        }

        private static int NextPlot(double[] remaining, AllocationStrategy strategy)
        {
            int next = -1;
            for (int i = 0; i < remaining.Length; i++)
            {
                if (remaining[i] <= 0)
                    continue;
                if (strategy == AllocationStrategy.FixedOrder)
                    return i;

                // Strict comparison keeps the lower plot ID on a tie.
                if (next < 0 || remaining[i] > remaining[next] + 1e-9)
                    next = i;
            }
            return next;
        }
    }
}
