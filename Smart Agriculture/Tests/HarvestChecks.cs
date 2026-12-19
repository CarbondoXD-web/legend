using System;
using System.Collections.Generic;
using System.Numerics;
using Jingchu.Harvest;

// Synthetic geometry checks only. No scene, sensors or Unity player required.
internal static class HarvestChecks
{
    private static void Check(bool passed, string message)
    {
        if (!passed)
            throw new Exception(message);
    }

    private static void Near(double expected, double actual, double tolerance = 1e-4)
    {
        Check(Math.Abs(expected - actual) <= tolerance, $"Expected {expected}, got {actual}");
    }

    private static void CheckLayout()
    {
        var up = Vector2.UnitY;
        Check(HarvestRows.TryLayout(Vector2.Zero, up, 22, 36, 4, 0.4f, 3.2f, 4,
            out var rows, out var reason), reason);
        Check(rows.Length == 6, "Unexpected lane count.");
        for (int i = 1; i < rows.Length; i++)
            Check(Vector2.Distance(rows[i - 1].end, rows[i].start) >= 6.4f, "Turn too tight.");

        int covered = 0;
        for (float x = -10.875f; x < 11; x += 0.25f)
        {
            for (float z = -17.875f; z < 18; z += 0.25f)
            {
                foreach (var row in rows)
                {
                    if (!HarvestRows.CrossedCrop(row.start, row.end, new Vector2(x, z), 4, 0.77f))
                        continue;
                    covered++;
                    break;
                }
            }
        }
        Check(covered == 88 * 144, "Uncovered crop sample.");
        Check(!HarvestRows.CrossedCrop(Vector2.Zero, up, 2 * up, 4, 0.77f), "Cut beyond the end.");
        Check(!HarvestRows.CrossedCrop(up, up, up, 4, 0.77f), "Cut while stationary.");
        Check(!HarvestRows.TryLayout(Vector2.Zero, up, 22, 36, 4, 0.4f, 3.2f, 2,
            out _, out _), "Short headland accepted.");
        Check(!HarvestRows.TryLayout(Vector2.Zero, up, 8, 36, 4, 0, 3, 4,
            out _, out _), "Impossible skip accepted.");
        Check(HarvestRows.TryLayout(Vector2.Zero, up, 4, 36, 4, 0, 3, 0,
            out var one, out _) && one.Length == 1, "Single lane rejected.");
        Check(HarvestRows.TryLayout(Vector2.Zero, up, 10, 20, 2, 0, 1, 1,
            out var adjacent, out _), "Adjacent turns rejected.");
        var path = new GuidePath(HarvestRows.TurnCorners(adjacent, 1), 1);
        Near(100 + 4 * Math.PI, path.Length, 0.01);
        Console.WriteLine($"Ideal coverage: {covered} / 12672 points.");
    }

    private static void CheckControl()
    {
        var up = Vector2.UnitY;
        Check(RearSteering.TryPursuit(true, up, new Vector2(1, 2), 2, 35,
            out var angle, out var curvature), "Missing steering request.");
        Near(-35, angle);
        Near(1 / RearSteering.MinimumRadius(2, 35), curvature);
        Check(!RearSteering.TryPursuit(false, up, up, 2, 35, out _, out _), "Manual takeover failed.");
        Check(!RearSteering.TryPursuit(true, up, -up, 2, 35, out _, out _), "Target behind accepted.");
        Check(RearSteering.TryPursuit(true, up, -up, 2.31, 37, out angle, out _, reverse: true),
            "Reverse alignment failed.");
        Near(0, angle);

        var straight = new GuidePath(new[] { Vector2.Zero, 30 * up }, 3);
        Check(straight.CanRejoin(4, 4 * up, up, 0.4f, 15), "Aligned rejoin rejected.");
        Check(!straight.CanRejoin(4, 4 * up, -up, 0.4f, 15), "Reversed rejoin accepted.");
        Check(!straight.CanRejoin(4, new Vector2(2, 4), up, 0.4f, 15), "Wrong lane accepted.");
        Near(3, straight.ProjectForward(up * 24, 2, 1));
        Near(8, straight.ClearDistance(2, up * 12, 2));
        Near(0, straight.ClearDistance(12, up * 12, 2));
        Near(15, straight.ClearDistance(15, up * 12, 2));
        Near(30, straight.ClearDistance(0, new Vector2(3, 12), 2));
        Near(0, RearSteering.SpeedLimit(4, 0, 0, 1, 2, 0.2));
        Near(2, RearSteering.SpeedLimit(4, 0.25, 20, 1, 2, 0.2));
        double limit = RearSteering.SpeedLimit(10, 0, 8, 1, 2, 0.2);
        Near(8, 0.2 * limit + limit * limit / 4);

        double distance = 0, speed = 3;
        for (int i = 0; i < 500; i++)
        {
            double free = straight.ClearDistance((float)distance, up * 12, 2);
            double cap = RearSteering.SpeedLimit(3, 0, free, 1, 2, 0.2);
            speed = Math.Max(speed - 2 * 0.02, cap);
            distance += speed * 0.02;
            Check(distance <= 10.00001, "Passed the stop boundary.");
        }
        Near(10, distance);
        Near(0, speed);

        try
        {
            new GuidePath(new[] { Vector2.Zero, 8 * up, new Vector2(2, 8), new Vector2(2, 0) }, 2);
            throw new Exception("Overlapping corner arcs accepted.");
        }
        catch (ArgumentException) { }
    }

    private static double Track(GuidePath path, Vector2 forward,
        Action<Vector2, Vector2> sweep = null, bool reverse = false)
    {
        const float dt = 0.02f;
        Vector2 axle = path.PointAt(0);
        double yaw = Math.Atan2(forward.X, forward.Y);
        double peak = 0;
        float progress = 0;
        double speed = 0;
        double wheelAngle = 0;
        for (int tick = 0; tick < 20000; tick++)
        {
            progress = path.ProjectForward(axle, progress, 0.15f);
            peak = Math.Max(peak, Vector2.Distance(axle, path.PointAt(progress)));
            float remaining = path.Length - progress;
            if (remaining < 0.02f && speed < 0.15)
            {
                Check(Vector2.Distance(axle, path.PointAt(path.Length)) < 0.06f, "End miss.");
                return peak;
            }
            Vector2 aim = path.PointAt(progress + 1.6f);
            forward = new Vector2((float)Math.Sin(yaw), (float)Math.Cos(yaw));
            Check(RearSteering.TryPursuit(true, forward, aim - axle, 2.31, 37,
                out double steer, out double curvature, reverse), "Guide lost.");
            double cap = RearSteering.SpeedLimit(reverse ? 2.1 : 2.45, curvature, remaining, 1.2, 3.4, 0.15);
            speed += Math.Clamp(cap - speed, -3.4 * dt, 2.55 * dt);
            wheelAngle += Math.Clamp(steer - wheelAngle, -91 * dt, 91 * dt);

            // Independent bicycle model integrates wheel angle, not the planned path.
            const float headerOffset = (2.55f + 3.32f) / 2 - 0.94f;
            Vector2 header = axle + forward * headerOffset;
            double travel = (reverse ? -speed : speed) * dt;
            double delta = -travel * Math.Tan(wheelAngle * Math.PI / 180) / 2.31;
            axle += new Vector2((float)Math.Sin(yaw + delta / 2), (float)Math.Cos(yaw + delta / 2))
                * (float)travel;
            yaw += delta;
            sweep?.Invoke(header, axle + new Vector2((float)Math.Sin(yaw), (float)Math.Cos(yaw)) * headerOffset);
        }
        throw new Exception("Tracking did not finish.");
    }

    private static void CheckTrackedCoverage()
    {
        // 22 x 32 m crop area with a three-metre straight lead at each end.
        HarvestRows.TryLayout(Vector2.Zero, Vector2.UnitY, 22, 38, 3.73f, 0.4f, 4, 4.5f,
            out var rows, out _);
        var path = new GuidePath(HarvestRows.TurnCorners(rows, 4), 4);
        var cut = new bool[44, 64];
        int count = 0;
        double peak = Track(path, Vector2.UnitY, (from, to) =>
        {
            if (Math.Abs(from.Y) > 17)
                return;
            int near = (int)Math.Floor((from.Y + 16) * 2);
            for (int z = Math.Max(0, near - 1); z <= Math.Min(63, near + 1); z++)
            {
                for (int x = 0; x < 44; x++)
                {
                    var sample = new Vector2(x * 0.5f - 10.75f, z * 0.5f - 15.75f);
                    if (cut[x, z] || !HarvestRows.CrossedCrop(from, to, sample, 3.73f, 0.77f))
                        continue;
                    cut[x, z] = true;
                    count++;
                }
            }
        });
        Console.WriteLine($"Tracked cutter: {count} / {cut.Length} points, peak error {peak:F3} m.");
        Check(count == cut.Length, "Cutter missed a sample.");
        Check(peak < 0.2, "Tracking error exceeds half the overlap allowance.");
    }

    // Layout from the local six-plot preview. These are geometric fixtures, not physics queries.
    private static void CheckPreviewPlots()
    {
        int[] columns = { -1, 1, 0, -1, 0, 1 };
        for (int i = 0; i < columns.Length; i++)
        {
            Vector2 centre = new Vector2(columns[i] * 21, i < 3 ? -10 : 10);
            Vector2 along = i < 3 ? Vector2.UnitY : -Vector2.UnitY;
            Vector2 startCentre = centre - 2 * along;
            Check(!HarvestRows.TryLayout(startCentre, along, 15, 14.5f, 3.73f, 0.35f, 3.5f, 1,
                out _, out _), "Narrow headland accepted.");
            Check(HarvestRows.TryLayout(startCentre, along, 15, 14.5f, 3.73f, 0.35f, 3.5f, 1,
                out var outer, out _, shuttle: true), "Shuttle layout failed.");
            Check(HarvestRows.TryLayout(startCentre, along, 13.33f, 14.5f, 3.73f, 0.35f, 3.5f, 1,
                out var inner, out _, shuttle: true), "Interior layout failed.");

            // Two short edge passes stop before the sprinklers, four longer passes fit inside.
            var passes = new[] { outer[0], inner[0], inner[1], inner[2], inner[3], outer[outer.Length - 1] };
            var cut = new bool[30, 18];
            int harvested = 0;
            float Clear(Vector2 start, Vector2 end)
            {
                float Free(float x, float z, float halfX, float halfZ) =>
                    HarvestRows.StraightClearance(start, end,
                        centre + Vector2.UnitX * x + along * z, new Vector2(halfX, halfZ),
                        2.095f, 2.43f, 3.515f);
                float free = Math.Min(Free(-7.17f, 0, 0.2f, 0.2f), Free(7.17f, 0, 0.2f, 0.2f));
                free = Math.Min(free, Free(0, 7.18f, 0.85f, 0.36f));
                free = Math.Min(free, Free(-7.17f, 6.47f, 0.125f, 0.125f));
                return Math.Min(free, Free(6.86f, 6.96f, 0.53f, 0.05f));
            }
            float CellZ(int z) => (z / 6 - 1) * 4.5f + (z % 6 - 2.5f) * 0.73f;
            void CheckPass(Vector2 start, Vector2 stop, Vector2 heading)
            {
                Near(0, Track(new GuidePath(new[] { start, stop }, 3.5f), heading));
                Near(0, Track(new GuidePath(new[] { stop, start }, 3.5f), heading, reverse: true));
                for (int x = 0; x < 30; x++)
                {
                    for (int z = 0; z < 18; z++)
                    {
                        // Nine MaizePatch grids, each with ten columns and six rows.
                        var point = centre + new Vector2((x / 10 - 1) * 5 + (x % 10 - 4.5f) * 0.462f, CellZ(z));
                        if (cut[x, z] || !HarvestRows.CrossedCrop(start + heading * 1.995f,
                            stop + heading * 1.995f, point, 3.73f, 0.77f))
                            continue;
                        cut[x, z] = true;
                        harvested++;
                    }
                }
            }
            foreach (var pass in passes)
            {
                float free = Clear(pass.start, pass.end);
                float xOffset = pass.start.X - centre.X;
                if (Math.Abs(xOffset) > 5) Near(6.62, free);       // Sprinklers.
                else if (Math.Abs(xOffset) < 2) Near(13.64, free); // Valve.
                else if (xOffset > 0) Near(13.73, free);          // Sign.
                else Near(14.5, free);
                CheckPass(pass.start, pass.start + free * along, along);
            }
            Check(harvested == 522, "Unexpected coverage behind sprinklers.");

            // Only evaluate side approaches conditional on the machine being aligned in the aisle.
            foreach (int side in new[] { -1, 1 })
            {
                var gaps = new List<float>();
                for (int z = 0; z < 18; z++)
                    if (!cut[side < 0 ? 0 : 29, z])
                        gaps.Add(CellZ(z) * along.Y);
                float[] entries = HarvestRows.SidePassCentres(gaps, 2.38f, side < 0 ? 4.15f : 4.64f, 3.63f);
                Check(entries.Length == 2, "Unexpected side-pass count.");
                foreach (float offset in entries)
                {
                    Vector2 heading = -side * Vector2.UnitX;
                    Vector2 start = centre + along * offset - heading * 9.35f;
                    Vector2 stop = start + heading;
                    Near(1, Clear(start, stop));
                    CheckPass(start, stop, heading);
                }
            }
            Console.WriteLine($"A0{i + 1}: 522 main, {harvested}/{cut.Length} with aligned side entries.");
            Check(harvested == 537, "Side pass missed a reachable cell or counted a protected cell.");
        }
        Console.WriteLine("Six preview plots: 60 straight passes and 60 reverse checks.");
    }

    public static void Main()
    {
        CheckLayout();
        CheckControl();
        CheckTrackedCoverage();
        CheckPreviewPlots();

        // Front axle is 0.94 m ahead of the pivot. Check straight docking down the preview aisle.
        Vector2[] road = { new Vector2(-10.5f, 27.66f), new Vector2(-10.5f, 18.5f) };
        var outbound = new GuidePath(road, 4);
        Array.Reverse(road);
        var inbound = new GuidePath(road, 4);
        Near(outbound.Length, inbound.Length);
        Check(Track(outbound, -Vector2.UnitY) < 0.2, "Garage exit failed.");
        Check(Track(inbound, -Vector2.UnitY, reverse: true) < 0.2, "Garage approach failed.");
        Vector2[] bend = { Vector2.Zero, 12 * Vector2.UnitY, new Vector2(12, 12) };
        Check(Track(new GuidePath(bend, 4), Vector2.UnitY) < 0.2, "Forward bend failed.");
        Array.Reverse(bend);
        Check(Track(new GuidePath(bend, 4), Vector2.UnitX, reverse: true) < 0.2, "Reverse bend failed.");
        Console.WriteLine("Harvest geometry and guidance checks passed.");
    }
}
