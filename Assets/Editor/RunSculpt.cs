using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// A loop of independently sculpted surface profiles in model space, in metres.
// No transform hierarchy, bone weights, IK, or sampled animator clips.
internal static class RunSculpt
{
    // One stride, starting on first contact. Columns are the centres of the
    // cross sections of the mesh and the roll of the sole at that instant.
    static readonly float[] soleY={.094f,.091f,.091f,.091f,.095f,.132f,.188f,.238f,.301f,.365f,.401f,.409f,.371f,.302f,.233f,.178f,.141f,.113f,.102f,.098f};
    static readonly float[] soleZ={-.181f,-.068f,.045f,.158f,.268f,.351f,.407f,.446f,.464f,.447f,.38f,.282f,.171f,.047f,-.078f,-.191f,-.273f,-.325f,-.334f,-.281f};
    static readonly float[] roll={4,0,0,0,-1,-16,-45,-58,-68,-70,-66,-57,-44,-32,-21,-11,-4,2,7,7};
    static readonly float[] midY={.432f,.439f,.434f,.446f,.45f,.47f,.491f,.502f,.50f,.498f,.493f,.498f,.502f,.52f,.538f,.556f,.558f,.531f,.491f,.451f};
    static readonly float[] midZ={-.097f,-.147f,-.132f,-.051f,.044f,.139f,.204f,.207f,.164f,.11f,.034f,-.069f,-.165f,-.235f,-.277f,-.295f,-.29f,-.251f,-.195f,-.14f};
    static readonly float[] bounce={-.033f,-.063f,-.073f,-.065f,-.054f,-.034f,-.016f,-.004f,-.004f,-.014f};
    static float S(float a,float b,float v)=>SmoothStep(0,1,InverseLerp(a,b,v));

    // Interpolate a curved cross section, preserving thickness on the bends.
    static V Sweep(V p, V origin,V end,float z0,float z1,float h0,float h1,out Quaternion rot)
    {
        V d=end-origin;
        float f=(p.y-h0)/(h1-h0);
        rot=Quaternion.AngleAxis(Atan2(-d.z,-d.y)*Rad2Deg,V.right);
        return origin+f*d+rot*new V(p.x-origin.x,0,p.z-LerpUnclamped(z0,z1,f));
    }

    public static Mesh Make(Mesh source)
    {
        var p=source.vertices;var n=source.normals;var ids=source.uv2;
        var clip=new Mesh{name="Run_"+source.name,indexFormat=source.indexFormat};
        clip.vertices=p;clip.normals=n;clip.uv=source.uv;clip.uv2=ids;clip.colors32=source.colors32;
        clip.triangles=source.triangles;
        var xyz=new V[p.Length];var normal=new V[p.Length];
        bool b=source.name.StartsWith("PlayerB");
        for(int i=0;i<20;i++)
        {
            float phase=PI*i/10,drop=bounce[i%10],sway=.008f*Sin(phase+.2f);
            for(int j=0;j<p.Length;j++)
            {
                V q=p[j];float h=q.y;int tag=RoundToInt(ids[j].y);
                bool right=q.x>-.009f;
                int k=right?(i+10)%20:i;
                float side=right?1:-1, w=PI*k/10;
                var pos=q+new V(sway,drop,0);
                var norm=n[j];
                if(h<.626f && tag!=4)
                {
                    var upper=new V(q.x,.844f+drop,.026f);
                    var mid=new V(q.x,midY[k],midZ[k]);
                    var low=new V(q.x,soleY[k],soleZ[k]);
                    var a=Sweep(q,upper,mid,.03f,.029f,.844f,.452f,out var ra);
                    var c=Sweep(q,mid,low,.029f,.046f,.452f,.091f,out var rc);
                    var rf=Quaternion.AngleAxis(roll[k],V.right);
                    var f=low+rf*new V(0,h-.091f,q.z-.046f);
                    float t=S(.507f,.392f,h),u=S(.18f,.093f,h);
                    pos=V.Lerp(V.Lerp(a,c,t),f,u);
                    pos.x+=sway*.64f-side*.013f;
                    norm=V.Lerp(V.Lerp(ra*norm,rc*norm,t),rf*norm,u).normalized;
                }
                else if(tag==4)
                {
                    float hem=S(.96f,.59f,h);
                    float split=S(-.095f,.095f,q.x);
                    float left=midZ[i],rightZ=midZ[(i+10)%20];
                    float drape=Lerp(left,rightZ,split);
                    float arch=Lerp(Min(left,rightZ),Max(left,rightZ),S(-.125f,.14f,q.z));
                    pos.z+=hem*(.47f*drape+.27f*arch+.03f+.017f*Sin(2*phase-.82f));
                    pos.y+=hem*(.21f*Abs(drape)+.02f*Sin(2*phase+.7f));
                    pos.x+=side*.013f*hem;
                }
                else if(tag==5 || tag==7 || tag==8)
                {
                    float stroke=Cos(w+.21f);
                    
                    var high=new V(q.x,1.293f+drop,-.041f+.027f*stroke);
                    var centre=new V(q.x,1.052f+drop+.053f*stroke,.006f+.164f*stroke);
                    var palm=centre+new V(0,-.046f-.151f*stroke,-.249f+.052f*stroke*stroke);
                    var a=Sweep(q,high,centre,.024f,.026f,1.29f,1.017f,out var ra);
                    var c=Sweep(q,centre,palm,.026f,.016f,1.017f,.766f,out var rc);
                    float t=S(1.084f,.956f,h);
                    pos=V.Lerp(a,c,t);
                    pos.x+=sway+side*(.016f*S(1.29f,1.02f,h)-.045f*S(1f,.69f,h)*(1-.58f*stroke));
                    if(h<.738f)
                    {
                        float curl=S(.738f,.662f,h);
                        pos.z+=.059f*curl;
                        pos.x-=side*.026f*Sin(2.2f*curl);
                        pos.y+=curl*(.024f+.04f*stroke);
                    }
                    norm=V.Lerp(ra*norm,rc*norm,t).normalized;
                }
                else
                {
                    float rise=S(.89f,1.37f,h);
                    float twist=.205f*Cos(phase+.21f)*S(.94f,1.24f,h)*(1-.85f*S(1.32f,1.4f,h));
                    pos.z+=twist*(q.x+.009f)-.104f*rise;
                    pos.y+=.12f*rise*q.z-.026f*drop*rise;
                    pos.x+=.01f*rise*Sin(phase+.6f);
                    if(tag==2 || (!b && ids[j].x==15 && h<1.4f))
                    {
                        float tail=S(1.54f,1.19f,h);
                        pos.z+=tail*(.062f+.043f*Cos(phase*2-.9f));
                        pos.x+=tail*.037f*Sin(phase-1.13f);
                    }
                }
                // Absolute streams are read by VertexLoop, never as skin weights.
                xyz[j]=pos;normal[j]=norm;
            }
            clip.AddBlendShapeFrame("Surface"+i,100,xyz,normal,null);
        }
        return clip;
    }
}
