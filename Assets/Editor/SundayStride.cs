using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using Q = UnityEngine.Quaternion;

// Bake Sunday from its own rest skeleton. VertexLoop's blend-shape channels
// contain absolute model-space positions and normals, not Animator deltas.
internal static class SundayStride
{
    const int Frames = 20;
    // 3.00 m per cycle. The first three samples move back by 15 cm each.
    // The toe becomes the contact point as the heel rises, then both feet fly.
    static readonly float[] track = {
        -.184f,-.034f,.116f,.249f,.365f,.458f,.521f,.541f,.513f,.464f,
         .385f,.281f,.158f,.024f,-.109f,-.225f,-.319f,-.374f,-.382f,-.310f
    };
    static readonly float[] roll = {
        3,0,0,-9,-29,-49,-65,-76,-82,-83,-79,-70,-57,-43,-28,-13,-3,4,8,7
    };
    static readonly float[] flight = {
        0,0,0,0,.002f,.017f,.064f,.135f,.205f,.256f,.272f,.250f,.200f,.158f,.138f,.137f,.144f,.136f,.104f,.053f
    };
    static readonly float[] drop = {
        -.042f,-.061f,-.070f,-.064f,-.049f,-.031f,-.015f,-.007f,-.009f,-.021f
    };

    static float Ease(float a, float b, float x) => SmoothStep(0,1,InverseLerp(a,b,x));

    // A segment transform maps a point or normal in the original mesh
    // directly into the posed frame, including the rotated joint pivot.
    struct Segment
    {
        public Q r;
        V t;
        public Segment(V pivot,V target,Q rotation)
        {
            r=rotation;
            t=target-rotation*pivot;
        }
        public V Point(V p) => r*p+t;
        public Segment Child(V origin,Q rotation) => new Segment(origin,Point(origin),rotation);
    }

    // Floor offsets include the upturned foam toe and the heel rocker.
    static float[] ContactHeights(V[] p,V[] rest)
    {
        var h=new float[2*Frames];
        for(int side=0;side<2;side++)
        {
            V pivot=rest[6+side*3];
            for(int k=0;k<Frames;k++)
            {
                var q=Q.AngleAxis(roll[k],V.right);
                float offset=0;
                foreach(V point in p)
                {
                    if(point.y>.025f || point.x*pivot.x<=0)continue;
                    offset=Max(offset,-(q*(point-pivot)).y);
                }
                h[side*Frames+k]=offset+flight[k];
            }
        }
        return h;
    }

    // Align the real mesh axis with a sagittal swing. The rest sleeves already
    // flare out from the shoulders, so adding roll here doubles the spread.
    static Q ArmAxis(V rest,float lateral,float pitch)
    {
        float angle=pitch*Deg2Rad;
        float radius=Sqrt(Max(0,rest.sqrMagnitude-lateral*lateral));
        V goal=new V(lateral,-Cos(angle)*radius,-Sin(angle)*radius);
        Q swing=Q.AngleAxis(pitch,V.right);
        return Q.FromToRotation(swing*rest,goal)*swing;
    }

    static void Stride(Segment[] pose,V[] rest,float[] heights,int side,int frame,bool bag)
    {
        int thigh=4+side*3;
        int k=(frame+10*side)%Frames;
        float sign=side==0?-1:1;
        // Follow the opposite thigh. Shoulder reverses before elbow, then wrist.
        float phase=k*PI*.1f;
        float elbow=Cos(phase+.91f);
        float wrist=Cos(phase+.64f);
        V hip=pose[0].Point(rest[thigh]);
        V upper=rest[thigh+1]-rest[thigh],lower=rest[thigh+2]-rest[thigh+1];
        float a=upper.magnitude,b=lower.magnitude;
        float width=Lerp(.051f,.068f,Sin(Clamp01((k-4f)/16)*PI));
        V ankle=new V(width*sign,heights[side*Frames+k],track[k]);
        // Never stretch a leg at the ends of the swing. Raise the airborne
        // foot as required to retain a slight bend and avoid an IK flip.
        float reach=a+b-.003f;
        V delta=ankle-hip;
        ankle.y=Max(ankle.y,hip.y-Sqrt(Max(.001f,reach*reach-delta.x*delta.x-delta.z*delta.z)));
        delta=ankle-hip;
        float length=delta.magnitude;
        float projection=(a*a-b*b+length*length)/(2*length);
        V pole=V.ProjectOnPlane(V.back,delta).normalized;
        V knee=hip+delta.normalized*projection+pole*Sqrt(Max(0,a*a-projection*projection));
        pose[thigh]=new Segment(rest[thigh],hip,Q.FromToRotation(upper,knee-hip));
        pose[thigh+1]=new Segment(rest[thigh+1],knee,Q.FromToRotation(lower,ankle-knee));
        pose[thigh+2]=new Segment(rest[thigh+2],ankle,Q.AngleAxis(roll[k],V.right));
        int arm=10+side*2;
        // Keep elbows by the ribs. The hand rises toward the sternum in
        // front, then passes the hip with the elbow still flexed behind.
        float forward=Ease(.52f,-.94f,wrist);
        V shoulder=pose[1].Point(rest[arm]);
        float elbowX=sign*((bag?.169f:.159f)+.007f*elbow)+pose[0].Point(rest[0]).x;
        var rotation=ArmAxis(rest[arm+1]-rest[arm],elbowX-shoulder.x,-18f-37f*elbow);
        pose[arm]=new Segment(rest[arm],shoulder,rotation);
        V palm=new V(sign*(bag?.205f:.175f),.806f,bag?-.042f:-.050f);
        float sideClearance=bag && side==1 ? .197f : bag ? .161f : .148f;
        float palmX=sign*Lerp(sideClearance,.082f,forward)+pose[0].Point(rest[0]).x;
        pose[arm+1]=pose[arm].Child(rest[arm+1],
            ArmAxis(palm-rest[arm+1],palmX-elbowX,79f-37f*wrist));
        pose[14+side]=pose[0].Child(rest[14+side],pose[thigh].r);
    }

    static void Add(Segment s,float weight,V p,V n,ref V xyz,ref V normal)
    {
        if(weight==0)return;
        xyz+=s.Point(p)*weight;
        normal+=(s.r*n)*weight;
    }

    // A single continuous gathered hem spans both thighs. Carry the front
    // over the leading knee and let the back fall behind the trailing one.
    static void Drape(Segment[] pose,V[] rest,V p,V normal,float phase,
                      out V xyz,out V n)
    {
        float part=Ease(-.085f,.085f,p.x);
        float hem=Ease(.926f,.689f,p.y);
        float front=Ease(.09f,-.09f,p.z);
        // Carry the centre pleats over the advancing thigh, keeping the
        // front panel continuous as the lead leg changes.
        float lead=(pose[14].r*V.down).z-(pose[15].r*V.down).z;
        float centre=1-Ease(.008f,.10f,Abs(p.x));
        float support=Clamp01(part+front*centre*hem*Clamp(lead*.36f,-.33f,.33f));
        Q cloth=Q.Slerp(pose[14].r,pose[15].r,support);
        float pitch=(cloth*V.down).z;
        float follow=Lerp(pitch<0?.09f:.86f,pitch<0?.89f:.08f,front);
        Q fold=Q.Slerp(pose[0].r,cloth,follow*Ease(.952f,.788f,p.y));
        V pivot=V.Lerp(rest[4],rest[7],part);
        V q=p-pivot;
        q.x+=p.x*hem*.062f;
        q.z+=p.z*hem*.115f;
        xyz=pose[0].Point(pivot)+fold*q;
        float flare=hem*front*Max(0,-pitch);
        xyz.z+=hem*(.008f+.007f*Sin(phase*2-.83f))-.041f*flare;
        xyz.y+=hem*.008f*Sin(phase*2+.6f)-.081f*flare;
        float gather=Ease(.93f,.845f,p.y)*Ease(.698f,.802f,p.y)*front*Ease(.1f,.75f,-pitch);
        xyz.x+=p.x*.185f*gather;
        xyz.z-=.034f*gather;
        n=fold*normal;
    }

    public static Mesh Make(Mesh source)
    {
        var p=source.vertices;
        var n=source.normals;
        var tags=source.uv2;
        var weights=source.boneWeights;
        var bind=source.bindposes;
        if(bind.Length!=17 || tags.Length!=p.Length || weights.Length!=p.Length || n.Length!=p.Length)
            throw new System.ArgumentException("SundayStride requires a tagged, weighted 17-joint character.");
        var rest=new V[bind.Length];
        for(int j=0;j<bind.Length;j++)rest[j]=bind[j].inverse.MultiplyPoint3x4(V.zero);
        var heights=ContactHeights(p,rest);
        bool carriesBag=System.Array.Exists(tags,v=>v.y==3);
        var pose=new Segment[rest.Length];
        var clip=new Mesh { name="Run_"+source.name,indexFormat=source.indexFormat };
        clip.vertices=p;
        clip.normals=n;
        clip.colors32=source.colors32;
        clip.uv=source.uv;
        clip.uv2=tags;
        clip.triangles=source.triangles;
        var xyz=new V[p.Length];
        var normal=new V[p.Length];
        for(int i=0;i<Frames;i++)
        {
            float phase=PI*i*.1f;
            float pump=Cos(phase+.83f);
            float shoulders=Cos(phase+1.13f);
            float sway=-.009f*Cos(phase-.48f);
            float load=Cos(2*phase-1.18f);
            V shift=new V(sway,drop[i%10],0);
            pose[0]=new Segment(rest[0],rest[0]+shift,Q.Euler(-6f-.8f*load,-7*pump,sway*128));
            pose[1]=pose[0].Child(rest[1],Q.Euler(-24f-1.7f*load,9*shoulders,-sway*137));
            pose[2]=pose[1].Child(rest[2],Q.Euler(-6.5f-.8f*Sin(phase*2),2.3f*shoulders,-sway*36));
            pose[3]=pose[2].Child(rest[3],Q.Euler(-7,1.6f*pump,-3*pump));
            pose[16]=pose[3].Child(rest[16],Q.Euler(-17+8*Sin(2*phase-.8f),0,-5*pump));
            for(int side=0;side<2;side++)Stride(pose,rest,heights,side,i,carriesBag);
            float lift=Ease(.1f,.75f,-(pose[15].r*V.down).z);
            // Keep the bag on the outside of the leading thigh instead of
            // slinging it in front of the pelvis when the knee comes up.
            V bagSwing=new V(.004f+.009f*lift,.005f+.008f*lift,-.009f-.022f*lift);
            for(int j=0;j<p.Length;j++)
            {
                V q=p[j];
                int tag=RoundToInt(tags[j].y);
                if(tag==4)
                {
                    Drape(pose,rest,q,n[j],phase,out xyz[j],out normal[j]);
                    continue;
                }
                if(tag==7 || tag==8)
                {
                    float curl=Ease(.79f,.728f,q.y);
                    q.x-=Sign(q.x)*.025f*curl;
                    q.y+=.030f*curl*curl;
                }
                BoneWeight w=weights[j];
                V point=V.zero,norm=V.zero;
                Add(pose[w.boneIndex0],w.weight0,q,n[j],ref point,ref norm);
                Add(pose[w.boneIndex1],w.weight1,q,n[j],ref point,ref norm);
                Add(pose[w.boneIndex2],w.weight2,q,n[j],ref point,ref norm);
                Add(pose[w.boneIndex3],w.weight3,q,n[j],ref point,ref norm);
                // Keep the shoulder end of the strap anchored, while the
                // pouch rides on the skirt when the left knee lifts.
                if(tag==3)point+=bagSwing*Ease(1.102f,.951f,q.y);
                // Continue the shorts' inseam blend onto the skin at the cuff.
                // The two shells otherwise separate during the high knee lift.
                if(tag==6 && q.y>.705f)
                {
                    float u=Ease(-.036f,.036f,q.x);
                    float t=Ease(.913f,.801f,q.y)*(.43f+.57f*Ease(0,.037f,Abs(q.x)));
                    float b=Ease(.705f,.759f,q.y);
                    V cuff=V.Lerp(pose[4].Point(q),pose[7].Point(q),u);
                    V axis=V.Lerp(pose[4].r*n[j],pose[7].r*n[j],u);
                    point=V.Lerp(point,V.Lerp(pose[0].Point(q),cuff,t),b);
                    norm=V.Lerp(norm,V.Lerp(pose[0].r*n[j],axis,t),b);
                }
                xyz[j]=point;
                normal[j]=norm.normalized;
            }
            clip.AddBlendShapeFrame("Surface"+i,100,xyz,normal,null);
        }
        return clip;
    }
}
