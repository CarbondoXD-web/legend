using System.Collections.Generic;
using Jingchu.Soil;
using UnityEngine;

// X/Z remain in field coordinates. The exposed root layer is exaggerated vertically.
public sealed partial class FarmTour
{
    GameObject underground;
    readonly Renderer[] soilFaces=new Renderer[6],valves=new Renderer[6];
    readonly List<Mesh> cutMeshes=new List<Mesh>();
    Transform selectionRim,waterPulse;
    bool showSalts;
    Vector3 soilFocus;
    float soilYaw,soilPitch,soilZoom;

    void ResetUnderground()
    {
        soilFocus=new Vector3(0,-1.55f,-3.4f);
        soilYaw=-5;soilPitch=48;soilZoom=1;
    }

    void BuildUnderground()
    {
        ResetUnderground();
        underground=new GameObject("六田地下总览");
        underground.SetActive(false);
        // Bake repeated shapes by surface, without colliders or changes to the authoring scene.
        Mesh Shape(PrimitiveType type)
        {
            var source=GameObject.CreatePrimitive(type);
            source.SetActive(false);
            var mesh=source.GetComponent<MeshFilter>().sharedMesh;
            Destroy(source);
            return mesh;
        }
        Mesh cube=Shape(PrimitiveType.Cube),tube=Shape(PrimitiveType.Cylinder);
        var parts=new List<CombineInstance>();
        void Block(Vector3 center,Vector3 size)
        {
            parts.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(center,Quaternion.identity,size)});
        }
        void Line(Vector3 a,Vector3 b,float radius)
        {
            var d=b-a;
            parts.Add(new CombineInstance{mesh=tube,transform=Matrix4x4.TRS((a+b)*.5f,
                Quaternion.FromToRotation(Vector3.up,d),new Vector3(2*radius,d.magnitude*.5f,2*radius))});
        }
        Renderer Surface(string title,Color color)
        {
            var obj=new GameObject(title);
            obj.transform.SetParent(underground.transform,false);
            var mesh=new Mesh{name=title};
            mesh.CombineMeshes(parts.ToArray());
            cutMeshes.Add(mesh);parts.Clear();
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=flowIndicator.GetComponent<Renderer>().sharedMaterial;
            PaintSoil(renderer,color);
            return renderer;
        }

        Block(new Vector3(0,-4,0),new Vector3(60,1.4f,36));
        Surface("底土",Paint("533B32"));
        Block(new Vector3(0,-2.85f,0),new Vector3(60,.9f,36));
        Surface("心土",Paint("896043"));
        Block(new Vector3(0,-2.18f,0),new Vector3(60,.44f,36));
        Surface("管沟",Paint("B78758"));
        for(int i=0;i<6;i++)
        {
            Vector3 p=FieldCentre(i);
            Block(p+Vector3.down*.98f,new Vector3(15,1.96f,13.5f));
            for(int j=-4;j<=4;j++)
                Block(p+new Vector3(0,.071f,j*1.48f),new Vector3(14.82f,.15f,1.07f));
            soilFaces[i]=Surface(labels[i]+" 根区",SoilTint.At(readings[i]));
        }
        // Exposed roots on both long faces of each bed.
        foreach(var field in fields)
        {
            Vector3 p=new Vector3(field.position.x,0,field.position.z);
            for(int side=-1;side<=1;side+=2)
            for(int j=-3;j<=3;j++)
            {
                var crown=p+new Vector3(j*2.1f,-.06f,side*6.77f);
                for(int k=-1;k<=1;k++)
                    Line(crown,crown+new Vector3(k*.73f,-1.58f+.48f*Mathf.Abs(k),0),.039f);
            }
        }
        Surface("根系",Paint("FAD698"));

        const float level=-.82f;
        Line(new Vector3(-21,level,0),new Vector3(21,level,0),.4f);
        Line(new Vector3(10.5f,level,0),new Vector3(10.5f,level,17.4f),.37f);
        Line(new Vector3(10.5f,level,17.4f),new Vector3(10.5f,.42f,17.4f),.37f);
        foreach(var field in fields)
        {
            float x=field.position.x,side=Mathf.Sign(field.position.z);
            Line(new Vector3(x,level,0),new Vector3(x,level,3.27f*side),.28f);
            Line(new Vector3(x,level,1.74f*side),new Vector3(x,-.09f,1.74f*side),.17f);
        }
        Surface("主管与分区支管",Paint("1885B2"));
        for(int i=-1;i<=1;i++)
        {
            float x=i*21;
            Line(new Vector3(x-.61f,level,0),new Vector3(x+.61f,level,0),.51f);
            for(int side=-1;side<=1;side+=2)
                Line(new Vector3(x,level,2.81f*side),new Vector3(x,level,3.04f*side),.39f);
        }
        Line(new Vector3(10.5f,.28f,17.4f),new Vector3(10.5f,.5f,17.4f),.53f);
        for(int i=-2;i<=2;i++)
        {
            Line(new Vector3(i*7-.12f,level,0),new Vector3(i*7+.12f,level,0),.46f);
            if(i>0)Line(new Vector3(10.5f,level,i*6-.12f),new Vector3(10.5f,level,i*6+.12f),.44f);
        }
        Surface("管箍",Paint("C3E8E3"));
        for(int i=-10;i<=10;i++)
            Block(new Vector3(2*i,-1.58f,0),new Vector3(.52f,.76f,1.04f));
        for(int i=1;i<=8;i++)
            Block(new Vector3(10.5f,-1.59f,2*i),new Vector3(1,.74f,.52f));
        Surface("管托",Paint("52676D"));
        for(int i=0;i<6;i++)
        {
            Vector3 p=FieldCentre(i);
            var pivot=new Vector3(p.x,0,Mathf.Sign(p.z)*1.74f);
            Line(pivot-Vector3.up*.18f,pivot+Vector3.up*.08f,.52f);
            Block(pivot+Vector3.up*.15f,new Vector3(1.45f,.18f,.26f));
            valves[i]=Surface(labels[i]+" 阀门",jade);
        }
        for(int sign=-1;sign<=1;sign+=2)
        {
            Block(new Vector3(0,.055f,sign*6.75f),new Vector3(15.16f,.14f,.16f));
            Block(new Vector3(sign*7.5f,.055f,0),new Vector3(.16f,.14f,13.5f));
        }
        selectionRim=Surface("当前选区",honey).transform;
        Line(Vector3.back*.17f,Vector3.forward*.17f,.36f);
        waterPulse=Surface("水流",Paint("70FFFF")).transform;
        waterPulse.gameObject.SetActive(false);
    }

    Vector3 FieldCentre(int id)
    {
        var p=fields[id].position;
        return new Vector3(p.x,0,p.z);
    }
    void PaintSoil(Renderer r,Color color)
    {
        tint.Clear();
        tint.SetColor("_BaseColor",color);
        r.SetPropertyBlock(tint);
    }
    void UndergroundPose(out Vector3 center,out Quaternion look,out float radius)
    {
        look=Quaternion.Euler(soilPitch,soilYaw,0);
        float tan=Mathf.Tan(.5f*lens.fieldOfView*Mathf.Deg2Rad);
        float side=showSalts?.285f:0;
        radius=soilZoom*Mathf.Max(73,40/(tan*lens.aspect*(1-side)));
        center=soilFocus+look*Vector3.right*(side*radius*tan*lens.aspect);
        selectionRim.position=FieldCentre(selected);
        waterPulse.gameObject.SetActive(outlet>=0);
        if(outlet>=0)
        {
            var p=FieldCentre(outlet);
            waterPulse.position=new Vector3(p.x,-.82f,Mathf.Sign(p.z)*Mathf.Lerp(.46f,3,Mathf.Repeat(Time.time,1)));
        }
        for(int i=0;i<6;i++)
            PaintSoil(valves[i],i==blockedPlot?Paint("F45122"):i==outlet?Color.cyan:jade);
    }
}
