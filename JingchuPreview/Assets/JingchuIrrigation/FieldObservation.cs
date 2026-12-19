using System;

namespace Jingchu.Irrigation
{
    /// <summary>One plot, one pre-irrigation survey. Moisture values are percentages (e.g. 20.2).</summary>
    public sealed class FieldObservation
    {
        public double ProbePercent { get; }
        public DateTimeOffset ProbeTime { get; }
        public bool? Hotspot { get; private set; }
        public double? RetestPercent { get; private set; }
        public DateTimeOffset? RetestTime { get; private set; }

        public bool NeedsReview => Hotspot == true && !RetestPercent.HasValue;
        public double AdoptedPercent => RetestPercent ?? ProbePercent;

        public FieldObservation(double probePercent, DateTimeOffset probeTime)
        {
            CheckPercent(probePercent);
            ProbePercent = probePercent;
            ProbeTime = probeTime;
        }

        // A thermal observation flags a location. Only ground samples can change moisture.
        public void RecordScan(bool hotspot)
        {
            Hotspot = hotspot;
        }

        // A cancelled flight provides no evidence. Preserve any earlier observation.
        public bool TryRecordScan(bool hotspot, FieldWeather weather)
        {
            if (weather.HoldSurvey)
                return false;

            RecordScan(hotspot);
            return true;
        }

        public void Retest(DateTimeOffset sampledAt, params double[] samplesPercent)
        {
            if (samplesPercent == null || samplesPercent.Length == 0)
                throw new ArgumentException("Provide at least one ground sample.", nameof(samplesPercent));
            if (sampledAt < (RetestTime ?? ProbeTime))
                throw new ArgumentOutOfRangeException(nameof(sampledAt));

            double sum = 0;
            foreach (double sample in samplesPercent)
            {
                CheckPercent(sample);
                sum += sample;
            }

            RetestPercent = sum / samplesPercent.Length;
            RetestTime = sampledAt;
        }

        private static void CheckPercent(double percent)
        {
            if (!(percent >= 0 && percent <= 100))
                throw new ArgumentOutOfRangeException(nameof(percent));
        }
    }
}
