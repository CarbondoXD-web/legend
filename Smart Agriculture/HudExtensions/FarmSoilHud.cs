using Jingchu.Soil;
using UnityEngine;

// Drawing helpers for the existing FarmHud partial. The host owns the selection and view.
public sealed partial class FarmTour
{
    static string SoilPercent(float value) => SoilTint.HasWaterReading(value) ? value.ToString("0.#")+"%" : "待测";

    static void RootFan(float x,float y)
    {
        if(Event.current.type!=EventType.Repaint)return;
        var saved=GUI.matrix;
        var local=saved*Matrix4x4.Translate(new Vector3(x,y,0));
        var root=new Color(1,.86f,.57f,.85f);
        Box(new Rect(x-1.5f,y,3,29),root,2);
        for(int side=-1;side<=1;side+=2)
        {
            GUI.matrix=local*Matrix4x4.Rotate(Quaternion.Euler(0,0,42*side));
            Box(new Rect(-1.5f,0,3,33),root,2);
            GUI.matrix=local*Matrix4x4.Rotate(Quaternion.Euler(0,0,21*side));
            Box(new Rect(-1,0,2,24),root,1);
        }
        GUI.matrix=saved;
    }

    void SoilBed(Rect r,int id)
    {
        float value=readings[id];
        Color soil=SoilTint.At(value);
        Color shade=Color.Lerp(soil,Paint("241917"),.42f);
        Color text=value>20 && SoilTint.HasWaterReading(value)?paper:Paint("261609");
        bool chosen=id==selected;
        if(chosen||Hot(r))
        {
            Box(In(r,-7),chosen?pressed:muted,20);
            Box(In(r,-4),chosen?honey:paper,17);
        }
        Box(r,shade,14);
        var top=r;top.height-=37;
        Box(top,soil,14);
        // Furrows on the surface and a continuous cut edge beneath them.
        for(int row=0;row<6;row++)
        {
            float y=r.y+8+row*22;
            Box(new Rect(r.x+7,y,r.width-14,8),new Color(.15f,.06f,.01f,.07f),4);
            Box(new Rect(r.x+7,y+8,r.width-14,3),new Color(1,.94f,.75f,.11f),2);
        }
        Box(new Rect(r.x,r.yMax-41,r.width,18),Color.Lerp(soil,shade,.52f));
        for(int j=0;j<4;j++)RootFan(r.x+43+j*82,r.yMax-40);
        var label=new Rect(r.x+20,r.y+29,98,47);
        Box(label,chosen?pressed:paper,13);
        Center(label,labels[id],27,chosen?white:ink);
        Icon(r.x+27,r.y+88,30,Symbol.Drop,text);
        Type(r.x+65,r.y+81,125,43,"含水率",22,text);
        Type(r.x+135,r.y+23,r.width-155,102,SoilPercent(value),49,text,TextAnchor.MiddleRight);
    }

    // Draw the six plots in the terminal's order. A blocked branch is an input, not a moisture inference.
    int SoilMap(float w,float h,int blockedPlot)
    {
        float x=w/2-848,y=h/2-370;
        Card(new Rect(x-32,y,1760,740));
        Icon(x,y+27,43,Symbol.Layers,pressed);
        Type(x+57,y+12,241,72,"地下全局图",34,ink);
        Type(x+340,y+14,768,68,"北侧在上   ·   点击田块查看根区水盐",23,muted,TextAnchor.MiddleRight);
        Box(new Rect(x+1143,y+26,2,681),pale);
        Box(new Rect(x,y+94,1112,538),Paint("DDE4CC"),21);
        float trunk=y+363;
        int request=selected;
        for(int i=0;i<6;i++)
        {
            int id=screenPlots[i];
            float cx=x+204+i%3*352;
            var r=new Rect(cx-166,y+(i<3?113:429),332,184);
            SoilBed(r,id);
            if(Tap(r))request=id;

            bool blocked=id==blockedPlot;
            float branch=i<3?trunk-70:trunk;
            Box(new Rect(cx-9,branch,18,70),ink,5);
            Box(new Rect(cx-6,branch,12,70),blocked?orange:azure,4);
            float cy=trunk+(i<3?-36:36);
            Box(new Rect(cx-16,cy-16,32,32),blocked?russet:ink,16);
            Box(new Rect(cx-11,cy-11,22,22),blocked?honey:paper,11);
            Box(new Rect(cx-(blocked?8:2),cy-(blocked?2:8),blocked?16:4,blocked?4:16),blocked?russet:pressed,2);
            if(blocked)
            {
                var warn=new Rect(cx+24,cy-18,136,36);
                Box(warn,warning,10);
                Icon(warn.x+9,cy-12,24,Symbol.Alert,russet);
                Type(warn.x+40,warn.y,95,36,"支管堵塞",21,russet);
            }
        }
        Box(new Rect(x+90,trunk-12,835,24),ink,10);
        Box(new Rect(x+90,trunk-9,832,18),azure,8);
        Box(new Rect(x+97,trunk-6,818,5),Paint("87E2EB"),3);
        for(int c=0;c<3;c++)
        {
            float cx=x+204+c*352;
            Box(new Rect(cx-18,trunk-16,36,32),ink,7);
            Box(new Rect(cx-14,trunk-12,28,24),paper,5);
            Box(new Rect(cx-8,trunk-8,16,16),azure,8);
        }
        var inlet=new Rect(x+18,trunk-23,135,46);
        Box(inlet,ink,13);Center(inlet,"配水主管",22,paper);
        Type(x,y+642,182,67,"土色与含水率",24,ink);
        Type(x+192,y+642,138,67,"干  10%",22,muted);
        for(int i=0;i<44;i++)
            Box(new Rect(x+284+i*10,y+665,11,22),SoilTint.At(10+22*i/43f));
        Type(x+741,y+642,144,67,"32%  湿",22,muted);
        Type(x+853,y+642,257,67,"水盐数据均为模拟",22,muted,TextAnchor.MiddleRight);
        return request;
    }

    bool WaterSaltPanel(float w,float h,SaltSample sample)
    {
        float x=w/2+328,y=h/2-370;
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
