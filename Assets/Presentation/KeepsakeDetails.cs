using UnityEngine;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;
using V=UnityEngine.Vector3;

namespace Starfall
{
    public sealed partial class Scenery
    {
        // Attach to the attraction itself, so the dial, pendants and mounts
        // all follow the platform when the ride starts.
        void KeepsakeDetails(Transform booth)
        {
            bool burnt=era==Appearance.Ruins;
            int metal=burnt?0xb88454:0xfbc267, edge=burnt?0x523842:0x9b452f;
            int light=burnt?0xd3ac78:0xffedb5, face=burnt?0x293443:0x194662;
            for(int k=0;k<8;k++)
            {
                var q=Quaternion.Euler(0,45*k,0);
                V At(float x,float h,float r)=>q*P(x,-r,h);
                // Alternating pierced clock faces and inset mirror panels.
                Tile(At(0,3,1.18f),new V(.947f,2.98f,.099f),edge,q);
                Tile(At(0,3,1.24f),new V(.861f,2.87f,.033f),face,q);
                for(int s=-1;s<=1;s+=2)
                {
                    Rod(At(s*.45f,1.53f,1.229f),At(s*.45f,4.49f,1.229f),.039f,metal);
                    Stamp(At(s*.32f,4.33f,1.26f),.123f,.156f,.04f,metal,1,q);
                }
                if(k%2==0)
                {
                    Stamp(At(0,3.43f,1.28f),.868f,.868f,.073f,metal,0,q);
                    Stamp(At(0,3.43f,1.324f),.765f,.765f,.045f,light,0,q);
                    for(int m=0;m<12;m++)
                    {
                        float a=m*PI/6;
                        Tile(At(.32f*Sin(a),3.43f+.32f*Cos(a),1.352f),
                            new V(.022f,m%3==0?.083f:.043f,.016f),face,q*Quaternion.Euler(0,0,-30*m));
                    }
                    // 19:42 on every face, even in the earlier park.
                    void Hand(float minutes,float length,float w,float depth)
                    {
                        float angle=minutes*6;
                        Tile(At(.5f*length*Sin(angle*Deg2Rad),3.43f+.5f*length*Cos(angle*Deg2Rad),depth),
                            new V(w,length,.018f),face,q*Quaternion.Euler(0,0,-angle));
                    }
                    Hand(38.5f,.197f,.047f,1.364f);
                    Hand(42,.303f,.024f,1.383f);
                    Stamp(At(0,3.43f,1.405f),.072f,.072f,.034f,enamel,0,q);
                    Rod(At(0,2.94f,1.29f),At(0,2.12f,1.29f),.017f,metal);
                    Stamp(At(0,2.12f,1.29f),.32f,.37f,.065f,metal,0,q);
                    Stamp(At(0,2.12f,1.338f),.22f,.28f,.04f,face,1,q);
                }
                else
                {
                    Stamp(At(0,3,1.27f),.786f,2.31f,.07f,metal,0,q);
                    Stamp(At(0,3,1.312f),.679f,2.17f,.053f,burnt?0x505369:0x98bec8,0,q);
                    Stamp(At(-.12f,3.51f,1.35f),.156f,.332f,.016f,light,1,q);
                }
                // A garland follows the arc between neighbouring ribs.
                V Point(int i)
                {
                    float t=i/10f;
                    return Quaternion.Euler(0,45*(k+t),0)*P(0,-6.19f,5.06f-.43f*Sin(t*PI));
                }
                for(int i=0;i<10;i++)
                {
                    Rod(Point(i),Point(i+1),.019f,metal,1,5);
                    if(burnt && (i+3*k)%4==1)continue;
                    Stamp(Point(i),.088f,.107f,.096f,light,0,q*Quaternion.Euler(0,i*4.5f,0));
                }
                var mid=q*Quaternion.Euler(0,22.5f,0);
                Stamp(Point(5)-V.up*.146f,.252f,.385f,.083f,metal,1,mid);
            }
            views.BindTrim(ModelKey.Carousel,l.carousel,FinishDetail("Clockwork and mirror panels",l.carousel,true));
            // A brass film strip over the darkroom canopy, with punched edges.
            Tile(P(0,-2.59f,3.39f),new V(3.28f,.552f,.22f),face);
            for(int s=-1;s<=1;s+=2)
            {
                Tile(P(0,-2.711f,3.39f+s*.26f),new V(3.32f,.029f,.038f),metal);
                for(int i=-12;i<=12;i++)
                    Tile(P(i*.128f,-2.712f,3.39f+s*.207f),new V(.075f,.041f,.025f),light);
            }
            for(int i=-3;i<=3;i++)
            {
                Tile(P(i*.446f,-2.71f,3.39f),new V(.404f,.31f,.03f),i%2==0?edge:mint);
                Stamp(P(i*.446f,-2.746f,3.39f),.23f,.261f,.038f,light,1);
            }
            Stamp(P(0,-2.754f,3.39f),.616f,.616f,.089f,metal);
            Stamp(P(0,-2.817f,3.39f),.504f,.504f,.053f,face);
            for(int s=-1;s<=1;s+=2)
            {
                Rod(P(.027f,-2.86f,3.547f),P(s*.089f,-2.86f,3.33f),.013f,light);
                Stamp(P(s*.091f,-2.881f,3.322f),.178f,.176f,.082f,burnt?0x863641:0xe82b44);
                Stamp(P(s*.091f-.031f,-2.927f,3.352f),.042f,.036f,.009f,light);
            }
            Stamp(P(.092f,-2.868f,3.547f),.148f,.065f,.03f,mint,0,Quaternion.Euler(0,0,19));
            views.BindTrim(ModelKey.PhotoBooth,booth,FinishDetail("Cherry film strip",booth,true));
        }
    }
}
