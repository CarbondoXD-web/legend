using UnityEngine;

public sealed partial class FarmTour
{
    void Rain(float w,float h)
    {
        if(Weather.RainMmPerHour<=0||Event.current.type!=EventType.Repaint)return;
        int drops=climate==5?240:75;
        for(int i=0;i<drops;i++)
        {
            float t=Time.time*(1+i%4*.12f);
            Box(new Rect(Mathf.Repeat(i*487-t*120,w),Mathf.Repeat(i*119+t*980,h),2,14+i%12),
                new Color(.78f,.92f,1,.48f),1);
        }
    }
    void CyclePlan()
    {
        if(outlet>=0){status="停泵后可切换方案";return;}
        strategy=(strategy+1)%strategies.Length;
        status="当前方案 · "+strategies[strategy];
    }
    string PumpNote => outlet>=0?$"{labels[outlet]} 供水 · 已送 {delivered:0.00} m³":status;
    void AirControls(float w)
    {
        Card(new Rect(32,148,420,364));
        var weather=Weather;
        Type(55,158,376,52,$"{climates[climate]}   {weather.TemperatureC:0} °C   ·   {weather.WindMps:0} m/s",27,ink);
        Type(55,211,375,37,$"降雨 {weather.RainMmPerHour:0} mm/h    ET₀ {weather.ReferenceEtMmPerDay:0.#} mm/日",21,muted);
        double? hours=zone.HoursUntilTrigger(readings[selected],weather);
        string when=!hours.HasValue?"当前天气无需补水":hours<=0?"已到补水线":$"{hours:0.0} 小时后到补水线";
        Type(55,253,372,40,labels[selected]+"   "+when,21,pressed);
        if(ActionButton(new Rect(49,302,186,60),"Y","换天气",false))NextWeather();
        if(ActionButton(new Rect(247,302,187,60),"H","+"+WeatherHours+" h",false))AdvanceWeather();
        if(ActionButton(new Rect(49,375,385,63),"L",returning?"返航中":flying?"结束作业并返航":"六田巡检",!weather.HoldSurvey && !returning))ToggleFlight(true);
        int scanned=0;
        foreach(var obs in observations)if(obs.Hotspot.HasValue)scanned++;
        string flag=NeedsSample(selected)?"待复测":observations[selected].RetestPercent.HasValue?"已复测":
            observations[selected].Hotspot.HasValue?"已巡检":"未巡检";
        Type(55,447,374,45,$"采样 {scanned}/6     {labels[selected]}  ·  {flag}",22,muted);

        float x=w-451;
        Card(new Rect(x,148,419,compare?685:157));
        if(ActionButton(new Rect(x+15,164,389,65),"T",compare?"收起配水":$"配水管理   {tank:0.00} m³",compare))compare=!compare;
        Type(x+20,237,378,48,PumpNote,21,ink,TextAnchor.MiddleCenter);
        if(!compare)return;
        WaterPlan(x+13,293);
        if(ActionButton(new Rect(x+15,694,192,57),"B",strategies[strategy],false))CyclePlan();
        if(ActionButton(new Rect(x+215,694,189,57),"P",outlet>=0?"停泵":"配水"))ToggleWater(false);
        if(ActionButton(new Rect(x+15,759,192,55),"I","单田灌溉",false))ToggleWater(true);
        if(ActionButton(new Rect(x+215,759,189,55),"X","疏通",selected==blockedPlot))Repair();
    }
    void PilotControls(float w,float h)
    {
        float x=view==0?w/2-300:32,y=view==0?h-145:149;
        Card(new Rect(x,y,600,111));
        if(ActionButton(new Rect(x+15,y+19,239,69),"J",combine.Automatic?"暂停作业":"自动收割"))
            combine.TogglePilot(selected,fields[selected].position);
        Type(x+271,y+12,319,42,combine.PilotNote,22,ink);
        Type(x+271,y+54,319,40,$"已收 {combine.CutCells*.375f:0.0} m²   ·   空格刹停",19,muted);
    }
    void SoilControls(float w,float h)
    {
        if(detail)
        {
            int next=SoilLocator(out bool back);
            if(next!=selected)Select(next);
            if(back)ShowDetail(false);
            Card(new Rect(32,454,344,244));
            Type(51,462,310,47,$"{labels[selected]}  ·  {SoilPercent(readings[selected])}    {tank:0.00} m³",24,ink);
            Type(51,510,310,33,PumpNote,19,muted);
            if(ActionButton(new Rect(49,554,309,58),"X",blockedPlot==selected?"疏通支管":"支管畅通",blockedPlot==selected))Repair();
            if(ActionButton(new Rect(49,620,309,58),"I",outlet>=0?"停泵":"单田灌溉"))ToggleWater(true);
            return;
        }
        int id=SoilMap(w,h,blockedPlot);
        if(selected!=id)Select(id);
        if(WaterSaltPanel(w,h,salts[selected]))ShowDetail(true);
        float x=w/2-880,y=h-144;
        Card(new Rect(x,y,1760,108));
        Type(x+24,y+10,443,41,$"{climates[climate]}   ·   余水 {tank:0.00} m³",24,ink);
        Type(x+24,y+49,445,42,PumpNote,21,muted);
        if(ActionButton(new Rect(x+471,y+15,214,71),"Y","换天气",false))NextWeather();
        if(ActionButton(new Rect(x+698,y+15,189,71),"H","+"+WeatherHours+" h",false))AdvanceWeather();
        if(ActionButton(new Rect(x+900,y+15,190,71),"X","疏通",selected==blockedPlot))Repair();
        if(ActionButton(new Rect(x+1103,y+15,191,71),"I","单田灌溉",false))ToggleWater(true);
        if(ActionButton(new Rect(x+1307,y+15,221,71),"B",strategies[strategy],false))CyclePlan();
        if(ActionButton(new Rect(x+1541,y+15,196,71),"P",outlet>=0?"停泵":"配水"))ToggleWater(false);
    }
}
