using System;
using System.Numerics;

namespace Jingchu.Harvest
{
    /// <summary>Low-speed rear-steer bicycle geometry, referenced at the fixed front axle.</summary>
    public static class RearSteering
    {
        private const double RadPerDegree = Math.PI / 180;

        public static double MinimumRadius(double wheelbaseM, double maxDegrees)
        {
            if (!(wheelbaseM > 0 && wheelbaseM < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(wheelbaseM));
            if (!(maxDegrees > 0 && maxDegrees < 90))
                throw new ArgumentOutOfRangeException(nameof(maxDegrees));
            return wheelbaseM / Math.Tan(maxDegrees * RadPerDegree);
        }

        // Positive vehicle curvature turns right in Unity XZ. The rear wheels steer left for that turn.
        // A false result has no steering authority, including during manual takeover.
        public static bool TryPursuit(bool automatic, Vector2 forward, Vector2 targetFromFrontAxle,
            double wheelbaseM, double maxDegrees, out double rearDegrees, out double curvature,
            bool reverse = false)
        {
            rearDegrees = 0;
            curvature = 0;
            if (!automatic)
                return false;

            double maxCurvature = 1 / MinimumRadius(wheelbaseM, maxDegrees);
            double chordSquared = targetFromFrontAxle.LengthSquared();
            if (!(chordSquared > 1e-8 && chordSquared < double.PositiveInfinity))
                return false;

            Vector2 heading = Vector2.Normalize(forward);
            // A signed vehicle speed reverses yaw rate. Keep the lateral axis in the body frame.
            float ahead = Vector2.Dot(heading, targetFromFrontAxle);
            if (!((reverse ? -ahead : ahead) > 0))
                return false;

            double lateral = heading.Y * targetFromFrontAxle.X - heading.X * targetFromFrontAxle.Y;
            curvature = Math.Clamp(2 * lateral / chordSquared, -maxCurvature, maxCurvature);
            rearDegrees = -Math.Atan(wheelbaseM * curvature) / RadPerDegree;
            return true;
        }

        // Speed ceiling from lateral acceleration and v * reaction + v² / (2 * braking) <= clearance.
        public static double SpeedLimit(double cruiseMps, double curvature, double clearMetres,
            double lateralMps2, double brakingMps2, double reactionSeconds)
        {
            if (!(cruiseMps >= 0 && lateralMps2 > 0 && brakingMps2 > 0 && reactionSeconds >= 0))
                throw new ArgumentException("Invalid speed, acceleration or delay.");

            if (!(clearMetres > 0) || double.IsNaN(curvature))
                return 0;

            double speed = cruiseMps;
            if (curvature != 0)
                speed = Math.Min(speed, Math.Sqrt(lateralMps2 / Math.Abs(curvature)));
            double delay = brakingMps2 * reactionSeconds;
            double brakingLimit = Math.Sqrt(delay * delay + 2 * brakingMps2 * clearMetres) - delay;
            return Math.Min(speed, brakingLimit);
        }
    }
}
