using System.Collections.Generic;
using UnityEngine;

// 一个玉米模型有 10 列、6 行。只在割台触及后复制作物网格，保留土层和原始 FBX。
public sealed class MaizePatch : MonoBehaviour
{
    public MeshFilter[] plants;
    const int Columns=10,Rows=6;
    const float Width=4.62f,Depth=4.38f;
    readonly bool[] cut=new bool[Columns*Rows];
    readonly List<Mesh> copies=new List<Mesh>();
    readonly List<int[]> faces=new List<int[]>();
    readonly List<int[]> cells=new List<int[]>();
    readonly List<int> kept=new List<int>();

    void Prepare()
    {
        foreach(var filter in plants)
        {
            var mesh=filter.mesh;
            copies.Add(mesh);
            var points=mesh.vertices;
            var matrix=transform.worldToLocalMatrix*filter.transform.localToWorldMatrix;
            for(int sub=0;sub<mesh.subMeshCount;sub++)
            {
                var indices=mesh.GetTriangles(sub);
                var ids=new int[indices.Length/3];
                for(int t=0;t<indices.Length;t+=3)
                {
                    var center=matrix.MultiplyPoint3x4((points[indices[t]]+points[indices[t+1]]+points[indices[t+2]])/3);
                    int x=Mathf.Clamp(Mathf.FloorToInt((center.x/Width+.5f)*Columns),0,Columns-1);
                    int z=Mathf.Clamp(Mathf.FloorToInt((center.z/Depth+.5f)*Rows),0,Rows-1);
                    ids[t/3]=x+z*Columns;
                }
                faces.Add(indices);cells.Add(ids);
            }
        }
    }
    public int Cut(Transform car)
    {
        int count=0;
        var toCar=car.worldToLocalMatrix*transform.localToWorldMatrix;
        for(int i=0;i<cut.Length;i++)
        {
            if(cut[i])continue;
            float x=((i%Columns+.5f)/Columns-.5f)*Width;
            float z=((i/Columns+.5f)/Rows-.5f)*Depth;
            Vector3 p=toCar.MultiplyPoint3x4(new Vector3(x,0,z));
            if(Mathf.Abs(p.x)>1.865f||p.z<2.55f||p.z>3.32f)continue;
            cut[i]=true;
            count++;
        }
        if(count==0)return 0;
        if(copies.Count==0)Prepare();
        int n=0;
        foreach(var mesh in copies)
            for(int sub=0;sub<mesh.subMeshCount;sub++,n++)
            {
                kept.Clear();
                var triangles=faces[n];
                var groups=cells[n];
                for(int t=0;t<groups.Length;t++)
                {
                    if(cut[groups[t]])continue;
                    int j=t*3;
                    kept.Add(triangles[j]);kept.Add(triangles[j+1]);kept.Add(triangles[j+2]);
                }
                mesh.SetTriangles(kept,sub,false);
            }
        return count;
    }
    void OnDestroy()
    {
        foreach(var mesh in copies)Destroy(mesh);
    }
}
