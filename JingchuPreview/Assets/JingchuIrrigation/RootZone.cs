using System;

namespace Jingchu.Irrigation
{
    public enum CropCondition
    {
        Adequate,
        WaterDeficit,
        Drought
    }

    /// <summary>Uniform soil layer. Defaults are the team's maize demonstration parameters.</summary>
    public sealed class RootZone
    {
        public double TriggerPercent { get; }
        public double MmPerM3 { get; }
        private readonly double capacityPercent;
        private readonly double wiltingPercent;
        private readonly double mmPerPercent;

        public RootZone(double areaM2 = 800, double depthM = 1, double efficiency = 0.8,
            double capacityPercent = 32, double wiltingPercent = 12, double depletionFraction = 0.55)
        {
            if (!(areaM2 > 0 && areaM2 < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(areaM2));
            if (!(depthM > 0 && depthM < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(depthM));
            if (!(efficiency > 0 && efficiency <= 1))
                throw new ArgumentOutOfRangeException(nameof(efficiency));
            if (!(wiltingPercent >= 0 && wiltingPercent < capacityPercent && capacityPercent <= 100))
                throw new ArgumentException("Require 0 <= wilting point < field capacity <= 100.");
            if (!(depletionFraction >= 0 && depletionFraction <= 1))
                throw new ArgumentOutOfRangeException(nameof(depletionFraction));

            this.capacityPercent = capacityPercent;
            this.wiltingPercent = wiltingPercent;
            // FAO-56, chapter 8, equations 82–83. One percentage point is 0.01 m³/m³.
            TriggerPercent = capacityPercent - depletionFraction * (capacityPercent - wiltingPercent);
            mmPerPercent = 10 * depthM;
            MmPerM3 = 1000 * efficiency / areaM2;
        }

        public double DeficitMm(double moisturePercent)
        {
            CheckPercent(moisturePercent);
            return Math.Max(0, TriggerPercent - moisturePercent) * mmPerPercent;
        }

        // FAO-56 Eq. 84 expressed in terms of volumetric water content.
        public double StressCoefficient(double moisturePercent)
        {
            CheckPercent(moisturePercent);
            if (moisturePercent <= wiltingPercent)
                return 0;
            if (moisturePercent >= TriggerPercent)
                return 1;
            return (moisturePercent - wiltingPercent) / (TriggerPercent - wiltingPercent);
        }

        public CropCondition Condition(double moisturePercent)
        {
            // The 0.85 split selects a visual variant for this demonstration.
            double stress = StressCoefficient(moisturePercent);
            if (stress <= 0.85)
                return CropCondition.Drought;
            return stress < 1 ? CropCondition.WaterDeficit : CropCondition.Adequate;
        }

        // Above the trigger Ks = 1. Estimate the crossing time under constant weather, with no pump.
        public double? HoursUntilTrigger(double moisturePercent, FieldWeather weather,
            double cropCoefficient = 1.2, double rainIntakeMmPerHour = 12)
        {
            CheckPercent(moisturePercent);
            var rates = HourlyRates(weather, cropCoefficient, rainIntakeMmPerHour);
            double bufferMm = (Math.Min(moisturePercent, capacityPercent) - TriggerPercent) * mmPerPercent;
            if (bufferMm <= 0)
                return 0;

            double lossRate = rates.potentialEt - rates.infiltration;
            if (lossRate <= 0)
                return null;
            return bufferMm / lossRate;
        }

        private static (double potentialEt, double infiltration) HourlyRates(FieldWeather weather,
            double cropCoefficient, double rainIntakeMmPerHour)
        {
            if (!(cropCoefficient >= 0 && cropCoefficient < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(cropCoefficient));
            if (!(rainIntakeMmPerHour >= 0 && rainIntakeMmPerHour < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(rainIntakeMmPerHour));
            return (weather.ReferenceEtMmPerDay * cropCoefficient / 24,
                Math.Min(weather.RainMmPerHour, rainIntakeMmPerHour));
        }

        /// <summary>
        /// Forecast one interval of constant weather. Supply only the gross water actually
        /// metered during this interval. No probe or pump state is mutated.
        /// </summary>
        public (double moisturePercent, double rainMm, double irrigationMm, double evapMm,
            double runoffMm, double drainageMm) Advance(double startPercent, FieldWeather weather,
            double elapsedSeconds, double deliveredM3 = 0, double cropCoefficient = 1.2,
            double rainIntakeMmPerHour = 12)
        {
            CheckPercent(startPercent);
            CheckVolume(deliveredM3);
            if (!(elapsedSeconds >= 0 && elapsedSeconds < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
            var rates = HourlyRates(weather, cropCoefficient, rainIntakeMmPerHour);
            if (elapsedSeconds == 0)
            {
                if (deliveredM3 > 0)
                    throw new ArgumentException("Water metered during a zero-length interval.", nameof(deliveredM3));
                return (startPercent, 0, 0, 0, 0, 0);
            }

            double hours = elapsedSeconds / 3600;
            double rain = hours * weather.RainMmPerHour;
            double infiltrated = hours * rates.infiltration;
            double irrigation = deliveredM3 * MmPerM3;

            // Re-evaluate water stress at least every 15 simulated minutes, even on a multi-day jump.
            int steps = Math.Max(1, checked((int)Math.Ceiling(hours * 4)));
            double inflow = (infiltrated + irrigation) / steps;
            double potentialEt = rates.potentialEt * hours / steps;
            double stored = startPercent * mmPerPercent;
            double capacity = capacityPercent * mmPerPercent;
            double wilting = wiltingPercent * mmPerPercent;
            double evap = 0;
            double drainage = 0;
            for (int i = 0; i < steps; i++)
            {
                double demand = potentialEt * StressCoefficient(stored / mmPerPercent);
                double loss = Math.Min(demand, Math.Max(0, stored + inflow - wilting));
                stored += inflow - loss;
                evap += loss;
                drainage += Math.Max(0, stored - capacity);
                stored = Math.Min(stored, capacity);
            }
            return (stored / mmPerPercent, rain, irrigation, evap, rain - infiltrated, drainage);
        }

        // The baseline is the adopted pre-irrigation reading, never a previously updated estimate.
        public double RemainingM3(double baselinePercent, double deliveredM3 = 0)
        {
            CheckVolume(deliveredM3);
            return Math.Max(0, DeficitMm(baselinePercent) / MmPerM3 - deliveredM3);
        }

        public double EstimatePercent(double baselinePercent, double deliveredM3)
        {
            CheckVolume(deliveredM3);
            double gainMm = Math.Min(DeficitMm(baselinePercent), deliveredM3 * MmPerM3);
            return baselinePercent + gainMm / mmPerPercent;
        }

        private static void CheckPercent(double moisturePercent)
        {
            if (!(moisturePercent >= 0 && moisturePercent <= 100))
                throw new ArgumentOutOfRangeException(nameof(moisturePercent));
        }

        private static void CheckVolume(double volumeM3)
        {
            if (!(volumeM3 >= 0 && volumeM3 < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(volumeM3));
        }
    }
}
