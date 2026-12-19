using System;

namespace Jingchu.Irrigation
{
    public static class SurveyGeometry
    {
        // Row and column are zero-based, numbered from the top left on the field map.
        public static int SerpentineIndex(int row, int column, int columns)
        {
            if (row < 0)
                throw new ArgumentOutOfRangeException(nameof(row));
            if (columns <= 0)
                throw new ArgumentOutOfRangeException(nameof(columns));
            if (column < 0 || column >= columns)
                throw new ArgumentOutOfRangeException(nameof(column));

            int offset = row % 2 == 0 ? column : columns - 1 - column;
            return checked(row * columns + offset);
        }

        // Distance to the swept ground track, including both ends and stationary hovering.
        public static bool CoversPoint((double x, double z) from, (double x, double z) to,
            (double x, double z) point, double radiusM)
        {
            if (!(radiusM >= 0 && radiusM < double.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(radiusM));

            double dx = to.x - from.x;
            double dz = to.z - from.z;
            double px = point.x - from.x;
            double pz = point.z - from.z;
            double lengthSquared = dx * dx + dz * dz;
            double t = lengthSquared == 0 ? 0 : (px * dx + pz * dz) / lengthSquared;
            t = Math.Max(0, Math.Min(1, t));

            double gapX = px - t * dx;
            double gapZ = pz - t * dz;
            return gapX * gapX + gapZ * gapZ <= radiusM * radiusM;
        }
    }
}
