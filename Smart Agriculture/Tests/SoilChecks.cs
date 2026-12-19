using System;
using Jingchu.Soil;

// Standalone checks. Reference UnityEngine.CoreModule for the Color value type.
public static class SoilChecks
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    public static void Run()
    {
        var last = SoilTint.At(10);
        for (int i = 1; i <= 220; i++)
        {
            var next = SoilTint.At(10 + i / 10f);
            Check(next.r < last.r && next.g < last.g && next.b < last.b, "Wet soil must darken");
            last = next;
        }
        Check(SoilTint.At(0) == SoilTint.At(10) && SoilTint.At(100) == SoilTint.At(32), "Color limits");
        Check(SoilTint.At(12) != SoilTint.At(15) && SoilTint.At(28) != SoilTint.At(31), "Six-field contrast");
        Check(!SoilTint.HasWaterReading(float.NaN) && !SoilTint.HasWaterReading(-1)
            && !SoilTint.HasWaterReading(101), "Invalid moisture");
        Check(SoilTint.At(float.NaN) != SoilTint.At(0), "Unknown must not resemble zero");
        var top = new UnityEngine.Color32(186, 117, 69, 255);
        var subsoil = new UnityEngine.Color32(113, 63, 50, 255);
        foreach (float percent in new float[] {12, 15, 19, 23, 28, 31})
            Check(SoilTint.Layer(top, percent).r > SoilTint.Layer(subsoil, percent).r, "Layer contrast");
        Check(SoilTint.Layer(top, 12).r > SoilTint.Layer(top, 30).r, "Irrigation darkens a layer");

        var missing = default(SaltSample);
        Check(!missing.HasReference && !missing.NeedsReview && !missing.EcDsPerM.HasValue, "Unsampled");
        var pending = new SaltSample("08:30", null, 0, 0.5f, 2f);
        Check(pending.TotalGPerKg == 0 && !pending.EcDsPerM.HasValue && !pending.NeedsReview, "Measured zero");
        var high = new SaltSample("08:45", 2.8f, null, 0.5f, 2f);
        Check(high.NeedsReview && !high.TotalGPerKg.HasValue, "EC does not determine salt mass");
        Check(!new SaltSample("09:00", 2f, 1f, 0.5f, 2f).NeedsReview, "Inclusive upper limit");
        Check(new SaltSample("09:00", 0.1f, 1f, 0.5f, 2f).NeedsReview, "Below reference range");
        var invalid = new SaltSample("09:00", float.NaN, -1, 2, 1);
        Check(!invalid.EcDsPerM.HasValue && !invalid.TotalGPerKg.HasValue && !invalid.HasReference, "Invalid sample");
        Console.WriteLine("PASS: soil palette, unknown readings, independent salt samples and EC reference");
    }
}
