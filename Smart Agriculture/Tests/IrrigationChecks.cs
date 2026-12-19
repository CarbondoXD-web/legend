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

    private static void CheckWeather()
    {
        var soil = new RootZone();
        var dry = FieldWeather.FromPreset(WeatherPreset.ExtremeDrought);
        var rain = FieldWeather.FromPreset(WeatherPreset.LightRain);
        var storm = FieldWeather.FromPreset(WeatherPreset.Storm);
        var wind = new FieldWeather(25, 0.3, 9, 0, 5);
        Equal(14, FieldWeather.Blend(dry, storm, 0.5).RainMmPerHour);
        Equal(0, FieldWeather.Blend(dry, storm, 0).RainMmPerHour);
        Equal(28, FieldWeather.Blend(dry, storm, 1).RainMmPerHour);
        Equal(22.5, soil.Advance(22.5, storm, 0).moisturePercent);
        Equal(12, soil.Advance(12, dry, 86400).moisturePercent);
        Equal(21.48, soil.Advance(22.5, dry, 86400).moisturePercent);
        Equal(15 * 24 / 10.2, soil.HoursUntilTrigger(22.5, dry).Value);
        Equal(0, soil.HoursUntilTrigger(19.4, dry).Value);
        if (soil.HoursUntilTrigger(22.5, rain).HasValue)
            throw new Exception("A wetting plot should not have a drying deadline.");

        double afterDrought = soil.Advance(22.5, dry, 72 * 3600).moisturePercent;
        double daily = 22.5;
        for (int day = 0; day < 3; day++)
            daily = soil.Advance(daily, dry, 86400).moisturePercent;
        Equal(daily, afterDrought);
        if (soil.Condition(22.5) != CropCondition.Adequate ||
            soil.Condition(20.2) != CropCondition.WaterDeficit ||
            soil.Condition(afterDrought) != CropCondition.Drought)
            throw new Exception("Unexpected maize condition.");

        var wet = soil.Advance(31.9, storm, 3600);
        Equal(28, wet.rainMm);
        Equal(16, wet.runoffMm);
        Equal(0.05, wet.evapMm);
        Equal(10.95, wet.drainageMm);
        Equal(32, wet.moisturePercent);
        var random = new Random(170);
        foreach (WeatherPreset preset in Enum.GetValues(typeof(WeatherPreset)))
        {
            var weather = FieldWeather.FromPreset(preset);
            for (int i = 0; i < 200; i++)
            {
                double initial = 12 + 20 * random.NextDouble();
                double volume = weather.HoldSprinklers ? 0 : 20 * random.NextDouble();
                double duration = 72 * 3600 * random.NextDouble();
                var step = soil.Advance(initial, weather, duration, volume);
                if (step.moisturePercent < 12 || step.moisturePercent > 32)
                    throw new Exception($"Moisture outside root-zone bounds: {preset}, {i}.");
                Equal(initial * 10 + step.rainMm + volume * soil.MmPerM3,
                    step.moisturePercent * 10 + step.evapMm + step.runoffMm + step.drainageMm);
            }
        }

        var observation = new FieldObservation(22, DateTimeOffset.UtcNow);
        if (observation.TryRecordScan(true, storm) || observation.Hotspot.HasValue ||
            !observation.TryRecordScan(true, dry) || observation.TryRecordScan(false, wind) ||
            !observation.NeedsReview)
            throw new Exception("Weather hold changed the survey evidence.");

        Equal(0, PumpMath.Measure(12, 24, 24, 3600, 900, storm).seconds);
        Equal(0, PumpMath.Measure(12, 24, 24, 3600, 900, wind).volumeM3);
        Equal(6, PumpMath.Measure(12, 24, 24, 3600, 900, dry).volumeM3);
        var watered = soil.Advance(19.4, dry, 900, 6);
        Equal(6, watered.irrigationMm);
        var afterRain = soil.Advance(watered.moisturePercent, storm, 3600);
        Equal(0, soil.RemainingM3(afterRain.moisturePercent));
    }

    private static void CheckBudgets()
    {
        double[] needs = { 8, 12, 16, 0 };
        foreach (AllocationStrategy policy in Enum.GetValues(typeof(AllocationStrategy)))
        {
            for (int units = 0; units <= 160; units++)
            {
                double budget = units / 4.0;
                var plan = WaterAllocation.Allocate(needs, budget, policy);
                double total = 0;
                for (int i = 0; i < plan.Length; i++)
                {
                    if (plan[i] < 0 || plan[i] > needs[i])
                        throw new Exception($"Invalid share for plot {i}, {policy}, {budget} m3.");
                    total += plan[i];
                }
                Equal(Math.Min(budget, 36), total);
            }
        }
    }

    public static void Main()
    {
        CheckSurvey();
        CheckWeather();
        CheckBudgets();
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
        CheckPlan(new[] { 2.0, 2.0 }, 1.5, AllocationStrategy.PrecisionBalanced, 1.25, 0.75, 0.75);
        CheckPlan(reviewed, 24, AllocationStrategy.PrecisionBalanced, 4, 4, 8, 12, 0);
        CheckPlan(reviewed, 40, AllocationStrategy.PrecisionBalanced, 0, 8, 12, 16, 0);
        CheckPlan(reviewed, 0, AllocationStrategy.PrecisionBalanced, 16, 0, 0, 0, 0);
        Equal(1800, PumpMath.DurationSeconds(12, 24));
        Equal(1200, PumpMath.DurationSeconds(8, 24));
        Equal(600, PumpMath.DurationSeconds(4, 24));
        CheckMeter();
        Console.WriteLine("Irrigation checks passed.");
    }
}
