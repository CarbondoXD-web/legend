using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public sealed partial class FarmTour
{
    AnimationClipPlayable walkPose,runPose;
    Vector3 velocity;
    float verticalVelocity=-3f;
    const float JumpSpeed=5.2f;
    const float JumpGravity=18f;
    float gait,running,phase;
    Transform hands;
    readonly MeshRenderer[] arms=new MeshRenderer[2];
    bool FreeLook => view==1 && !Operating && (Driving?cabFirst:firstPerson);
    bool Looking => FreeLook && Cursor.lockState==CursorLockMode.Locked;
    int lockFrame;

    void CaptureMouse(bool capture)
    {
        if(capture && !Application.isFocused)return;
        Cursor.lockState=capture?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!capture;
        lockFrame=Time.frameCount;
    }
    void OnApplicationFocus(bool active)
    {
        if(!active && FreeLook)CaptureMouse(false);
    }
    void OnDisable()
    {
        if(FreeLook)CaptureMouse(false);
    }
    void CreateHands()
    {
        hands=new GameObject("巡田员 · 第一人称双手").transform;
        hands.SetParent(lens.transform,false);
        hands.localScale=Vector3.one*.41f;
        var material=worker.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial;
        for(int i=0;i<2;i++)
        {
            string part=i==0?"JingchuLeftArm":"JingchuRightArm";
            var obj=new GameObject(part);
            obj.transform.SetParent(hands,false);
            obj.transform.localScale=Vector3.one*.74f;
            obj.AddComponent<MeshFilter>().sharedMesh=Resources.Load<Mesh>(part);
            arms[i]=obj.AddComponent<MeshRenderer>();
            arms[i].sharedMaterial=material;
            arms[i].shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
    void SwingHands()
    {
        float wave=Mathf.Cos(phase*Mathf.PI*2);
        for(int i=0;i<2;i++)
        {
            int side=i==0?-1:1;
            float swing=side*wave*gait;
            float x=.254f-.018f*running-swing*.024f;
            float y=-.356f+gait*.161f+running*.022f+swing*(.019f+.017f*running);
            float z=.371f+swing*(.031f+.016f*running);
            arms[i].transform.SetLocalPositionAndRotation(new Vector3(side*x,y,z),
                Quaternion.Euler(-17-12*running-swing*6,-side*(21+running*10),-side*55));
        }
    }

    void Walk(Vector3 input,bool sprint,float dt,bool jump)
    {
        if(dt<=0)return;
        Vector3 direction=Quaternion.Euler(0,walkAngle,0)*input;
        if(firstPerson)worker.rotation=Quaternion.Euler(0,walkAngle,0);
        else if(direction.sqrMagnitude>.01f)
        {
            worker.rotation=Quaternion.RotateTowards(worker.rotation,Quaternion.LookRotation(direction),dt*650);
            direction*=Mathf.Clamp01(Vector3.Dot(worker.forward,direction));
        }
        var target=direction*(sprint?3.55f:1.34f);
        velocity=Vector3.MoveTowards(velocity,target,dt*(Vector3.Dot(velocity,target)<=0?17:11));
        // 着地时保持 -3 m/s 贴地；按空格起跳，空中按重力下落。
        if(walker.isGrounded && verticalVelocity<=0)
        {
            verticalVelocity=-3f;
            if(jump)verticalVelocity=JumpSpeed;
        }
        else
        {
            verticalVelocity-=JumpGravity*dt;
            if(verticalVelocity<-40)verticalVelocity=-40;
        }
        var before=walker.transform.position;
        var flags=walker.Move((velocity+Vector3.up*verticalVelocity)*dt);
        if((flags&CollisionFlags.Above)!=0 && verticalVelocity>0)verticalVelocity=0;
        if((flags&CollisionFlags.Below)!=0 && verticalVelocity<0)verticalVelocity=-3f;
        var delta=walker.transform.position-before;
        delta.y=0;
        if(!graph.IsValid())return;

        float speed=delta.magnitude/dt;
        gait=Mathf.MoveTowards(gait,Mathf.InverseLerp(.025f,.87f,speed),dt*8);
        running=Mathf.MoveTowards(running,Mathf.InverseLerp(1.43f,3.35f,speed),dt*6);
        // 以着地脚的实际行程同步步幅。跑步素材由另一只脚先着地，错开半个周期。
        float stride=Mathf.Lerp(.91f,1.91f,running);
        phase=Mathf.Repeat(phase+delta.magnitude/stride,1);
        walkPose.SetTime(phase*walk.length);
        runPose.SetTime(Mathf.Repeat(phase+.5f,1)*run.length);
        mixer.SetInputWeight(0,1-gait);
        mixer.SetInputWeight(1,gait*(1-running));
        mixer.SetInputWeight(2,gait*running);
    }
}
