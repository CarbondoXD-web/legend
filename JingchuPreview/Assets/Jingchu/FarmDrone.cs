using System;
using System.Collections.Generic;
using Jingchu.Irrigation;
using UnityEngine;

public sealed partial class FarmTour
{
    enum Flight { Docked, Climb, Travel, Inspect, Lower, Spray, Returning, Land }
    enum Finding { Unknown, Normal, Wilt, Yellow, Spot }
    struct Inspection
    {
        public DateTimeOffset time;
        public Finding seen, mark;
    }

    // Accelerated demonstration. Battery is expressed as a percentage, time in game seconds.
    const float CruiseHeight = 8f, CruiseSpeed = 8f, VerticalSpeed = 3f;
    const float DrainRate = 1.35f, ChargeRate = 4f, SpraySeconds = 2.5f;
    const int TreatmentPlot = 4; // A05 is the only simulated, approved treatment point.
    readonly Inspection[] inspections = new Inspection[6];
    readonly List<int> waypoints = new List<int>(6);
    readonly List<int> route = new List<int>(6);
    Flight flight;
    int leg, guidePlot = -1;
    bool spotMission, dronePanel, followDrone;
    float battery = 100, speedMps, hoverSeconds, sprayedSeconds, chaseRange = 13;
    Quaternion parkedRotation;
    LineRenderer[] droplets;
    bool returning => flight == Flight.Returning || flight == Flight.Land;
    int flightPlot => route[leg];

    void ResetDrone()
    {
        drone.SetPositionAndRotation(home, parkedRotation);
        flight = Flight.Docked;
        battery = 100;
        speedMps = hoverSeconds = sprayedSeconds = 0;
        guidePlot = -1;
        flying = followDrone = spotMission = dronePanel = sampleMap = false;
        route.Clear();
        waypoints.Clear();
        Array.Clear(inspections, 0, inspections.Length);
        HideSpray();
    }

    int SurveyPlot(int step)
    {
        // The pad is in the north-east. Fly west along the north row first.
        return screenPlots[SurveyGeometry.SerpentineIndex(step / 3, 2 - step % 3, 3)];
    }

    void ToggleFlight(bool survey = false)
    {
        if (flying) { Recall("手动召回"); return; }
        if (!ReadyToLaunch()) return;
        route.Clear();
        if (survey)
            for (int i = 0; i < fields.Length; ++i) route.Add(SurveyPlot(i));
        else route.Add(selected);
        Launch(false);
    }

    bool ReadyToLaunch()
    {
        if (flight != Flight.Docked) { status = "请等待无人机降落"; return false; }
        if (Weather.HoldSurvey) { status = "风雨停飞 · 请地面复测"; return false; }
        if (battery < 25) { status = "充电至 25% 后可起飞"; return false; }
        return true;
    }

    void FlyWaypoints()
    {
        if (waypoints.Count == 0 || !ReadyToLaunch()) return;
        route.Clear();
        route.AddRange(waypoints);
        Launch(false);
    }

    void Launch(bool treatment)
    {
        flying = true;
        spotMission = treatment;
        leg = 0;
        flight = Flight.Climb;
        status = (treatment ? "植保作业 · " : "巡检起飞 · ") + labels[flightPlot];
        if (view == 0) { dronePanel = true; compare = false; }
    }

    void Recall(string reason)
    {
        if (!flying) return;
        flying = false;
        HideSpray();
        status = reason + " · 返航";
        speedMps = 0;
        var pos = drone.position;
        flight = pos.x == home.x && pos.z == home.z ? Flight.Land : Flight.Returning;
    }

    bool Reviewed(int id) => observations[id].RetestTime >= inspections[id].time;
    bool NeedsSample(int id) => observations[id].Hotspot == true && !Reviewed(id);

    void InspectPlot()
    {
        int id = flightPlot;
        // Preset visual cues only. A06 yellowing is deliberately independent of soil moisture.
        Finding seen = id == 5 ? Finding.Yellow :
            id == TreatmentPlot && sprayedSeconds < SpraySeconds ? Finding.Spot :
            readings[id] < 18 ? Finding.Wilt : Finding.Normal;
        if (!observations[id].TryRecordScan(seen != Finding.Normal, Weather))
        {
            Recall("风雨停飞");
            return;
        }
        inspections[id] = new Inspection { time = DateTimeOffset.Now, seen = seen, mark = seen };
        status = labels[id] + " · " + FindingName(seen);
        if (leg + 1 == route.Count) { Recall(status); return; }
        ++leg;
        flight = Flight.Travel;
    }

    void MarkPlot(Finding mark)
    {
        if (inspections[selected].seen == Finding.Unknown) { status = "请先完成航拍"; return; }
        inspections[selected].mark = mark;
        observations[selected].RecordScan(mark != Finding.Normal);
        status = labels[selected] + " 已标记 · " + FindingName(mark);
    }

    void GuideToSample()
    {
        if (Driving) { status = "请先停车下车"; return; }
        guidePlot = selected;
        SwitchView(1);
        var delta = samples[selected].position - walker.transform.position;
        walkAngle = Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg;
        elevation = 12;
    }

    void ReviewPlot(int id)
    {
        observations[id].Retest(DateTimeOffset.Now, readings[id]);
        if (guidePlot == id) guidePlot = -1;
        status = labels[id] + " 复测 " + SoilPercent(readings[id]);
        if (id == 5 && readings[id] >= 30) status += " · 黄叶留样";
        if (id == TreatmentPlot && CanTreat) status += " · 可模拟点喷";
    }

    bool CanTreat => inspections[TreatmentPlot].seen == Finding.Spot &&
        inspections[TreatmentPlot].mark == Finding.Spot && Reviewed(TreatmentPlot) &&
        sprayedSeconds < SpraySeconds;

    void StartTreatment()
    {
        if (selected != TreatmentPlot || !CanTreat) { status = "须复核 A05 预设斑点"; return; }
        if (!ReadyToLaunch()) return;
        route.Clear();
        route.Add(TreatmentPlot);
        Launch(true);
    }

    Vector3 AirPoint(int id)
    {
        // Use the planted patch itself. The gap between patches is a service path.
        var p = spotMission && flying && id == TreatmentPlot ? crops[id].position : fields[id].position;
        p.y = CruiseHeight;
        return p;
    }

    bool MoveDrone(Vector3 target, float limit, float dt)
    {
        var delta = target - drone.position;
        float remaining = delta.magnitude;
        const float acceleration = 8f;
        float desired = Mathf.Min(limit, Mathf.Sqrt(2f * acceleration * remaining));
        speedMps = Mathf.MoveTowards(speedMps, desired, acceleration * dt);
        drone.position = Vector3.MoveTowards(drone.position, target, speedMps * dt);
        delta.y = 0;
        var facing = drone.rotation;
        if (delta.sqrMagnitude > .001f) facing = Quaternion.LookRotation(delta);
        else if (flight == Flight.Land) facing = parkedRotation;
        drone.rotation = Quaternion.RotateTowards(drone.rotation, facing, 175f * dt);
        if ((target - drone.position).sqrMagnitude > .000001f) return false;
        drone.position = target;
        speedMps = 0;
        return true;
    }

    void Fly()
    {
        float dt = Time.deltaTime;
        if (flight == Flight.Docked)
        {
            battery = Mathf.Min(100, battery + dt * ChargeRate);
            return;
        }
        if (dt <= 0) return;
        battery = Mathf.Max(0, battery - DrainRate * dt);
        var aboveHome = new Vector3(home.x, CruiseHeight, home.z);
        // Reserve enough for altitude recovery, horizontal travel, landing and turns.
        var pos = drone.position;
        var high = new Vector3(pos.x, CruiseHeight, pos.z);
        float secondsHome = Vector3.Distance(high, aboveHome) / CruiseSpeed +
            (CruiseHeight - pos.y + CruiseHeight - home.y) / VerticalSpeed + 4;
        if (Weather.HoldSurvey) Recall("风雨停飞");
        else if (battery <= 5 + secondsHome * DrainRate) Recall("低电量");
        else if (spotMission && !CanTreat) Recall("植保点已撤销");

        for (int i = 0; i < rotors.Length; i++)
            rotors[i].Rotate(0, (i % 2 == 0 ? 1 : -1) * dt * 1260, 0);
        switch (flight)
        {
            case Flight.Climb:
                if (MoveDrone(aboveHome, VerticalSpeed, dt)) flight = Flight.Travel;
                break;
            case Flight.Travel:
                if (MoveDrone(AirPoint(flightPlot), CruiseSpeed, dt))
                {
                    hoverSeconds = 0;
                    flight = spotMission ? Flight.Lower : Flight.Inspect;
                }
                break;
            case Flight.Inspect:
                hoverSeconds += dt;
                if (hoverSeconds >= 1.25f) InspectPlot();
                break;
            case Flight.Lower:
                if (MoveDrone(AirPoint(flightPlot) - Vector3.up * 4, VerticalSpeed, dt))
                    flight = Flight.Spray;
                break;
            case Flight.Spray:
                // Resume an interrupted dose at the same point, never apply it twice.
                sprayedSeconds = Mathf.Min(SpraySeconds, sprayedSeconds + dt);
                ShowSpray();
                if (sprayedSeconds >= SpraySeconds) Recall("A05 点喷完成");
                break;
            case Flight.Returning:
                if (pos.y < CruiseHeight) MoveDrone(high, VerticalSpeed, dt);
                else if (MoveDrone(aboveHome, CruiseSpeed, dt)) flight = Flight.Land;
                break;
            case Flight.Land:
                if (MoveDrone(home, VerticalSpeed, dt))
                {
                    drone.rotation = parkedRotation;
                    flight = Flight.Docked;
                    followDrone = false;
                    status = "已降落 · 自动充电";
                }
                break;
        }
    }

    void ShowSpray()
    {
        if (droplets == null)
        {
            droplets = new LineRenderer[20];
            for (int i = 0; i < droplets.Length; i++)
            {
                var line = new GameObject("模拟雾滴").AddComponent<LineRenderer>();
                line.transform.SetParent(drone, false);
                line.sharedMaterial = flowIndicator.GetComponent<Renderer>().sharedMaterial;
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                line.useWorldSpace = false;
                line.startWidth = .045f;
                line.endWidth = .018f;
                droplets[i] = line;
            }
        }
        for (int i = 0; i < droplets.Length; i++)
        {
            var line = droplets[i];
            line.enabled = true;
            float t = Mathf.Repeat(sprayedSeconds * 1.8f + i * .37f, 1f);
            var ray = Quaternion.Euler(0, i * 137, 0) * new Vector3(.45f + .25f * (i % 4), -3.1f, 0);
            line.SetPosition(0, ray * t);
            line.SetPosition(1, ray * (t + .1f));
        }
    }

    void HideSpray()
    {
        if (droplets == null) return;
        foreach (var line in droplets) line.enabled = false;
    }
}
