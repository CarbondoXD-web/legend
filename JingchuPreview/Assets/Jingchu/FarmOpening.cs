using UnityEngine;

public sealed partial class FarmTour
{
    bool opening;
    float openingTime;

    void FrameOpening()
    {
        float t=Mathf.SmoothStep(0,1,openingTime/11f);
        var actor=walker.transform.position+Vector3.up*.95f;
        var center=Vector3.Lerp(focus,actor,1-(1-t)*(1-t));
        // 下降时绕到两块田之间的通道上方，避开近处的玉米。
        float aisle=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.30f,.78f,t));
        float arrival=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.80f,1,t));
        float angle=Mathf.Lerp(28,-27,t)-43*aisle+49*arrival;
        float tilt=Mathf.Lerp(38,30,t)-22*arrival;
        var orbit=Quaternion.Euler(tilt,angle,0);
        // 按比例拉近，接近人物时减速。将主体留在菜单右侧。
        float radius=3.2f*Mathf.Pow(24,1-t);
        lens.fieldOfView=46;
        float offset=.29f*radius*Mathf.Tan(23*Mathf.Deg2Rad)*Mathf.Min(lens.aspect,2);
        lens.transform.SetPositionAndRotation(center+orbit*new Vector3(-offset,0,-radius),orbit);
    }

    static readonly string[] introductions={
        "派无人机巡田，比较配水方案",
        "查看土壤探头，驾驶收割机",
        "观察作物根系，查找管道堵点"
    };
    void OpeningMenu(float w,float h)
    {
        float x=w*.055f,y=h*.5f-350;
        Card(new Rect(x,y,552,554),false,40);
        Icon(x+45,y+40,92,Symbol.Logo,white);
        Type(x+156,y+27,382,103,"水润荆楚",84,ink);
        Type(x+160,y+124,368,45,"智 慧 灌 溉 示 范 区",27,muted);
        Box(new Rect(x+40,y+193,472,3),pale);
        for(int i=0;i<3;i++)
        {
            var row=new Rect(x+21,y+211+i*108,510,102);
            if(Hot(row))Box(row,sage,20);
            Box(new Rect(row.x+19,row.y+17,68,68),i==1?jade:sage,21);
            Icon(row.x+32,row.y+30,42,(Symbol)(i+1),i==1?white:ink);
            Type(row.x+108,row.y+4,290,47,modes[i],30,ink);
            Type(row.x+109,row.y+48,343,41,introductions[i],23,muted,TextAnchor.MiddleLeft,false);
            Keycap(row.x+440,row.y+48,(i+1).ToString(),42);
            if(Tap(row))SwitchView(i);
        }
        var start=new Rect(x,y+588,552,110);
        Card(start,true,32);
        if(Hot(start))Box(In(start,4),new Color(1,1,1,.15f),28);
        Keycap(start.x+38,start.center.y-4,"回车",59);
        Center(Offset(start,-3),"开始巡田",42,Paint("563611"));
        Icon(start.xMax-82,start.y+31,40,Symbol.Go,ochre);
        if(Tap(start))SwitchView(1);
    }
}
