using System;
using System.Collections.Generic;
using Jingchu.Irrigation;
using Jingchu.Soil;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class FarmTour
{
    // Discussion preview. One model for the terminal, overhead map and cutaway.
    readonly RootZone zone=new RootZone(202.5,.2,1,32,10,2d/22);
    readonly FieldObservation[] observations=new FieldObservation[6];
    readonly SaltSample[] salts={
        new SaltSample("08:15",.9f,null,.5f,2),default,
        new SaltSample("08:25",1.2f,.8f,.5f,2),default,
        new SaltSample("08:40",null,null),new SaltSample("08:45",2.8f,1.65f,.5f,2)
    };
    readonly string[] climates={"晴天","阴天","高温","极端干旱","小雨","暴雨"};
    readonly string[] strategies={"固定顺序","缺水优先","分步均衡","精细均衡"};
    const double InitialWater=4.8,Flow=12;
    double tank=InitialWater;
    double[] quota;
    double startReading,delivered;
    int outlet=-1,blockedPlot=2;
    int strategy=1,climate;
    string status="选择田块查看水盐";
    bool detail;
    FieldWeather Weather => FieldWeather.FromPreset((WeatherPreset)climate);
    readonly List<Renderer>[] beds=new List<Renderer>[6];
    readonly List<Renderer> strata=new List<Renderer>();
    MaterialPropertyBlock tint;
    Light sun;
    float sunlight;
    readonly LineRenderer[] jets=new LineRenderer[8];

    void InitPreview()
    {
        sun=RenderSettings.sun;
        if(!sun)sun=FindAnyObjectByType<Light>();
        if(sun)sunlight=sun.intensity;
        tint=new MaterialPropertyBlock();
        foreach(var r in profile.GetComponentsInChildren<MeshRenderer>(true))
            if(r.name=="Panel_0"||r.name=="Panel_1"||r.name=="Panel_2"||r.name=="下层土壤"||r.name=="根层土壤")
                strata.Add(r);
        for(int i=0;i<6;i++)
        {
            beds[i]=new List<Renderer>();
            foreach(var r in fields[i].GetComponentsInChildren<MeshRenderer>(true))
                if(r.name=="种植床"||r.name=="Low_Poly_Corn_Field"||r.name=="Low_Poly_Corn_Field_0")
                    beds[i].Add(r);
        }
        for(int i=0;i<jets.Length;i++)
        {
            var jet=new GameObject("喷灌水束").AddComponent<LineRenderer>();
            jet.transform.SetParent(surface.transform,false);
            jet.sharedMaterial=flowIndicator.GetComponent<Renderer>().sharedMaterial;
            jet.startWidth=.05f;jet.endWidth=.018f;jet.positionCount=13;
            jet.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            jet.enabled=false;jets[i]=jet;
        }
        BuildUnderground();
        ResetWater();
    }
    void ResetWater()
    {
        StopPump("水量 4.8 m³ · A03 支管待检");
        tank=InitialWater;blockedPlot=2;climate=0;strategy=1;
        ResetDrone();
        for(int i=0;i<6;i++)
        {
            readings[i]=initial[i];
            observations[i]=new FieldObservation(readings[i],DateTimeOffset.UtcNow);
            TintField(i);
        }
        obstruction.SetActive(selected==blockedPlot);
        if(sun)sun.intensity=sunlight;
    }
    void TintField(int id)
    {
        foreach(var bed in beds[id])SoilTint.Apply(bed,readings[id],tint);
        PaintSoil(soilFaces[id],SoilTint.At(readings[id]));
        if(detail&&selected==id)UpdateSoil();
    }
    void UpdateSoil()
    {
        if(sectionBed)SoilTint.Apply(sectionBed,readings[selected],tint);
        foreach(var r in strata)SoilTint.Apply(r,readings[selected],tint);
    }
    void ShowDetail(bool show)
    {
        detail=show;profile.SetActive(show);
        underground.SetActive(!show);
        if(show)UpdateProfile();
    }
    void Repair()
    {
        if(selected!=blockedPlot){status=blockedPlot<0?"全部支管畅通":"请先选择 A03";return;}
        blockedPlot=-1;obstruction.SetActive(false);
        status="A03 已疏通 · 可试灌复测";
    }
    void NextWeather()
    {
        climate=(climate+1)%climates.Length;
        if(sun)sun.intensity=sunlight*(float)(1.09-.6*Weather.CloudCover);
        if(Weather.HoldSurvey)Recall("风雨停飞");
        if(Weather.HoldSprinklers)StopPump("风雨停灌 · 无人机返航");
        else status=climates[climate]+" · 可推进天气模拟";
    }
    int WeatherHours => Weather.RainMmPerHour>0?1:24;
    void AdvanceWeather()
    {
        if(outlet>=0){status="请先停止供水";return;}
        for(int i=0;i<6;i++)
        {
            readings[i]=(float)zone.Advance(readings[i],Weather,WeatherHours*3600).moisturePercent;
            TintField(i);
        }
        status=climates[climate]+" · 已推进 "+WeatherHours+" 小时";
    }
    double[] Plan(int mode)
    {
        var demand=new double[6];
        for(int i=0;i<6;i++)demand[i]=Demand(i);
        return WaterAllocation.Allocate(demand,tank,(AllocationStrategy)mode);
    }
    void ToggleWater(bool single)
    {
        if(outlet>=0){StopPump("已停泵 · 保留已送水量");return;}
        if(Weather.HoldSprinklers){status="风雨停灌";return;}
        if(tank<=.00001){status="本轮水量已用完";return;}
        quota=single?new double[6]:Plan(strategy);
        if(single)quota[selected]=Math.Min(tank,Demand(selected));
        NextOutlet();
    }
    void NextOutlet()
    {
        int next=-1;
        for(int i=0;i<6;i++)
            if(quota[i]>.00001 && (next<0||strategy!=0&&readings[i]<readings[next]))next=i;
        if(next<0 || tank<=.00001){StopPump("本次配水结束");return;}
        if(next==blockedPlot){StopPump("A03 无流量 · 请先疏通");return;}
        outlet=next;startReading=readings[next];delivered=0;
        status=labels[next]+" 供水中";
    }
    void StopPump(string message)
    {
        outlet=-1;status=message;
        foreach(var jet in jets)jet.enabled=false;
        flowIndicator.gameObject.SetActive(false);
    }
    void TickPreview()
    {
        if(outlet>=0)
        {
            int id=outlet;
            var metered=PumpMath.Measure(quota[id],tank,Flow,PumpMath.DurationSeconds(tank,Flow),
                Math.Min(Time.deltaTime,.1f)*120,Weather);
            delivered+=metered.volumeM3;
            tank=Math.Max(0,tank-metered.volumeM3);
            quota[id]-=metered.volumeM3;
            readings[id]=(float)zone.EstimatePercent(startReading,delivered);
            TintField(id);
            if(quota[id]<.00001||tank<.00001)NextOutlet();
        }
        flowIndicator.gameObject.SetActive(detail&&outlet==selected);
        if(outlet<0||view==2)return;
        for(int i=0;i<jets.Length;i++)
        {
            var jet=jets[i];jet.enabled=true;
            int side=i<4?1:-1;
            var start=fields[outlet].position+new Vector3(7.17f*side,1.52f,0);
            var end=fields[outlet].position+new Vector3(side*(1.1f+.75f*Mathf.Sin(Time.time*2)),.36f,(i%4-1.5f)*3.5f);
            for(int j=0;j<13;j++)
            {
                float t=j/12f;
                jet.SetPosition(j,Vector3.Lerp(start,end,t)+Vector3.up*(7*t*(1-t)));
            }
        }
    }

    void PreviewKeys(Keyboard kb)
    {
        if(Driving&&view==1)return;
        if(kb.pKey.wasPressedThisFrame)ToggleWater(false);
        if(kb.iKey.wasPressedThisFrame)ToggleWater(true);
        if(kb.xKey.wasPressedThisFrame)Repair();
        if(kb.yKey.wasPressedThisFrame)NextWeather();
        if(kb.hKey.wasPressedThisFrame)AdvanceWeather();
        if(kb.bKey.wasPressedThisFrame)CyclePlan();
        DroneKeys(kb);
        if(kb.lKey.wasPressedThisFrame)ToggleFlight(true);
        if(kb.backspaceKey.wasPressedThisFrame)ResetWater();
        if(view==2)
        {
            if(kb.escapeKey.wasPressedThisFrame){if(detail)ShowDetail(false);else showSalts=false;}
            if(!detail && kb.mKey.wasPressedThisFrame)showSalts=!showSalts;
            if(kb.enterKey.wasPressedThisFrame)ShowDetail(!detail);
        }
    }
}
