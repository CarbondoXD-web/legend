using System;
using System.Collections.Generic;
using System.Numerics;

namespace Jingchu.Harvest
{
    /// <summary>Rectangular crop plots in ground coordinates (Unity X, Z), in metres.</summary>
    public static class HarvestRows
    {
        // Length includes the straight approach and run-out. Headland is clear space beyond
        // the ends after allowing for the header, rear overhang and a tracking margin.
        public static bool TryLayout(Vector2 centre, Vector2 along, float width, float length,
            float headerWidth, float overlap, float turnRadius, float headland,
            out (Vector2 start, Vector2 end)[] rows, out string reason, bool shuttle = false)
        {
            rows = Array.Empty<(Vector2, Vector2)>();
            if (!(centre.LengthSquared() < float.PositiveInfinity &&
                along.LengthSquared() > 0 && along.LengthSquared() < float.PositiveInfinity &&
                width > 0 && width < float.PositiveInfinity && length > 0 && length < float.PositiveInfinity &&
                overlap >= 0 && overlap < headerWidth && turnRadius > 0 && turnRadius < float.PositiveInfinity &&
                headland >= 0))
                throw new ArgumentException("Invalid field direction, dimensions or turning limits.");

            if (width < headerWidth)
            {
                reason = "可用宽度小于割台宽度。";
                return false;
            }

            // Redistribute the slack across all rows to keep both outer edges inside the plot.
            float span = width - headerWidth;
            int count = 1 + checked((int)Math.Ceiling(span / (headerWidth - overlap)));
            float pitch = count == 1 ? 0 : span / (count - 1);
            bool skipRows = !shuttle && count > 1 && pitch < 2 * turnRadius;
            if (!shuttle && count > 1 && headland < turnRadius)
            {
                reason = "地头净空小于转弯半径，请改为直进倒出。";
                return false;
            }
            if (skipRows && (count / 2) * pitch < 2 * turnRadius)
            {
                reason = "跳行间距仍不足两个转弯半径，请改为直进倒出。";
                return false;
            }

            along = Vector2.Normalize(along);
            var across = new Vector2(along.Y, -along.X);
            rows = new (Vector2, Vector2)[count];
            for (int i = 0; i < count; i++)
            {
                bool outbound = shuttle || i % 2 == 0;
                // Interleave the two halves: for six lanes visit 3,0,4,1,5,2 (zero-based).
                int lane = skipRows ? i / 2 + (outbound ? count / 2 : 0) : i;
                Vector2 mid = centre + across * (lane * pitch - span / 2);
                Vector2 half = along * (outbound ? length / 2 : -length / 2);
                rows[i] = (mid - half, mid + half);
            }
            reason = null;
            return true;
        }

        // Tangent construction points for a pair of 90° bends between successive passes.
        public static Vector2[] TurnCorners((Vector2 start, Vector2 end)[] rows, float turnRadius)
        {
            if (rows == null || rows.Length == 0 || !(turnRadius > 0))
                throw new ArgumentException("Use a feasible row layout and a positive radius.");

            var corners = new Vector2[2 * rows.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                if (i > 0 && Vector2.Dot(row.end - row.start, rows[i - 1].end - rows[i - 1].start) >= 0)
                    throw new ArgumentException("直进倒出每行分别引导，不能直接连接相邻行。");
                Vector2 lead = Vector2.Normalize(row.end - row.start) * turnRadius;
                corners[2 * i] = i == 0 ? row.start : row.start - lead;
                corners[2 * i + 1] = i == rows.Length - 1 ? row.end : row.end + lead;
            }
            return corners;
        }

        // Conservative straight-line sweep against a world-axis aligned obstacle on the XZ plane.
        // Front and back reaches are measured from the tracked axle along the travel direction.
        public static float StraightClearance(Vector2 start, Vector2 end, Vector2 obstacle,
            Vector2 halfSize, float halfWidth, float front, float back)
        {
            if (!(halfSize.X >= 0 && halfSize.Y >= 0 && halfWidth > 0 && front >= 0 && back >= 0))
                throw new ArgumentException("Invalid obstacle or machine bounds.");
            float length = Vector2.Distance(start, end);
            if (length == 0)
                return 0;
            Vector2 along = (end - start) / length;
            Vector2 right = new Vector2(along.Y, -along.X);
            Vector2 offset = obstacle - start;
            float across = Math.Abs(Vector2.Dot(offset, right));
            float depth = Vector2.Dot(halfSize, Vector2.Abs(along));
            float station = Vector2.Dot(offset, along);
            if (across > halfWidth + Vector2.Dot(halfSize, Vector2.Abs(right)) || station + depth < -back)
                return length;
            return Math.Clamp(station - depth - front, 0, length);
        }

        // Coordinates are measured along one field edge. The caller supplies a continuous
        // clear entry interval already reduced by the vehicle half-width and safety margin.
        public static float[] SidePassCentres(IEnumerable<float> missed, float minCentre,
            float maxCentre, float usableWidth)
        {
            if (!(usableWidth > 0))
                throw new ArgumentOutOfRangeException(nameof(usableWidth));
            if (minCentre > maxCentre)
                return Array.Empty<float>();

            var samples = new List<float>(missed);
            samples.Sort();
            var centres = new List<float>();
            float half = usableWidth / 2;
            float coveredTo = float.NegativeInfinity;
            foreach (float sample in samples)
            {
                if (sample <= coveredTo || sample < minCentre - half || sample > maxCentre + half)
                    continue;

                // Cover the first reachable gap with the furthest safe pass that still includes it.
                float centre = Math.Min(maxCentre, sample + half);
                centres.Add(centre);
                coveredTo = centre + half;
            }
            return centres.ToArray();
        }

        // Straight harvesting only. Include the finite cutting depth between successive samples.
        public static bool CrossedCrop(Vector2 from, Vector2 to, Vector2 crop, float headerWidth,
            float headerDepth)
        {
            Vector2 motion = to - from;
            Vector2 offset = crop - from;
            float lengthSquared = motion.LengthSquared();
            float projection = Vector2.Dot(offset, motion);
            float extension = headerDepth * 0.5f * (float)Math.Sqrt(lengthSquared);
            if (lengthSquared == 0 || projection < -extension || projection > lengthSquared + extension ||
                !(headerWidth > 0 && headerDepth >= 0))
                return false;

            float cross = motion.X * offset.Y - motion.Y * offset.X;
            return cross * cross <= headerWidth * headerWidth * 0.25f * lengthSquared;
        }
    }
}
