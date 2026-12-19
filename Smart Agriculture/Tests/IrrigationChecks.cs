using System;
using Jingchu.Irrigation;

// Standalone formula checks. This file stays outside Assets and is not part of the player.
internal static class IrrigationChecks
{
    private static void Equal(double expected, double actual)
    {
        if (!(Math.Abs(actual - expected) < 1e-8))
            throw new Exception($"Expected {expected}, got {actual}.");
    }

    private static void CheckPlan(double[] needs, double budget, AllocationStrategy strategy,
        double expectedWorstMm, params double[] expected)
    {
        var input = (double[])needs.Clone();
        double[] result = WaterAllocation.Allocate(input, budget, strategy);
        if (result.Length != expected.Length)
            throw new Exception("Incorrect number of plots.");

        double worst = 0;
        double total = 0;
        for (int i = 0; i < result.Length; i++)
        {
            Equal(needs[i], input[i]);
            Equal(expected[i], result[i]);
            total += result[i];
            // One m³ offsets one mm for these equal 800 m² plots at 80% efficiency.
            worst = Math.Max(worst, needs[i] - result[i]);
        }
        Equal(expectedWorstMm, worst);
        if (total > budget + 1e-8)
            throw new Exception("Budget exceeded.");
        Console.WriteLine($"{strategy} [{string.Join(", ", result)}] {total:F2} m3, max {worst:F2} mm");
    }

    private static void CheckSurvey()
    {
        Equal(0, SurveyGeometry.SerpentineIndex(0, 0, 2));
        Equal(1, SurveyGeometry.SerpentineIndex(0, 1, 2));
        Equal(2, SurveyGeometry.SerpentineIndex(1, 1, 2));
        Equal(3, SurveyGeometry.SerpentineIndex(1, 0, 2));
        if (!SurveyGeometry.CoversPoint((-8, 0), (8, 0), (0, 1), 1) ||
            !SurveyGeometry.CoversPoint((0, 0), (0, 0), (0, 0), 1) ||
            SurveyGeometry.CoversPoint((-8, 0), (8, 0), (10, 0), 1) ||
            SurveyGeometry.CoversPoint((-8, 0), (8, 0), (0, 1.1), 1))
            throw new Exception("Incorrect sweep, hover or endpoint coverage.");

        var time = DateTimeOffset.UtcNow;
        var c = new FieldObservation(22, time);
        var d = new FieldObservation(22.5, time);
        if (c.Hotspot.HasValue || c.NeedsReview)
            throw new Exception("Unscanned plot marked as scanned.");

        c.RecordScan(true);
        d.RecordScan(true);
        if (!c.NeedsReview || !d.NeedsReview)
            throw new Exception("Hotspot did not request ground verification.");
        Equal(22, c.AdoptedPercent);
        c.Retest(time.AddMinutes(1), 19.2, 19.4, 19.6);
        d.Retest(time.AddMinutes(2), 22.4, 22.6);
        if (c.NeedsReview || d.NeedsReview || c.ProbeTime != time || c.RetestTime != time.AddMinutes(1))
            throw new Exception("Incorrect review status or sample time.");

        Equal(22, c.ProbePercent);
        Equal(19.4, c.AdoptedPercent);
        Equal(22.5, d.AdoptedPercent);
        try
        {
            c.Retest(time.AddMinutes(3), 19, double.NaN);
            throw new Exception("Invalid sample accepted.");
        }
        catch (ArgumentOutOfRangeException)
        {
            Equal(19.4, c.AdoptedPercent);
        }
        var manual = new FieldObservation(21, time);
        manual.Retest(time, 20, 20.4);
        Equal(20.2, manual.AdoptedPercent);
    }

    private static void CheckMeter()
    {
        var first = PumpMath.Measure(12, 24, 24, 3600, 900);
        Equal(6, first.volumeM3);
        Equal(900, first.seconds);
        var paused = PumpMath.Measure(6, 18, 24, 2700, 0);
        Equal(0, paused.volumeM3);
        Equal(0, paused.seconds);

        var soil = new RootZone();
        Equal(20, soil.EstimatePercent(19.4, first.volumeM3));
        double remainingC = soil.RemainingM3(19.4, first.volumeM3);
        double remainingBudget = PumpMath.BudgetM3(24 - first.volumeM3, 24, 3600 - first.seconds);
        CheckPlan(new[] { 8, 12, remainingC, 0 }, remainingBudget, AllocationStrategy.Balanced,
            4, 4, 8, 6, 0);

        // A long frame must not overrun the valve target, tank or time window.
        var tail = PumpMath.Measure(0.25, 8, 24, 1000, 60);
        Equal(0.25, tail.volumeM3);
        Equal(37.5, tail.seconds);
        Equal(1, PumpMath.Measure(6, 1, 24, 3600, 1800).volumeM3);
        Equal(2, PumpMath.Measure(6, 20, 24, 300, 1800).volumeM3);
        Equal(0, PumpMath.Measure(6, 20, 0, 300, 1800).volumeM3);
    }

    public static void Main()
    {
        CheckSurvey();
        var soil = new RootZone();
        Equal(21, soil.TriggerPercent);
        Equal(1, soil.MmPerM3);
        Equal(8, soil.DeficitMm(20.2));
        Equal(0, soil.DeficitMm(22.5));
        Equal(16, new RootZone(areaM2: 1600).RemainingM3(20.2));
        Equal(0, soil.RemainingM3(19.4, 16));
        double[] before = { soil.RemainingM3(20.2), soil.RemainingM3(19.8),
            soil.RemainingM3(22), soil.RemainingM3(22.5) };
        CheckPlan(before, 24, AllocationStrategy.Balanced, 0, 8, 12, 0, 0);
        double[] reviewed = { before[0], before[1], soil.RemainingM3(19.4), before[3] };
        double budget = PumpMath.BudgetM3(24, 24, 3600);
        CheckPlan(reviewed, budget, AllocationStrategy.FixedOrder, 12, 8, 12, 4, 0);
        CheckPlan(reviewed, budget, AllocationStrategy.DriestFirst, 8, 0, 8, 16, 0);
        CheckPlan(reviewed, budget, AllocationStrategy.Balanced, 4, 4, 8, 12, 0);
        CheckPlan(reviewed, PumpMath.BudgetM3(24, 12, 3600), AllocationStrategy.Balanced,
            8, 0, 4, 8, 0);
        CheckPlan(reviewed, 0, AllocationStrategy.Balanced, 16, 0, 0, 0, 0);
        CheckPlan(new[] { 2.0, 2.0 }, 1.5, AllocationStrategy.Balanced, 1.5, 1, 0.5);
        Equal(1800, PumpMath.DurationSeconds(12, 24));
        Equal(1200, PumpMath.DurationSeconds(8, 24));
        Equal(600, PumpMath.DurationSeconds(4, 24));
        CheckMeter();
        Console.WriteLine("Irrigation checks passed.");
    }
}
