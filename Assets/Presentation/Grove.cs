using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;

namespace Starfall
{
    internal static class GardenPlan
    {
        internal static readonly V[] Seats={P(-76,40),P(-62,75),P(20,23),P(69,-22),P(-20,43),P(78,71),P(15,64),P(-49,-22),P(-6,21),P(30,5)};
        // All trees are planted in existing grass verges. Branches start above head height.
        internal static readonly V[] Trees={
            P(-51,-18),P(-57,-13),P(-63,-9),P(-73,-14),P(-82,-26),
            P(-37,-14),P(-46,-14),P(-42,-10),
            P(-55,66),P(-48,65),P(-46,70),P(-22,65),P(-15,70),P(-18,78),
            P(-23,49),P(-15,50),P(-11,46),P(-15,31),P(-22,31),
            P(13,31),P(16,30),P(13,47),P(20,46),P(22,51),P(13,52),
            P(36,47),P(43,51),P(52,46),P(57,51),P(56,30),P(51,24),
            P(21,69),P(20,78),P(12,75),P(62,72),P(59,79),P(83,57),
            P(36,-11),P(33,-6),P(38,5),P(47,8),P(57,9)
        };
        internal static float Height(int id)=>4.05f+1.65f*Repeat(.718f*id,1);
        internal static V Bough(int id,int j)
        {
            float a=id*1.65f+j*2.39996f;
            return new V(Cos(a)*(1.82f-j*.225f),Height(id)+j*.354f-1.15f,Sin(a)*(1.82f-j*.225f));
        }
    }

    public sealed partial class Scenery
    {
        void Grove()
        {
            for(int i=0;i<GardenPlan.Trees.Length;i++)
            {
                var p=l.center+GardenPlan.Trees[i];
                float h=GardenPlan.Height(i);
                V Rad(float a)=>P(Cos(a),Sin(a));
                float angle=i*2.39996f;
                var offset=Rad(angle)*.157f;
                var root=p+V.up*2.22f+offset;
                var knee=p+V.up*.63f-offset*.25f;
                var waist=p+V.up*1.38f+offset*.43f;
                int bark=era==Appearance.Ruins?0x423644:0x714338;
                Rod(p-V.up*.036f,knee,.364f,bark,.72f,13);
                Rod(knee-V.up*.068f,waist,.263f,bark,.855f,13);
                Rod(waist-V.up*.055f,root,.233f,bark,.78f,13);
                Rod(root-V.up*.11f,p+V.up*(h+.53f),.194f,bark,.39f,12);
                for(int k=0;k<8;k++)
                {
                    float a=angle+k*PI*.25f;
                    V d=Rad(a);
                    var start=p+d*.244f+V.up*.144f;
                    var outer=p+Rad(a+.184f)*(.54f+.13f*Sin(11*a))+V.up*.003f;
                    // Exposed roots are too shallow to form a step.
                    Rod(knee+d*.087f,start,.074f,0x4e3236,1.39f,7);
                    Rod(start,outer,.098f,0x503034,.18f,8);
                    Rod(outer,outer+Rad(a-.31f)*.188f,.018f,0x603833,.13f,6);
                    var groove=knee+d*.246f;
                    V middle=waist+Rad(a-.082f)*.214f;
                    Rod(groove,middle,.021f,k%3==0?0x945645:0x452e34,.72f,5);
                    Rod(middle,root+d*.177f,.016f,0x4c3334,.24f,5);
                }
                for(int j=0;j<6;j++)
                {
                    var b=GardenPlan.Bough(i,j);
                    var elbow=p+new V(b.x*.64f,Lerp(2.31f,b.y,.47f),b.z*.64f);
                    var from=root+V.up*(j*.146f)-offset*j*.065f;
                    Rod(from,elbow,.139f,bark,.73f,9);
                    Rod(elbow,p+b,.106f,bark,.436f,8);
                    Rod(elbow,p+b+P(-b.z*.47f,b.x*.47f,.42f),.088f,bark,.32f,8);
                    for(int k=0;k<3;k++)
                    {
                        var twig=p+b+Rad(2.39f*k+j)*.493f+V.up*(.512f+.12f*k);
                        Rod(V.Lerp(elbow,p+b,.66f),twig,.046f,bark,.24f,6);
                        Rod(V.Lerp(V.Lerp(elbow,p+b,.66f),twig,.47f),twig+Rad(j)*.25f,.021f,bark,.16f,5);
                    }
                }
                // Keep distant stands separate so the camera can cull those behind it.
                if(i+1==GardenPlan.Trees.Length || (GardenPlan.Trees[i+1]-GardenPlan.Trees[i]).sqrMagnitude>225)
                    Structure("Avenue tree trunks and boughs",l.origin);
            }
        }
        void SeatingDetails(V p)
        {
            for(int s=-1;s<=1;s+=2)
            {
                var seat=p+P(0,2.59f*s);
                for(int j=-2;j<=2;j++)
                {
                    Tile(seat+P(0,j*.116f,.522f),new V(4.112f,.044f,.102f),j%2==0?0xad6345:0x985345);
                    Tile(seat+P(0,-.279f*s,.765f+j*.106f),new V(4.108f,.091f,.047f),j%2==0?0x84403c:0x985345);
                }
                for(int k=-1;k<=1;k+=2)
                {
                    Tile(seat+P(k*1.862f,0,.72f),new V(.101f,.087f,.668f),marine);
                    Tile(seat+P(k*1.862f,.22f*s,.625f),new V(.08f,.236f,.08f),brass);
                    Tile(seat+P(k*1.81f,-s*.355f,.634f),new V(.121f,.884f,.113f),marine);
                }
                Tile(p+P(0,s*1.788f,.422f),new V(6.526f,.064f,.059f),brass);
                Tile(p+P(s*3.23f,0,.41f),new V(.117f,.14f,3.61f),gold);
                for(int k=-4;k<=4;k++)
                    Tile(p+P(k*.71f,s*1.481f,.978f),new V(.604f,.707f,.04f),k%2==0?marine:teal);
                Tile(p+P(0,s*1.494f,1.312f),new V(6.407f,.102f,.133f),brass);
            }
        }
    }
}
