using UnityEngine;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace Starfall
{
    public sealed partial class Scenery
    {
        // Use one closed cross-section for a continuous rail. A shared sample frame
        // also sets the banking of the ties, brake fins, wheels and supports.
        void RailTube(float lateral,float height,float radius,int shade)
        {
            const int slices=10;
            int count=CeilToInt(CoasterCourse.Length/.22f);
            var v=new V[count*slices];var normal=new V[v.Length];
            var colors=new Color32[v.Length];var tri=new int[v.Length*6];
            for(int i=0;i<count;i++)
            {
                var p=CoasterCourse.Sample(CoasterCourse.Length*i/count);
                for(int j=0;j<slices;j++)
                {
                    float t=j*2*PI/slices;
                    int a=i*slices+j,b=i*slices+(j+1)%slices;
                    int c=(a+slices)%v.Length,d=(b+slices)%v.Length;
                    normal[a]=p.side*Cos(t)+p.up*Sin(t);
                    v[a]=p.pos+p.side*lateral+p.up*height+normal[a]*radius;
                    colors[a]=new Color32((byte)(shade>>16),(byte)(shade>>8),(byte)shade,0);
                    int k=a*6;
                    tri[k]=a;tri[k+1]=b;tri[k+2]=c;tri[k+3]=b;tri[k+4]=d;tri[k+5]=c;
                }
            }
            var tube=new Mesh{name="Tubular rail",vertices=v,normals=normal,colors32=colors,triangles=tri};
            views.Own(tube);
            batch.Add(new CombineInstance{mesh=tube,transform=Matrix4x4.identity});
        }
        void BuildTrack()
        {
            RailTube(-.825f,-.082f,.092f,red);
            RailTube(.825f,-.082f,.092f,red);
            RailTube(0,-.462f,.155f,cherry);
            int n=RoundToInt(CoasterCourse.Length/.73f);
            for(int i=0;i<n;i++)
            {
                var p=CoasterCourse.Sample(i*CoasterCourse.Length/n);
                var belly=p.pos-.46f*p.up;
                Tile(p.pos-p.up*.21f,new V(1.89f,.135f,.16f),red,p.facing);
                foreach(float side in new[]{-1f,1f})
                    Beam(belly,p.pos+p.side*(side*.72f)-p.up*.21f,.104f,cherry);
                if(p.section==1 || p.section==8 && p.pos.x< -4)
                {
                    Tile(p.pos-p.up*.116f,new V(.23f,.114f,.76f),ink,p.facing);
                    Tile(p.pos-p.up*.055f,new V(.21f,.05f,.26f),gold,p.facing);
                }
                // Walkway and guard rail beside the chain lift.
                if(p.section==1)
                {
                    var q=CoasterCourse.Sample((i+1)*CoasterCourse.Length/n);
                    var a=p.pos+V.right*1.72f-V.up*.29f;
                    var b=q.pos+V.right*1.72f-V.up*.29f;
                    Tile((a+b)*.5f,new V(.85f,.095f,.78f),slate,p.facing);
                    Beam(a,belly,.12f,teal);
                    a+=V.right*.38f;b+=V.right*.38f;
                    Beam(a,a+V.up*1.2f,.056f,teal);
                    Beam(a+V.up*1.14f,b+V.up*1.14f,.078f,gold);
                    Beam(a+V.up*.59f,b+V.up*.59f,.052f,teal);
                }
                if(i%6!=0 || p.section==4 || p.section==6)continue;
                var foot=new V(belly.x,0,belly.z);
                if(belly.y>5.3f)
                {
                    V prev=foot;
                    for(int dir=-1;dir<=1;dir+=2)
                    {
                        var basePoint=foot+V.right*(1.58f*dir);
                        Beam(basePoint,belly,.31f,teal);
                        Tile(basePoint+V.up*.2f,new V(.91f,.45f,.91f),0x978a7d);
                        if(dir==1)
                        {
                            for(float h=2;h<belly.y-1;h+=3.25f)
                                Beam(V.Lerp(prev,belly,h/belly.y),V.Lerp(basePoint,belly,h/belly.y),.15f,ink);
                        }
                        prev=basePoint;
                    }
                }
                else
                {
                    Beam(foot,belly,.38f,teal);
                    Tile(foot+V.up*.17f,new V(.84f,.4f,.84f),0x978a7d);
                }
            }
            // Hold the loops from their outer faces, keeping the train envelope clear.
            foreach(int section in new[]{4,6})
            foreach(float t in new[]{.05f,.235f,.765f,.95f})
            {
                var p=CoasterCourse.Sample(CoasterCourse.AtSection(section,t));
                var head=p.pos-p.up*.48f;
                var foot=new V(head.x,0,head.z);
                if(t>.1f && t<.9f)
                {
                    float s=(t<.5f?1:-1)*(section==4?-1:1);
                    foot+=V.right*(2.13f*s);
                }
                Beam(foot,head,.29f,teal);
                Tile(foot+V.up*.2f,new V(.81f,.4f,.81f),0x93847a);
            }
            var anchor=Bake(ModelKey.Track,sites[2],l.origin,true);
            RunningGear(anchor,n);
        }

        void RunningGear(Transform anchor,int intervals)
        {
            // Bolted seats on each cross-tie. Leave the rolling face of the rail clear.
            for(int i=0;i<intervals;i++)
            {
                var q=CoasterCourse.Sample(i*CoasterCourse.Length/intervals);
                for(int s=-1;s<=1;s+=2)
                {
                    V at=q.pos+q.side*(s*.811f)-q.up*.219f;
                    Tile(at,new V(.299f,.115f,.19f),steelBlue,q.facing);
                    if(i%2==0)Bolt(at-q.side*(s*.126f)+q.up*.056f,q.up,.038f);
                }
                if(i%6!=0)continue;
                V cross=q.pos-q.up*.462f;
                Rod(cross-q.travel*.132f,cross+q.travel*.132f,.197f,steelBlue,1,12);
                for(int s=-1;s<=1;s+=2)
                    Rod(cross+q.travel*(s*.126f),cross+q.travel*(s*.161f),.213f,brass,1,12);
            }
            // Lift chain and anti-rollback dogs fitted to the real track tangent.
            float start=CoasterCourse.AtSection(1,0),end=CoasterCourse.AtSection(1,1);
            for(int i=0;start+(i+1)*.174f<end;i++)
            {
                var a=CoasterCourse.Sample(start+i*.174f);
                var b=CoasterCourse.Sample(start+(i+1)*.174f);
                V mid=a.pos-a.up*.023f;
                Rod(mid-a.side*.095f,mid+a.side*.095f,.03f,steelEdge,1,8);
                for(int k=-1;k<=1;k+=2)
                {
                    float d=(i%2==0?.071f:.051f)*k;
                    Beam(mid+a.side*d,b.pos-b.up*.023f+b.side*d,.041f,steelBlue);
                }
                if(i%2==0)
                {
                    Tile(a.pos+a.side*.287f-a.up*.105f,new V(.088f,.139f,.341f),steelBlue,a.facing);
                    Tile(a.pos+a.side*.287f-a.up*.031f,new V(.088f,.039f,.217f),brass,
                        a.facing*Quaternion.Euler(12,0,0));
                    Tile(a.pos+V.right*1.72f-V.up*.228f,new V(.78f,.039f,.054f),steelEdge,a.facing);
                }
            }
            // Paired brake jaws line the return straight.
            for(int j=0;j<14;j++)
            {
                V pt=P(-4.75f+j*.551f,0,CoasterCourse.Height-.091f);
                for(int s=-1;s<=1;s+=2)
                {
                    Tile(pt+V.forward*s*.302f,new V(.512f,.159f,.139f),steelBlue);
                    Tile(pt+V.forward*s*.302f+V.up*.081f,new V(.433f,.023f,.093f),brass);
                    Bolt(pt+V.forward*s*.369f,V.forward*s,.044f);
                }
            }
            views.BindTrim(ModelKey.Track,anchor,FinishDetail("Track fastenings, chain and brake shoes",anchor,true));
        }
    }
}
