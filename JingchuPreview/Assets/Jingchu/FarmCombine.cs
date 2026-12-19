using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class FarmCombine : MonoBehaviour
{
    public const float Front=.685f,Rear=.48f;
    public const int PlantLayer=8;
    public BoxCollider body,blade;
    public Transform[] wheels,steer;
    public Transform seat,header,reel,canopy;
    public Renderer backWall;
    public bool Cutting {get;private set;}
    public float Speed {get;private set;}
    public bool NeedHeader {get;private set;}
    public bool Blocked {get;private set;}
    public int CutCells {get;private set;}
    public MaizePatch[] patches;
    float steering,interval;
    const float Wheelbase=2.31f;

    public bool CanBoard(Vector3 pos)
    {
        var p=transform.InverseTransformPoint(pos);
        return Mathf.Abs(p.x)<2.94f && p.z>-2.76f && p.z<4.85f &&
            !Physics.Linecast(pos+Vector3.up*1.43f,seat.position+Vector3.up*.53f,1);
    }
    public bool ExitPoint(out Vector3 pos)
    {
        foreach(float side in new[]{-1f,1f})
        {
            pos=transform.TransformPoint(new Vector3(side*2.082f,.035f,-.09f));
            if(!Physics.CheckCapsule(pos+Vector3.up*.36f,pos+Vector3.up*1.44f,.35f,1|(1<<PlantLayer)))return true;
        }
        pos=default;
        return false;
    }
    public void Park()
    {
        Automatic=false;
        Speed=0;steering=0;
        foreach(var wheel in steer)wheel.localRotation=Quaternion.identity;
        Cutting=false;
        Blocked=false;NeedHeader=false;
        header.localPosition=Vector3.up*.275f;
    }
    public void ShowBay(bool inCab)
    {
        var p=canopy.parent.InverseTransformPoint(transform.position);
        bool cutAway=inCab && Mathf.Abs(p.x)<7 && p.z>-12;
        if(canopy.gameObject.activeSelf==cutAway)canopy.gameObject.SetActive(!cutAway);
        backWall.enabled=!cutAway;
    }
    static bool Hits(BoxCollider box,Vector3 pos,Quaternion rot,int mask)
        => Physics.CheckBox(pos+rot*box.center,box.size*.5f,rot,mask,QueryTriggerInteraction.Ignore);

    public void ToggleHeader()
    {
        if(Automatic)PilotNote="割台接管 · 已转手动";
        Automatic=false;
        Cutting=!Cutting;
    }
    public void Drive(Keyboard kb)
    {
        if(kb.gKey.wasPressedThisFrame)ToggleHeader();
        int throttle=(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0);
        int turn=(kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0);
        if(Automatic && throttle==0 && turn==0 && !kb.spaceKey.isPressed)
        {
            RunAutomatic(Mathf.Min(Time.deltaTime,.08f));
            return;
        }
        if(Automatic)PilotNote="已接管 · 手动驾驶";
        Automatic=false;
        Advance(throttle,turn,kb.spaceKey.isPressed,Mathf.Min(Time.deltaTime,.08f));
    }
    public void Advance(int throttle,int turn,bool stop,float dt)
        => Move(throttle*(throttle<0?2.1f:Cutting?2.45f:5.8f),turn*37,stop,dt);

    void Move(float target,float degrees,bool stop,float dt)
    {
        float rise=Mathf.MoveTowards(header.localPosition.y,Cutting?0:.275f,dt*.62f);
        header.localPosition=Vector3.up*rise;
        if(Cutting)reel.Rotate(Vector3.right,dt*202,Space.Self);
        bool brake=stop||target*Speed<0;
        Speed=Mathf.MoveTowards(Speed,brake?0:target,dt*(brake?7.4f:Mathf.Abs(target)<Mathf.Abs(Speed)?3.4f:2.55f));
        steering=Mathf.MoveTowards(steering,degrees,dt*91);
        foreach(var wheel in steer)wheel.localRotation=Quaternion.Euler(0,-steering,0);
        float distance=Speed*dt;
        Blocked=false;NeedHeader=false;
        if(Mathf.Abs(distance)<.00001f)return;
        // 以后轮转向、前轴为基准，分小步检查车身和宽割台的扫掠范围。
        int steps=Mathf.CeilToInt(Mathf.Abs(distance)/.095f);
        float ds=distance/steps;
        float yaw=ds*Mathf.Tan(steering*Mathf.Deg2Rad)/Wheelbase*Mathf.Rad2Deg;
        for(int i=0;i<steps;i++)
        {
            var rot=transform.rotation*Quaternion.Euler(0,yaw,0);
            var next=transform.position+transform.forward*.94f+transform.rotation*Quaternion.Euler(0,yaw*.5f,0)*Vector3.forward*ds-rot*Vector3.forward*.94f;
            // 车场地坪比田间路面高 23 mm，土垄再略高。按两轴所在位置过渡。
            int crops=1<<PlantLayer;
            float height=next.z>=20.9f?.023f:0;
            foreach(var axle in wheels)
                if(Physics.CheckSphere(axle.position,.12f,crops))height+=.021f;
            next.y=Mathf.MoveTowards(transform.position.y,height,Mathf.Abs(ds)*.105f);
            if(ds>0 && (!Cutting || rise>.05f))
                NeedHeader=Hits(blade,next,rot,crops);
            if(NeedHeader || Hits(body,next,rot,1) || Hits(blade,next,rot,1) ||
                (ds<0 && Hits(body,next,rot,crops) && !Hits(body,transform.position,transform.rotation,crops)))
            {
                Blocked=true;
                Speed=0;
                break;
            }
            transform.SetPositionAndRotation(next,rot);
            for(int j=0;j<wheels.Length;j++)
                wheels[j].Rotate(Vector3.right,ds/(j<2?Front:Rear)*Mathf.Rad2Deg,Space.Self);
            if(!Cutting||ds<0||rise>.05f)continue;
            interval+=ds;
            if(interval<.11f)continue;
            interval=0;
            var center=transform.TransformPoint(new Vector3(0,0,2.91f));
            foreach(var patch in patches)
                if((center-patch.transform.position).sqrMagnitude<33)
                    CutCells+=patch.Cut(transform);
        }
    }
}
