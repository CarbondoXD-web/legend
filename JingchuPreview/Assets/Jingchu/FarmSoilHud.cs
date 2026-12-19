using Jingchu.Soil;
using UnityEngine;

// Drawing helpers for the existing FarmHud partial. The host owns the selection and view.
public sealed partial class FarmTour
{
    static string SoilPercent(float value) => SoilTint.HasWaterReading(value) ? value.ToString("0.#")+"%" : "待测";

    void GlobalLabels(float w,float h)
    {
        float scale=GUI.matrix.m00;
        for(int i=0;i<fields.Length;i++)
        {
            var p=lens.WorldToScreenPoint(FieldCentre(i)+Vector3.up*.23f);
            var r=new Rect(p.x/scale-99,h-p.y/scale-30,198,60);
            if(p.z<=0||r.y<140||r.yMax>h-162||r.x<10||r.xMax>w-10)continue;
            if(showSalts&&r.xMax>w-606&&r.yMax>h/2-390&&r.y<h/2+390)continue;
            bool active=i==selected;
            Box(Offset(r,5),outline,16);Box(r,active?honey:paper,16);
            Box(In(r,4),active||Hot(r)?pressed:ink,13);
            Type(r.x+16,r.y,65,60,labels[i],24,white);
            Icon(r.x+79,r.y+18,24,i==blockedPlot?Symbol.Alert:Symbol.Drop,i==blockedPlot?honey:Paint("94E9F4"));
            Type(r.x+102,r.y,81,60,SoilPercent(readings[i]),24,white,TextAnchor.MiddleRight);
            if(Tap(r))Select(i);
        }
        float left=w/2-545;
        Card(new Rect(left,148,1090,79));
        Type(left+20,154,502,59,"拖动旋转   中键平移   滚轮缩放   Tab 换田",22,ink);
        for(int i=0;i<25;i++)Box(new Rect(left+589+i*6,176,7,17),SoilTint.At(10+22*i/24f));
        Type(left+551,154,40,59,"干",21,muted);
        Type(left+752,154,40,59,"湿",21,muted);
        if(ActionButton(new Rect(left+795,157,281,58),"M",showSalts?"收起水盐":labels[selected]+" 水盐",true))showSalts=!showSalts;
    }

    bool WaterSaltPanel(float w,float h,SaltSample sample)
    {
        float x=w-577,y=h/2-338;
        Card(new Rect(x-25,y,570,739));
        float value=readings[selected];
        bool known=SoilTint.HasWaterReading(value);
        Icon(x,y+27,43,Symbol.Probe,pressed);
        Type(x+56,y+12,281,72,"水盐监测",34,ink);
        Box(new Rect(x+408,y+23,111,50),pressed,14);
        Center(new Rect(x+408,y+23,111,50),labels[selected],27,paper);

        Box(new Rect(x,y+94,520,238),sage,19);
        Icon(x+22,y+113,34,Symbol.Drop,azure);
        Type(x+66,y+104,296,52,"根区含水率",25,ink);
        Type(x+297,y+104,199,52,"0–20 cm",22,muted,TextAnchor.MiddleRight);
        Type(x+22,y+151,268,69,SoilPercent(value),48,ink);
        var status=new Rect(x+349,y+164,147,46);
        bool dry=known && value<18;
        Box(status,dry?warning:pale,13);
        Center(status,!known?"待复测":dry?"重旱":value<30?"低于目标":"已达标",22,dry?russet:ink);
        Meter(x+24,y+233,472,known?value/100:0,dry?orange:azure);
        Box(new Rect(x+22+472*.30f,y+227,4,26),ink,2);
        Type(x+23,y+260,188,52,"目标 30%",22,muted);
        string need=known?Demand(selected).ToString("0.0")+" m³":"待测";
        Type(x+184,y+260,312,52,"估算需水  "+need,23,ink,TextAnchor.MiddleRight);

        Box(new Rect(x,y+346,520,272),sage,19);
        Type(x+24,y+357,193,53,"无机盐",26,ink);
        string time=string.IsNullOrEmpty(sample.SampleTime)
            ? (sample.EcDsPerM.HasValue||sample.TotalGPerKg.HasValue?"时间待补":"未采样")
            : "采样 "+sample.SampleTime;
        Type(x+202,y+357,294,53,time,21,muted,TextAnchor.MiddleRight);
        Box(new Rect(x+24,y+415,472,2),pale);
        Type(x+24,y+422,216,53,"电导率 EC",23,ink);
        string ec=sample.EcDsPerM.HasValue?sample.EcDsPerM.Value.ToString("0.00")+" dS/m":"待检";
        Type(x+227,y+422,269,53,ec,25,sample.NeedsReview?russet:ink,TextAnchor.MiddleRight);
        Type(x+24,y+475,218,53,"总盐量",23,ink);
        string mass=sample.TotalGPerKg.HasValue?sample.TotalGPerKg.Value.ToString("0.00")+" g/kg":"待检";
        Type(x+227,y+475,269,53,mass,25,ink,TextAnchor.MiddleRight);
        var hintBox=new Rect(x+16,y+541,488,57);
        Box(hintBox,sample.NeedsReview?warning:pale,12);
        string hintText=sample.HasReference
            ? $"EC 参考 {sample.ReferenceLow:0.00}–{sample.ReferenceHigh:0.00} dS/m"
            : "EC 与总盐量独立检测";
        if(sample.NeedsReview)hintText+="  ·  建议复测";
        Center(hintBox,hintText,21,sample.NeedsReview?russet:muted);

        var button=new Rect(x,y+638,520,72);
        Tile(button,true,Hot(button));
        Center(In(button,5),"查看 "+labels[selected]+" 单田剖面",26,white);
        Icon(button.xMax-57,button.y+18,30,Symbol.Go,white);
        return Tap(button);
    }

    // Keep the location visible while the original 3D cutaway is on screen.
    int SoilLocator(out bool back)
    {
        Card(new Rect(32,155,344,269));
        int request=selected;
        for(int i=0;i<6;i++)
        {
            int id=screenPlots[i];
            var r=new Rect(52+i%3*104,176+i/3*72,95,62);
            if(id==selected||Hot(r))Box(In(r,-4),id==selected?pressed:pale,13);
            Box(r,SoilTint.At(readings[id]),10);
            Box(In(r,9),id==selected?pressed:paper,7);
            Center(r,labels[id],22,id==selected?white:ink);
            if(Tap(r))request=id;
        }
        var button=new Rect(52,331,303,65);
        Tile(button,true,Hot(button));
        Icon(81,346,30,Symbol.Plots,white);
        Type(127,330,210,61,"返回地下全局",24,white);
        back=Tap(button);
        return request;
    }
}
