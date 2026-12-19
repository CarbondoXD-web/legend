using UnityEngine;

namespace Jingchu.Soil
{
    public static class SoilTint
    {
        // One root-zone average, shared by the plan view and the soil material.
        // The visual scale saturates outside the demonstration range.
        static readonly Color dry = new Color32(244, 195, 116, 255);
        static readonly Color middle = new Color32(179, 104, 55, 255);
        static readonly Color wet = new Color32(73, 48, 42, 255);

        public static bool HasWaterReading(float percent) => percent >= 0 && percent <= 100;

        public static Color At(float percent)
        {
            if (!HasWaterReading(percent)) return new Color32(144, 145, 129, 255);
            return percent < 21 ? Color.Lerp(dry, middle, (percent - 10) / 11)
                                : Color.Lerp(middle, wet, (percent - 21) / 11);
        }

        // Retain the light/dark contrast between strata. Always start from the authored color.
        public static Color Layer(Color original, float percent) =>
            HasWaterReading(percent) ? Color.Lerp(original, At(percent), .65f) : At(percent);

        // The preview has one material per soil renderer. Leave shared assets untouched.
        public static void Apply(Renderer soil, float percent, MaterialPropertyBlock properties)
        {
            Color original = soil.sharedMaterial.GetColor("_BaseColor");
            soil.GetPropertyBlock(properties);
            properties.SetColor("_BaseColor", Layer(original, percent));
            soil.SetPropertyBlock(properties);
        }
    }
}
