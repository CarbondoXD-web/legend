using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class FarmTour
{
    bool sampleMap;
    bool ShowFlightPanel => dronePanel && !compare;
    string FlightAction => returning ? "返航中" : flying ? "召回飞机" : "派机巡田";

    static string FindingName(Finding finding) => finding switch
    {
        Finding.Normal => "正常",
        Finding.Wilt => "萎蔫",
        Finding.Yellow => "黄叶",
        Finding.Spot => "斑点",
        _ => "未巡"
    };

    string FlightNote => flight switch
    {
        Flight.Climb => "垂直起飞",
        Flight.Travel => $"飞往 {labels[flightPlot]}   {leg + 1}/{route.Count}",
        Flight.Inspect => labels[flightPlot] + " 悬停采样",
        Flight.Lower => "对准 A05 植保点",
        Flight.Spray => $"点喷 {sprayedSeconds / SpraySeconds:P0}",
        Flight.Returning => "自动返航",
        Flight.Land => "降落中",
        _ => Weather.HoldSurvey ? "风雨停飞" : battery < 100 ? "停机充电" : "停机待命"
    };

    void ToggleDronePanel()
    {
        dronePanel = !ShowFlightPanel;
        compare = false;
    }

    void DroneKeys(Keyboard keys)
    {
        if (view != 0) return;
        if (keys.qKey.wasPressedThisFrame) ToggleDronePanel();
        if (keys.vKey.wasPressedThisFrame && flight != Flight.Docked) followDrone = !followDrone;
    }

    void ToggleWaypoint()
    {
        if (flight != Flight.Docked) return;
        if (!waypoints.Remove(selected)) waypoints.Add(selected);
    }

    bool DroneButton(Rect rect, string title, bool active = false, bool enabled = true)
    {
        Tile(rect, active && enabled, enabled && Hot(rect));
        Center(rect, title, 22, !enabled ? Paint("768479") : active ? white : ink);
        return enabled && Tap(rect);
    }

    void DroneControls(float w)
    {
        Card(new Rect(32,535,420,164));
        Icon(52,551,36,Symbol.Drone,ink);
        Type(101,544,225,51,FlightNote,24,ink);
        Type(327,544,100,51,$"{battery:0}%",26,battery < 25 ? russet : pressed,TextAnchor.MiddleRight);
        Meter(54,599,375,battery / 100,battery < 25 ? orange : jade);
        if (ActionButton(new Rect(49,626,186,56),"Q",ShowFlightPanel ? "收起" : "航线",ShowFlightPanel))
            ToggleDronePanel();
        if (flight != Flight.Docked)
        {
            if (ActionButton(new Rect(247,626,187,56),"V",followDrone ? "全景" : "跟机",followDrone))
                followDrone = !followDrone;
        }
        else Type(246,626,186,56,$"植保点  {(sprayedSeconds >= SpraySeconds ? 1 : 0)} / 1",22,muted,TextAnchor.MiddleCenter);
        if (!ShowFlightPanel) return;

        float x = w - 451;
        Card(new Rect(x,326,419,573));
        Type(x+20,339,158,46,"六区巡检",27,ink);
        if (DroneButton(new Rect(x+188,338,101,49),"航拍",!sampleMap)) sampleMap = false;
        if (DroneButton(new Rect(x+297,338,101,49),"测土",sampleMap)) sampleMap = true;
        for (int i = 0; i < screenPlots.Length; ++i)
        {
            int id = screenPlots[i];
            var tile = new Rect(x+17+i%3*131,399+i/3*60,123,54);
            var measured = observations[id].RetestPercent;
            string note = sampleMap ? measured.HasValue ? measured.Value.ToString("0.#")+"%" : "待测"
                : FindingName(inspections[id].mark);
            bool chosen = id == selected;
            Tile(tile, chosen, Hot(tile));
            var color = chosen ? white : NeedsSample(id) ? russet : ink;
            Center(tile,labels[id]+" "+note,21,color);
            if (Tap(tile)) Select(id);
        }
        var info = inspections[selected];
        string evidence = info.seen == Finding.Unknown ? "等待航拍" :
            $"{info.time:HH:mm:ss}  模拟影像 · {FindingName(info.seen)}";
        Type(x+20,520,380,37,labels[selected]+"   "+evidence,21,ink);
        for (int i = 1; i <= 4; ++i)
        {
            var mark = (Finding)i;
            if (DroneButton(new Rect(x+17+(i-1)*98,562,90,46), FindingName(mark),
                info.mark == mark, info.seen != Finding.Unknown && !sampleMap)) MarkPlot(mark);
        }
        string advice = NeedsSample(selected) ? "待地面复核 · 到探头旁按 E" : "航拍仅标记外观，测土以复测为准";
        if (selected == 5 && Reviewed(5) && observations[5].RetestPercent >= 30)
            advice = "水分达标 · 黄叶留样，不自动点喷";
        bool treating = spotMission && flying;
        if (selected == TreatmentPlot)
            advice = sprayedSeconds >= SpraySeconds ? "已完成本轮点喷，重复作业已锁定" :
                treating ? "执行点喷任务 · 中断后可续喷" :
                CanTreat ? "预设植保点已复核 · 可模拟点喷" : "预设植保点 · 航拍斑点后到场复核";
        Type(x+19,612,388,42,advice,20,NeedsSample(selected) ? russet : muted);
        if (DroneButton(new Rect(x+17,657,187,52),"导航至测点",true)) GuideToSample();
        string sprayLabel = selected != TreatmentPlot ? "模拟点喷" :
            treating ? "作业中" : sprayedSeconds >= SpraySeconds ? "已点喷" :
            sprayedSeconds > 0 ? "继续点喷" : "模拟点喷";
        if (DroneButton(new Rect(x+213,657,186,52),sprayLabel,
            true, selected == TreatmentPlot && CanTreat && flight==Flight.Docked && !Weather.HoldSurvey))
            StartTreatment();

        Box(new Rect(x+20,726,378,2),pale);
        bool parked = flight == Flight.Docked;
        var track = parked ? waypoints : route;
        string sequence = "";
        int count = track.Count == 0 ? fields.Length : track.Count;
        for (int i = 0; i < count; ++i)
        {
            int id = track.Count == 0 ? SurveyPlot(i) : track[i];
            sequence += (i == 0 ? "" : " → ") + (id + 1).ToString("00");
        }
        Type(x+19,734,390,30,parked ? track.Count == 0 ? "全区预览" : "自定航线" : "本次航线",20,muted);
        Type(x+19,765,390,39,sequence,23,ink);
        if (DroneButton(new Rect(x+17,816,137,57),waypoints.Contains(selected) ? "移除航点" : "加入航点",false,parked))
            ToggleWaypoint();
        if (DroneButton(new Rect(x+161,816,86,57),"清空",false,parked && waypoints.Count>0)) waypoints.Clear();
        if (DroneButton(new Rect(x+254,816,145,57),waypoints.Count>0 ? "按序起飞" : "全区起飞",
            true,parked && !Weather.HoldSurvey))
        {
            if (waypoints.Count>0) FlyWaypoints();
            else ToggleFlight(true);
        }
    }

    // The preview uses the same plot anchors as the physical aircraft. Paths are drawn below UI.
    void DroneMap(float scale)
    {
        if (Event.current.type != EventType.Repaint || followDrone || compare) return;
        if (!dronePanel && flight == Flight.Docked) return;
        Vector2 Project(Vector3 point)
        {
            Vector3 p = lens.WorldToScreenPoint(point);
            return new Vector2(p.x, Screen.height - p.y) / scale;
        }
        var start = flight == Flight.Docked ? home : drone.position;
        var points = flight == Flight.Docked ? waypoints : route;
        int count = points.Count > 0 ? points.Count : fields.Length;
        int first = returning ? count : flying ? leg : 0;
        for (int i = first; i <= count; ++i)
        {
            Vector3 end = i == count ? home :
                fields[points.Count == 0 ? SurveyPlot(i) : points[i]].position + Vector3.up * .8f;
            if (spotMission && flying && i == leg) end = AirPoint(flightPlot) - Vector3.up * 4;
            if (lens.WorldToScreenPoint(start).z > 0 && lens.WorldToScreenPoint(end).z > 0)
            {
                Vector2 a = Project(start), b = Project(end);
                Vector2 span = b - a;
                var matrix = GUI.matrix;
                var turn = Quaternion.Euler(0,0,Mathf.Atan2(span.y,span.x)*Mathf.Rad2Deg);
                GUI.matrix = matrix * Matrix4x4.TRS(a,turn,Vector3.one);
                Box(new Rect(0,-3,span.magnitude,6),outline);
                Box(new Rect(0,-1.5f,span.magnitude,3),i==count ? paper : honey);
                GUI.matrix = matrix;
            }
            start = end;
        }
        if (flight != Flight.Docked && lens.WorldToScreenPoint(drone.position).z > 0)
        {
            var p = Project(drone.position);
            Icon(p.x-19,p.y-62,38,Symbol.Drone,ink);
        }
    }

    void DroneGuide(float w)
    {
        if (guidePlot < 0) return;
        var delta = samples[guidePlot].position - walker.transform.position;
        delta.y = 0;
        float angle = Mathf.DeltaAngle(walkAngle,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
        string turn = Mathf.Abs(angle) < 12 ? "向前" : angle < 0 ? "左转" : "右转";
        string text = NearestProbe() == guidePlot ? "按 E 复测" : $"{turn}   {delta.magnitude:0.0} m";
        var box = new Rect(w/2-175,145,350,61);
        Card(box);
        Center(box,labels[guidePlot]+" 测点   "+text,24,ink);
    }
}
