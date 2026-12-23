using UnityEditor.AssetImporters;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Exported chairs have two upholstery colours. Recover both in local coordinates,
// retaining the original cushions and suspension fittings but replacing fixed wires.
public static class SkyChairImporter
{
    public static void Split(Mesh rotor,int[] indices,AssetImportContext ctx)
    {
        var v=rotor.vertices;var n=rotor.normals;var c=rotor.colors32;
        var keep=new List<int>();
        var sets=new[]{new List<int>(),new List<int>()};
        for(int j=0;j<indices.Length;j+=3)
        {
            int a=indices[j],b=indices[j+1],d=indices[j+2];
            V p=(v[a]+v[b]+v[d])/3;
            float radius=new Vector2(p.x,p.z).magnitude;
            List<int> target=keep;
            if(radius>3 && Min(v[a].y,Min(v[b].y,v[d].y))<9.95f)
            {
                int k=RoundToInt(Atan2(p.z,p.x)*10/PI);
                if(k<0 || k>1 || radius<7.55f ||
                    Max(v[a].y,Max(v[b].y,v[d].y))>4.687f+.462f*Cos(k*PI*.3f))continue;
                target=sets[k];
            }
            target.Add(a);target.Add(b);target.Add(d);
        }
        rotor.SetTriangles(keep,0);
        for(int i=0;i<2;i++)
        {
            var q=Quaternion.Euler(0,i*18,0);
            var pos=new List<V>();var normal=new List<V>();var tint=new List<Color32>();
            var idx=new List<int>();
            V offset=new V(8.18f+.26f*i,3.78f+.462f*Cos(i*PI*.3f),0);
            foreach(var j in sets[i])
            {
                idx.Add(pos.Count);pos.Add(q*v[j]-offset);normal.Add(q*n[j]);tint.Add(c[j]);
            }
            var seat=new Mesh{name="Sling"+i+"@"};
            seat.SetVertices(pos);seat.SetNormals(normal);seat.SetColors(tint);seat.SetTriangles(idx,0);
            ctx.AddObjectToAsset(seat.name,seat);
        }
    }
}
