using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Animations;
using UnityEngine.Playables;

public sealed partial class FarmTour : MonoBehaviour
{
    public GameObject surface, profile;
    public Camera lens;
    public Transform[] fields, samples, crops;
    public Transform drone, worker, sectionCrop;
    public CharacterController walker;
    public Transform[] rotors;
    public Vector3 home;
    public GameObject obstruction;
    public Transform flowIndicator;
    public AnimationClip walk, idle, run, seated;
    public Transform terminal;
    public FarmCombine combine;
    readonly int[] screenPlots={3,4,5,0,2,1};
    public Material male, female;
    public Animator animator;
    public int selected=2;
    public int view;
    public Vector3 focus = new Vector3(0,1,2);
    public float yaw=-6, pitch=43, distance=78;

    readonly string[] labels = { "A01", "A02", "A03", "A04", "A05", "A06" };
    static readonly float[] initial = { 15, 23, 12, 28, 19, 31 };
    readonly float[] readings = (float[])initial.Clone();
    readonly string[] modes = { "空中巡田", "地面作业", "地下总览" };
    float walkAngle=-1, elevation=9, sectionAngle, sectionHeight=12, sectionDistance=9;
    bool flying;
    float readoutUntil;
    bool firstPerson;
    bool compare;
    PlayableGraph graph;
    AnimationMixerPlayable mixer;
    Transform sectionPlant;
    Renderer sectionBed;
    Font font;
    GUIStyle normal;
    void Start()
    {
        FarmFieldAccess.Apply(walker);
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei UI","Microsoft YaHei","HarmonyOS Sans SC","SimHei","Arial"},32);
        if(animator && walk && idle && run && seated)
        {
            animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            graph=PlayableGraph.Create("巡田员");
            mixer=AnimationMixerPlayable.Create(graph,4);
            var output=AnimationPlayableOutput.Create(graph,"工作动作",animator);
            output.SetSourcePlayable(mixer);
            graph.Connect(AnimationClipPlayable.Create(graph,idle),0,mixer,0);
            walkPose=AnimationClipPlayable.Create(graph,walk);
            runPose=AnimationClipPlayable.Create(graph,run);
            walkPose.SetSpeed(0);
            runPose.SetSpeed(0);
            graph.Connect(walkPose,0,mixer,1);
            graph.Connect(runPose,0,mixer,2);
            graph.Connect(AnimationClipPlayable.Create(graph,seated),0,mixer,3);
            mixer.SetInputWeight(0,1);
            graph.Play();
        }
        parkedRotation = drone.rotation;
        InitPreview();
        CreateBoard();
        CreateHands();
        SwitchView(0);
    }
    void OnDestroy()
    {
        if(hands)Destroy(hands.gameObject);
        if(underground)Destroy(underground);
        foreach(var mesh in cutMeshes)Destroy(mesh);
        if(graph.IsValid()) graph.Destroy();
        if(font) Destroy(font);
    }
    public void Select(int index)
    {
        selected=index;
        if(view==2 && detail) UpdateProfile();
    }
    void UpdateProfile()
    {
        obstruction.SetActive(selected==blockedPlot);
        if(sectionPlant) Destroy(sectionPlant.gameObject);
        sectionPlant=Instantiate(crops[selected],sectionCrop,false);
        sectionPlant.localPosition=Vector3.zero;
        var baseSlab=sectionPlant.GetComponentInChildren<MeshRenderer>();
        foreach (var r in sectionPlant.GetComponentsInChildren<MeshRenderer>())
            if(r.name=="Low_Poly_Corn_Field"||r.name=="Low_Poly_Corn_Field_0")baseSlab=r;
        Vector3 size=baseSlab.bounds.size;
        sectionPlant.localScale=new Vector3(5.98f/size.x,.88f,2.77f/size.z);
        var bed=baseSlab.bounds;
        sectionBed=baseSlab;
        var soilTop=sectionCrop.position+Vector3.back*.065f;
        sectionPlant.position+=soilTop-new Vector3(bed.center.x,bed.min.y,bed.center.z);
        UpdateSoil();
    }
    public void ToggleSkin()
    {
        var skin=worker.GetComponentInChildren<SkinnedMeshRenderer>();
        skin.sharedMaterial=skin.sharedMaterial==male?female:male;
        foreach(var arm in arms)arm.sharedMaterial=skin.sharedMaterial;
    }
    public bool Driving {get;private set;}
    public bool Operating {get;private set;}
    float cabAngle,cabPitch=31;
    bool cabFirst;
    string hint;
    float hintUntil;

    bool AtTerminal()
    {
        if(!terminal)return false;
        Vector3 p=terminal.InverseTransformPoint(walker.transform.position);
        return Mathf.Abs(p.x)<2.1f && p.z<-.18f && p.z>-2.65f;
    }
    public void UseStation()
    {
        if(Driving)
        {
            if(Mathf.Abs(combine.Speed)>.1f){Alert("请先按空格刹停");return;}
            if(!combine.ExitPoint(out var p)){Alert("两侧空间不足，请驶到田间路再下车");return;}
            combine.Park();
            walker.transform.SetParent(surface.transform,true);
            walker.transform.SetPositionAndRotation(p,Quaternion.identity);
            worker.rotation=combine.transform.rotation;
            walkAngle=combine.transform.eulerAngles.y;
            walker.enabled=true;
            Driving=false;
        }
        else if(AtTerminal())
        {
            Operating=true;
        }
        else if(combine && combine.CanBoard(walker.transform.position))
        {
            walker.enabled=false;
            walker.transform.SetParent(combine.seat,false);
            walker.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            worker.localRotation=Quaternion.identity;
            cabAngle=30;cabPitch=38;cabFirst=false;
            Driving=true;
        }
        else
        {
            int near=NearestProbe();
            if(near>=0)
            {
                Select(near);
                ReviewPlot(near);
                readoutUntil=Time.time+4;
            }
            return;
        }
        SwitchView(1);
    }
    void Alert(string text)
    {
        hint=text;
        hintUntil=Time.time+1.7f;
    }
    public void ToggleCab()
    {
        cabFirst=!cabFirst;
        cabAngle=cabFirst?0:30;cabPitch=cabFirst?31:38;
        ShowWorker();
        combine.ShowBay(!cabFirst);
    }
    public void TogglePerson()
    {
        firstPerson=!firstPerson;
        elevation=Mathf.Clamp(elevation,-9,58);
        if(!firstPerson)worker.rotation=Quaternion.Euler(0,walkAngle,0);
        ShowWorker();
        Pose();
    }
    void ResetAir()
    {
        followDrone=false;
        yaw=-6;pitch=43;distance=78;focus=new Vector3(0,1,2);
    }
    void DriveCamera()
    {
        var car=combine.transform;
        lens.fieldOfView=cabFirst?76:56;
        if(cabFirst)
        {
            lens.transform.SetPositionAndRotation(car.TransformPoint(0,2.56f,1.06f),
                car.rotation*Quaternion.Euler(Mathf.Clamp(cabPitch-17,-18,34),Mathf.Clamp(cabAngle,-75,75),0));
            return;
        }
        var center=car.position+Vector3.up*1.13f;
        var look=car.rotation*Quaternion.Euler(cabPitch,cabAngle,0);
        lens.transform.SetPositionAndRotation(center+look*Vector3.back*9.5f,look);
    }

    void ShowWorker()
    {
        hands.gameObject.SetActive(view==1 && firstPerson && !Operating && !Driving);
        CaptureMouse(FreeLook);
        foreach(var r in worker.GetComponentsInChildren<Renderer>())
            r.forceRenderingOff=view==1 && (Operating || (Driving?cabFirst:firstPerson));
    }
    public void SwitchView(int index)
    {
        if((index!=1 && Driving)||(index!=view && combine.Automatic))combine.Park();
        if(index!=1||Driving)Operating=false;
        view=index;
        surface.SetActive(index!=2);
        detail=false;
        profile.SetActive(false);
        underground.SetActive(index==2);
        if(index==2){showSalts=false;ResetUnderground();}
        velocity=Vector3.zero;
        verticalVelocity=-3f;
        gait=running=0;
        ShowWorker();
        if(combine)combine.ShowBay(Driving && view==1 && !cabFirst);
        if(graph.IsValid())
        {
            mixer.SetInputWeight(0,Driving?0:1);
            mixer.SetInputWeight(3,Driving?1:0);
            mixer.SetInputWeight(1,0);
            mixer.SetInputWeight(2,0);
        }
        Pose();
    }
    public void Pose()
    {
        lens.fieldOfView=view==1?62:42;
        lens.backgroundColor=view==2 ? new Color(.08f,.18f,.215f) : new Color(.58f,.835f,.96f);
        Quaternion look;
        Vector3 center;
        float radius;
        if(view==0)
        {
            center=followDrone ? drone.position-Vector3.up*Mathf.Min(drone.position.y*.5f,2.5f) : focus;
            look=Quaternion.Euler(pitch,yaw,0);
            radius=followDrone ? chaseRange : distance;
        }
        else if(view==1)
        {
            if(Driving){DriveCamera();return;}
            if(Operating)
            {
                lens.fieldOfView=2*Mathf.Atan(.51f*Mathf.Max(1f,16f/(9*lens.aspect)))*Mathf.Rad2Deg;
                lens.transform.SetPositionAndRotation(terminal.position+Vector3.back*1.38f,Quaternion.identity);
                return;
            }
            center=walker.transform.position+Vector3.up*(firstPerson?1.53f:1.41f);
            look=Quaternion.Euler(elevation,walkAngle,0);
            radius=firstPerson?0:3.55f;
            if(!firstPerson && Physics.SphereCast(center,.18f,look*Vector3.back,out RaycastHit hit,radius,1|(1<<FarmCombine.PlantLayer),QueryTriggerInteraction.Ignore))
                radius=Mathf.Clamp(hit.distance-.08f,.22f,radius);
        }
        else if(!detail)
            UndergroundPose(out center,out look,out radius);
        else
        {
            center=profile.transform.position+Vector3.up*.15f;
            look=Quaternion.Euler(sectionHeight,sectionAngle,0);
            radius=sectionDistance;
        }
        lens.transform.SetPositionAndRotation(center+look*Vector3.back*radius,look);
    }
    void Update()
    {
        var kb=Keyboard.current;
        TickPreview();
        if(kb!=null && (view==0||view==1&&Driving) && kb.jKey.wasPressedThisFrame)
            combine.TogglePilot(selected,fields[selected].position);
        if(view==0&&combine.Automatic)
        {
            if(kb!=null&&kb.spaceKey.isPressed)combine.TogglePilot(selected,fields[selected].position);
            else combine.RunAutomatic(Mathf.Min(Time.deltaTime,.08f));
        }
        if(kb!=null) PreviewKeys(kb);
        if(Operating)
        {
            if(kb!=null)
            {
                if(kb.eKey.wasPressedThisFrame||kb.escapeKey.wasPressedThisFrame){Operating=false;SwitchView(1);}
                if(kb.digit3Key.wasPressedThisFrame){SwitchView(2);return;}
                if(kb.tabKey.wasPressedThisFrame)Select((selected+1)%6);
                if(kb.fKey.wasPressedThisFrame)ToggleFlight();
            }
            Fly();Pose();return;
        }
        if(kb!=null)
        {
            if(kb.digit1Key.wasPressedThisFrame) SwitchView(0);
            if(kb.digit2Key.wasPressedThisFrame) SwitchView(1);
            if(kb.digit3Key.wasPressedThisFrame) SwitchView(2);
            if(kb.tabKey.wasPressedThisFrame) Select((selected+1)%6);
            if(kb.vKey.wasPressedThisFrame && view==1)
            {
                if(Driving)ToggleCab();
                else TogglePerson();
            }
            if(kb.cKey.wasPressedThisFrame && view==1&&!Driving) ToggleSkin();
            if(kb.tKey.wasPressedThisFrame && view==0) compare=!compare;
            if(kb.fKey.wasPressedThisFrame && view!=2 && !Driving) ToggleFlight();
            if(kb.rKey.wasPressedThisFrame)
            {
                if(view==2&&!detail)ResetUnderground();
                if(view==0)ResetAir();
                sectionAngle=0;sectionHeight=12;sectionDistance=9;
                walkAngle=0;elevation=14;cabAngle=cabFirst?0:30;cabPitch=cabFirst?31:38;
            }
        }
        var m=Mouse.current;
        if(m!=null)
        {
            if(FreeLook && kb!=null && kb.escapeKey.wasPressedThisFrame)CaptureMouse(false);
            if(FreeLook && !Looking && m.leftButton.wasPressedThisFrame && GUIUtility.hotControl==0)
            {
                float y=m.position.ReadValue().y/Screen.height;
                if(y>.14f && y<.86f)CaptureMouse(true);
            }
            Vector2 d=Time.frameCount<=lockFrame+1?Vector2.zero:m.delta.ReadValue();
            float wheel=m.scroll.ReadValue().y;
            bool drag=m.rightButton.isPressed || ((view==0||view==2&&!detail) && m.leftButton.isPressed && GUIUtility.hotControl==0);
            if(view==0)
            {
                if(drag){yaw+=d.x*.21f;pitch=Mathf.Clamp(pitch-d.y*.21f,17,86);}
                if(!followDrone && m.middleButton.isPressed)
                {
                    focus+=Quaternion.Euler(0,yaw,0)*new Vector3(-d.x,0,-d.y)*distance*.00125f;
                    focus.x=Mathf.Clamp(focus.x,-35,35);
                    focus.z=Mathf.Clamp(focus.z,-25,37);
                }
                if(followDrone && wheel!=0) chaseRange=Mathf.Clamp(chaseRange-Mathf.Sign(wheel),7,25);
                else if(wheel!=0) distance=Mathf.Clamp(distance*Mathf.Pow(.9f,Mathf.Sign(wheel)),9,121);
            }
            else if(Driving && view==1 && (cabFirst?Looking:drag))
            {
                cabAngle+=d.x*.2f;
                if(cabFirst)cabAngle=Mathf.Clamp(cabAngle,-75,75);
                cabPitch=Mathf.Clamp(cabPitch-d.y*.18f,cabFirst?-1:11,cabFirst?51:66);
            }
            else if(view==1 && (firstPerson?Looking:drag))
            {
                walkAngle+=d.x*(firstPerson?.135f:.2f);
                elevation=Mathf.Clamp(elevation-d.y*(firstPerson?.12f:.18f),firstPerson?-72:-9,firstPerson?75:58);
            }
            else if(view==2 && !detail)
            {
                if(drag){soilYaw+=d.x*.21f;soilPitch=Mathf.Clamp(soilPitch-d.y*.21f,15,88);}
                if(m.middleButton.isPressed)
                {
                    soilFocus+=Quaternion.Euler(0,soilYaw,0)*new Vector3(-d.x,0,-d.y)*soilZoom*.08f;
                    soilFocus.x=Mathf.Clamp(soilFocus.x,-30,30);
                    soilFocus.z=Mathf.Clamp(soilFocus.z,-18,18);
                }
                if(wheel!=0)soilZoom=Mathf.Clamp(soilZoom*Mathf.Pow(.9f,Mathf.Sign(wheel)),.17f,1.65f);
            }
            else if(view==2 && detail)
            {
                if(drag){sectionAngle=Mathf.Clamp(sectionAngle+d.x*.16f,-44,44);sectionHeight=Mathf.Clamp(sectionHeight-d.y*.12f,-5,35);}
                if(wheel!=0)sectionDistance=Mathf.Clamp(sectionDistance-.55f*Mathf.Sign(wheel),4.6f,14);
            }
        }
        if(view==1 && kb!=null && kb.eKey.wasPressedThisFrame)UseStation();
        if(view==1 && kb!=null && Driving)
        {
            combine.Drive(kb);
            combine.ShowBay(!cabFirst);
        }
        else if(view==1 && kb!=null && !Operating)
        {
            Vector3 dir=new Vector3((kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0),0,
                (kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0)).normalized;
            Walk(dir,kb.leftShiftKey.isPressed,Time.deltaTime,kb.spaceKey.wasPressedThisFrame);
        }
        Fly();
        if(view==2 && detail)
        {
            flowIndicator.localPosition=new Vector3(Mathf.Lerp(-2.5f,2.51f,Mathf.Repeat(Time.time*.55f,1)),-.52f,-.55f);
        }
        Pose();
    }
    int NearestProbe()
    {
        for(int i=0;i<6;i++)
        {
            var delta=walker.transform.position-samples[i].position;
            delta.y=0;
            if(delta.sqrMagnitude<5.76f)return i;
        }
        return -1;
    }
    // 15 × 13.5 m 的田块、0.2 m 根区，每提高一个百分点需要 0.405 m³。
    float Demand(int i) => (float)zone.RemainingM3(readings[i]);

    void LateUpdate()
    {
        if(hands && hands.gameObject.activeSelf)SwingHands();
        if(!Driving || view==2)return;
        Grip(HumanBodyBones.LeftUpperArm,HumanBodyBones.LeftLowerArm,HumanBodyBones.LeftHand,-1);
        Grip(HumanBodyBones.RightUpperArm,HumanBodyBones.RightLowerArm,HumanBodyBones.RightHand,1);
    }
    void Grip(HumanBodyBones upper,HumanBodyBones lower,HumanBodyBones hand,int side)
    {
        var shoulder=animator.GetBoneTransform(upper);
        var elbow=animator.GetBoneTransform(lower);
        var wrist=animator.GetBoneTransform(hand);
        var target=combine.transform.TransformPoint(side*.184f,2.13f,1.203f);
        var reach=target-shoulder.position;
        float a=Vector3.Distance(shoulder.position,elbow.position),b=Vector3.Distance(elbow.position,wrist.position);
        float d=Mathf.Min(reach.magnitude,a+b);
        float along=(a*a-b*b+d*d)/(2*d);
        var bend=Vector3.ProjectOnPlane(side*.38f*combine.transform.right-Vector3.up,reach).normalized;
        var joint=reach.normalized*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
        shoulder.rotation=Quaternion.FromToRotation(elbow.position-shoulder.position,joint)*shoulder.rotation;
        elbow.rotation=Quaternion.FromToRotation(wrist.position-elbow.position,target-elbow.position)*elbow.rotation;
    }
}
