using System;

namespace Jingchu.Irrigation
{
    /// <summary>Uniform soil layer. Defaults are the team's maize demonstration parameters.</summary>
    public sealed class RootZone
    {
        public double TriggerPercent { get; }
        public double MmPerM3 { get; }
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

            // FAO-56, chapter 8, equations 82–83. One percentage point is 0.01 m³/m³.
            TriggerPercent = capacityPercent - depletionFraction * (capacityPercent - wiltingPercent);
            mmPerPercent = 10 * depthM;
            MmPerM3 = 1000 * efficiency / areaM2;
        }

        public double DeficitMm(double moisturePercent)
        {
            if (!(moisturePercent >= 0 && moisturePercent <= 100))
                throw new ArgumentOutOfRangeException(nameof(moisturePercent));

            return Math.Max(0, TriggerPercent - moisturePercent) * mmPerPercent;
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

        private static void CheckVolume(double volumeM3)
        {
            if (!(volumeM3 >= 0 && volumeM3 < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(volumeM3));
        }
    }
}
