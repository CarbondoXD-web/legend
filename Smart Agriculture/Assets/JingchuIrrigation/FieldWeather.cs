using System;

namespace Jingchu.Irrigation
{
    public enum WeatherPreset
    {
        Clear,
        Overcast,
        Heatwave,
        ExtremeDrought,
        LightRain,
        Storm
    }

    /// <summary>Simulated conditions. Reference ET is an input, not inferred from temperature.</summary>
    public readonly struct FieldWeather
    {
        public double TemperatureC { get; }
        public double CloudCover { get; }
        public double WindMps { get; }
        public double RainMmPerHour { get; }
        public double ReferenceEtMmPerDay { get; }

        // Demonstration rules for the simulated drone and overhead sprinklers.
        public bool HoldSurvey => RainMmPerHour > 0 || WindMps >= 8;
        public bool HoldSprinklers => RainMmPerHour >= 1 || WindMps >= 8;

        public FieldWeather(double temperatureC, double cloudCover, double windMps,
            double rainMmPerHour, double referenceEtMmPerDay)
        {
            if (double.IsNaN(temperatureC) || double.IsInfinity(temperatureC))
                throw new ArgumentOutOfRangeException(nameof(temperatureC));
            if (!(cloudCover >= 0 && cloudCover <= 1))
                throw new ArgumentOutOfRangeException(nameof(cloudCover));
            if (!(windMps >= 0 && windMps < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(windMps));
            if (!(rainMmPerHour >= 0 && rainMmPerHour < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(rainMmPerHour));
            if (!(referenceEtMmPerDay >= 0 && referenceEtMmPerDay < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(referenceEtMmPerDay));

            TemperatureC = temperatureC;
            CloudCover = cloudCover;
            WindMps = windMps;
            RainMmPerHour = rainMmPerHour;
            ReferenceEtMmPerDay = referenceEtMmPerDay;
        }

        public static FieldWeather FromPreset(WeatherPreset preset)
        {
            // Temperature (°C), cloud fraction, wind (m/s), rain (mm/h), ET0 (mm/day).
            return preset switch
            {
                WeatherPreset.Clear          => new FieldWeather(27, 0.15, 2, 0, 4.5),
                WeatherPreset.Overcast       => new FieldWeather(22, 0.85, 2, 0, 2.5),
                WeatherPreset.Heatwave       => new FieldWeather(36, 0.08, 3, 0, 6.5),
                WeatherPreset.ExtremeDrought => new FieldWeather(40, 0.02, 5, 0, 8.5),
                WeatherPreset.LightRain      => new FieldWeather(21, 0.90, 3, 2, 1.5),
                WeatherPreset.Storm          => new FieldWeather(19, 1.00, 12, 28, 1),
                _ => throw new ArgumentOutOfRangeException(nameof(preset))
            };
        }

        // Use the same interpolated sample for the scene, water calculation and work holds.
        public static FieldWeather Blend(FieldWeather from, FieldWeather to, double progress)
        {
            if (double.IsNaN(progress))
                throw new ArgumentOutOfRangeException(nameof(progress));
            if (progress <= 0)
                return from;
            if (progress >= 1)
                return to;

            double Mix(double a, double b) => a * (1 - progress) + b * progress;
            return new FieldWeather(
                Mix(from.TemperatureC, to.TemperatureC),
                Mix(from.CloudCover, to.CloudCover),
                Mix(from.WindMps, to.WindMps),
                Mix(from.RainMmPerHour, to.RainMmPerHour),
                Mix(from.ReferenceEtMmPerDay, to.ReferenceEtMmPerDay));
        }
    }
}
