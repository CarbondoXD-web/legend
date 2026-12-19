namespace Jingchu.Soil
{
    // Independent sample values. An absent result is different from a measured zero.
    public readonly struct SaltSample
    {
        public readonly float? EcDsPerM, TotalGPerKg;
        public readonly float? ReferenceLow, ReferenceHigh;
        public readonly string SampleTime;

        public SaltSample(string sampleTime, float? ecDsPerM, float? totalGPerKg,
            float? referenceLow = null, float? referenceHigh = null)
        {
            SampleTime = sampleTime;
            EcDsPerM = Valid(ecDsPerM);
            TotalGPerKg = Valid(totalGPerKg);
            ReferenceLow = Valid(referenceLow);
            ReferenceHigh = Valid(referenceHigh);
        }

        static float? Valid(float? value) => value >= 0 && value < float.PositiveInfinity ? value : null;

        public bool HasReference => ReferenceLow < ReferenceHigh;
        public bool NeedsReview => HasReference && (EcDsPerM < ReferenceLow || EcDsPerM > ReferenceHigh);
    }
}
