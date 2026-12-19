using Jingchu.Harvest;
using UnityEngine;
using V2=System.Numerics.Vector2;

public sealed partial class FarmCombine
{
    public bool Automatic { get; private set; }
    public string PilotNote { get; private set; }="选田后从车库出发";
    readonly int[] passes=new int[6];
    GuidePath route,returnRoute;
    float progress;
    int field;
    bool reverse;
    const float Radius=3.55f;
    static V2 XZ(Vector3 v)=>new V2(v.x,v.z);
    V2 Axle => XZ(transform.position+.94f*transform.forward);
    V2 Direction => XZ(transform.forward);
    string PlotName => "A0"+(field+1);

    // Start with the inner rows. Field hardware limits the last metres of each pass.
    public void TogglePilot(int id,Vector3 centre)
    {
        if(Automatic){Park();PilotNote="自动暂停 · J 续行";return;}
        if(Mathf.Abs(Speed)>.05f){PilotNote="请先刹停";return;}
        var dock=new V2(-10.5f,27.66f);
        if(V2.Distance(Axle,dock)<.35f && Direction.Y<-.99f)
        {
            field=id;
            var heading=centre.z>0?-V2.UnitY:V2.UnitY;
            if(!HarvestRows.TryLayout(XZ(centre)-2*heading,heading,13.33f,14.5f,3.73f,.35f,Radius,1,
                out var rows,out string reason,true)){PilotNote=reason;return;}
            HarvestRows.TryLayout(XZ(centre)-2*heading,heading,15,14.5f,3.73f,.35f,Radius,1,
                out var outer,out _,true);
            var lanes=new[]{rows[1],rows[2],rows[0],rows[3],outer[0],outer[outer.Length-1]};
            // At the south fence there is no space for a tight U-turn. Leave that strip to the driver.
            while(passes[id]<lanes.Length && centre.z<0 && Mathf.Abs(lanes[passes[id]].start.X-dock.X)<2*Radius)
                passes[id]++;
            if(passes[id]>=lanes.Length){PilotNote=PlotName+" 可达行已收 · 手动补边";return;}
            var row=lanes[passes[id]];
            float Free(float x,float z,float halfX,float halfZ) =>
                HarvestRows.StraightClearance(row.start,row.end,XZ(centre)+heading*z+V2.UnitX*x,
                    new V2(halfX,halfZ),2.095f,2.43f,3.515f);
            float clear=Mathf.Min(Free(0,7.18f,.85f,.36f),Free(-7.17f,0,.2f,.2f),Free(7.17f,0,.2f,.2f),
                Free(-7.17f,6.47f,.125f,.125f),Free(6.86f,6.96f,.53f,.05f));
            bool shift=Mathf.Abs(row.start.X-dock.X)<2*Radius;
            float road=centre.z<0?-20.25f:shift?19.65f:centre.x<0?20.1f:21.1f;
            V2[] corners={dock,new V2(dock.X,shift?22.45f:road),new V2(row.start.X,road),
                row.start+heading*(clear-.15f)};
            route=new GuidePath(corners,Radius);
            System.Array.Reverse(corners);
            returnRoute=new GuidePath(corners,Radius);
            progress=0;reverse=false;
        }
        if(route==null || !route.CanRejoin(progress,Axle,reverse?-Direction:Direction,.45f,16))
        {
            PilotNote="偏离路线 · 请回库对正";
            return;
        }
        Automatic=true;
        PilotNote=PlotName+(reverse?" 倒车回库":" 自动转场");
    }

    public void RunAutomatic(float dt)
    {
        if(!Automatic)return;
        V2 pos=Axle;
        progress=route.ProjectForward(pos,progress,Mathf.Abs(Speed)*dt+.28f);
        float left=route.Length-progress;
        if(left<.08f)
        {
            Move(0,0,true,dt);
            if(Mathf.Abs(Speed)>.01f)return;
            if(!reverse)
            {
                Cutting=false;reverse=true;progress=0;route=returnRoute;
                PilotNote=PlotName+" 收起割台";
            }
            else
            {
                passes[field]++;
                Park();route=null;
                PilotNote=PlotName+" 已回库 · J 下一行";
            }
            return;
        }
        bool lower=!reverse && left+Mathf.Abs(route.PointAt(route.Length).Y)<21.7f;
        Cutting=lower;
        if(reverse&&header.localPosition.y<.27f){Move(0,0,true,dt);return;}
        var goal=route.PointAt(progress+1.45f);
        if(V2.Distance(pos,route.PointAt(progress))>.85f ||
           !RearSteering.TryPursuit(true,Direction,goal-pos,Wheelbase,37,out double angle,out double curve,reverse))
        {
            Park();PilotNote="偏离路线 · 请接管";return;
        }
        float cruise=reverse?2.1f:lower?2.45f:3.4f;
        float speed=(float)RearSteering.SpeedLimit(cruise,curve,left,1.25,3.4,.15);
        // Slow before entering bends so the physical rear wheels have time to turn.
        if(V2.Distance(goal,route.PointAt(progress)+Direction*(reverse?-1.45f:1.45f))>.14f)
            speed=Mathf.Min(speed,1.48f);
        Move(reverse?-speed:speed,-(float)angle,false,dt);
        if(Blocked){Automatic=false;PilotNote="前方受阻 · 等待接管";return;}
        PilotNote=PlotName+(reverse?" 倒车回库":lower?" 对行收割":" 自动转场");
    }
}
