using System;
using System.Collections.Generic;
using System.Numerics;

namespace Jingchu.Harvest
{
    /// <summary>Filleted ground path through ordered road or headland corners. Distances in metres.</summary>
    public sealed class GuidePath
    {
        private readonly List<Vector2> points = new List<Vector2>();
        private readonly List<float> distances = new List<float>();
        public float Length => distances[distances.Count - 1];

        public GuidePath(IReadOnlyList<Vector2> corners, float radius)
        {
            if (corners == null || corners.Count < 2 || !(radius > 0 && radius < float.PositiveInfinity))
                throw new ArgumentException("Provide at least two points and a positive turn radius.");

            Add(corners[0]);
            float previousTrim = 0;
            for (int i = 1; i < corners.Count; i++)
            {
                Vector2 incoming = corners[i] - corners[i - 1];
                float length = incoming.Length();
                if (!(length > 0.0001f && length < float.PositiveInfinity))
                    throw new ArgumentException($"道路点 {i} 重复或无效。");

                float trim = 0;
                if (i + 1 < corners.Count)
                {
                    Vector2 next = Vector2.Normalize(corners[i + 1] - corners[i]);
                    Vector2 direction = incoming / length;
                    float cross = direction.X * next.Y - direction.Y * next.X;
                    double angle = Math.Atan2(cross, Vector2.Dot(direction, next));
                    if (Math.Abs(angle) >= Math.PI - 0.0001)
                        throw new ArgumentException($"道路点 {i} 要求原地掉头。");

                    trim = radius * (float)Math.Tan(Math.Abs(angle) / 2);
                    if (trim > 0.0001f)
                        AddBend(corners[i] - direction * trim, direction, angle, radius);
                }

                if (previousTrim + trim > length + 0.0001f)
                    throw new ArgumentException($"道路段 {i - 1} 到 {i} 容不下相邻弯道。");
                previousTrim = trim;
            }
            Add(corners[corners.Count - 1]);
        }

        private void AddBend(Vector2 start, Vector2 direction, double angle, float radius)
        {
            Vector2 normal = new Vector2(-direction.Y, direction.X);
            Vector2 centre = start + normal * (Math.Sign(angle) * radius);
            Vector2 radial = start - centre;
            // Chord spacing of at most five degrees keeps the guide close to the tangent arc.
            int steps = (int)Math.Ceiling(Math.Abs(angle) / (Math.PI / 36));
            Add(start);
            for (int i = 1; i <= steps; i++)
            {
                double phase = angle * i / steps;
                float cosine = (float)Math.Cos(phase);
                float sine = (float)Math.Sin(phase);
                Add(centre + new Vector2(radial.X * cosine - radial.Y * sine,
                    radial.X * sine + radial.Y * cosine));
            }
        }

        private void Add(Vector2 point)
        {
            float step = points.Count == 0 ? 0 : Vector2.Distance(points[points.Count - 1], point);
            if (points.Count > 0 && step <= 0.0001f)
                return;
            distances.Add(points.Count == 0 ? 0 : Length + step);
            points.Add(point);
        }

        private int Segment(float metres)
        {
            int index = distances.BinarySearch(metres);
            return Math.Clamp(index < 0 ? ~index - 1 : index, 0, points.Count - 2);
        }

        public Vector2 PointAt(float metres)
        {
            int i = Segment(metres);
            float fraction = (metres - distances[i]) / (distances[i + 1] - distances[i]);
            return Vector2.Lerp(points[i], points[i + 1], Math.Clamp(fraction, 0, 1));
        }

        // Check the saved pass after a manual detour, never the nearest parallel lane.
        public bool CanRejoin(float progress, Vector2 position, Vector2 forward,
            float maxOffsetM, float maxAngleDegrees)
        {
            if (!(progress >= 0 && progress < Length && maxOffsetM >= 0 &&
                maxAngleDegrees >= 0 && maxAngleDegrees < 90))
                return false;

            int i = Segment(progress);
            Vector2 tangent = Vector2.Normalize(points[i + 1] - points[i]);
            return Vector2.Distance(position, PointAt(progress)) <= maxOffsetM &&
                Vector2.Dot(Vector2.Normalize(forward), tangent) >= Math.Cos(maxAngleDegrees * Math.PI / 180);
        }

        // Limit re-projection to reachable progress to avoid switching to a neighbouring row.
        public float ProjectForward(Vector2 position, float progress, float maxAdvance)
        {
            float start = Math.Clamp(progress, 0, Length);
            float end = Math.Min(Length, start + Math.Max(0, maxAdvance));
            float best = start;
            float bestError = float.PositiveInfinity;
            for (int i = Segment(start); i + 1 < points.Count && distances[i] < end; i++)
            {
                Vector2 direction = Vector2.Normalize(points[i + 1] - points[i]);
                float projected = distances[i] + Vector2.Dot(position - points[i], direction);
                float candidate = Math.Clamp(projected, Math.Max(start, distances[i]), Math.Min(end, distances[i + 1]));
                Vector2 onPath = points[i] + direction * (candidate - distances[i]);
                float error = Vector2.DistanceSquared(position, onPath);
                if (error < bestError)
                {
                    bestError = error;
                    best = candidate;
                }
            }
            return best;
        }

        // First contact along the path with a circle inflated to include vehicle and tracking margins.
        public float ClearDistance(float progress, Vector2 obstacle, float combinedRadius)
        {
            if (!(combinedRadius > 0 && combinedRadius < float.PositiveInfinity))
                throw new ArgumentOutOfRangeException(nameof(combinedRadius));

            float start = Math.Clamp(progress, 0, Length);
            for (int i = Segment(start); i + 1 < points.Count; i++)
            {
                Vector2 direction = Vector2.Normalize(points[i + 1] - points[i]);
                Vector2 offset = obstacle - points[i];
                float lateral = direction.X * offset.Y - direction.Y * offset.X;
                if (Math.Abs(lateral) > combinedRadius)
                    continue;

                float halfChord = (float)Math.Sqrt(combinedRadius * combinedRadius - lateral * lateral);
                float centre = distances[i] + Vector2.Dot(direction, offset);
                float entry = Math.Max(Math.Max(start, distances[i]), centre - halfChord);
                if (entry <= Math.Min(distances[i + 1], centre + halfChord))
                    return entry - start;
            }
            return Length - start;
        }
    }
}
