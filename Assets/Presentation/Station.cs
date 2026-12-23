using UnityEngine;
using V=UnityEngine.Vector3;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
namespace Starfall
{
    public sealed partial class Scenery
    {
        void Dispenser(V p)
        {
            void Box(float x,float y,float z,float a,float b,float d,int color)
                =>Tile(p+new V(x,y,z),new V(a,b,d),color);
            Box(0,.09f,0,1.29f,.18f,.94f,ink);
            Box(0,1,0,1.09f,1.89f,.74f,teal);
            Box(0,1.94f,0,1.3f,.16f,.93f,gold);
            Box(0,2.06f,0,1.45f,.15f,1.04f,red);
            Box(0,2.25f,0,1.13f,.33f,.24f,ink);
            for(int s=-1;s<=1;s+=2)
            {
                Box(.52f*s,1,0,.095f,1.84f,.82f,red);
                Box(0,1.15f,.383f*s,.91f,1.38f,.073f,ivory);
                Box(0,1.42f,.43f*s,.8f,.62f,.055f,ink);
                Box(0,1.42f,.46f*s,.74f,.56f,.02f,0x1b576a);
                for(int i=0;i<2;i++)
                {
                    var sticker=p+P(0,(i==0?.48f:.135f)*s,i==0?1.42f:2.25f);
                    var q=Quaternion.Euler(0,0,i==0?14:0);
                    Tile(sticker,new V(.59f,.245f,.024f),bulb,q);
                    Tile(sticker+q*V.left*.17f,new V(.09f,.245f,.028f),red,q);
                    for(int j=0;j<5;j++)Tile(sticker+q*new V(.167f,.048f*(j-2),0),new V(.013f,.024f,.033f),ink,q);
                    Tile(sticker+q*V.right*.007f,new V(.089f,.089f,.032f),teal,q*Quaternion.Euler(0,0,45));
                }
                Box(-.16f,.95f,.45f*s,.41f,.084f,.07f,ink);
                for(int j=0;j<3;j++)Box(.135f+j*.096f,.95f,.456f*s,.077f,.088f,.071f,j==2?red:gold);
                Box(0,.65f,.436f*s,.67f,.15f,.093f,ink);
                Box(0,.61f,.52f*s,.36f,.022f,.22f,bulb);
                Box(0,.49f,.518f*s,.8f,.052f,.27f,gold);
                for(int j=0;j<9;j++)Box((j-4)*.141f,2.04f,.531f*s,.064f,.071f,.048f,bulb);
            }
        }

        void PlatformTrim(V p)
        {
            // The same broken point on both faces is the friends' rendezvous.
            V crest=p+P(0,5.71f,Deck+3.85f);
            for(int s=-1;s<=1;s+=2)
                Rod(crest+V.right*s*.42f,p+P(s*.51f,5.45f,Deck+3.39f),.054f,marine);
            Stamp(crest,2.12f,2.12f,.157f,brass);
            Stamp(crest,1.99f,1.99f,.23f,marine);
            for(int i=0;i<10;i++)
            {
                V Vertex(int index)
                {
                    float a=index*PI/5;
                    return crest+new V(-Sin(a),Cos(a),0)*(index%2==0?.892f:.419f);
                }
                bool broken=i==1||i==2;
                if(i==2)continue;
                V A=Vertex(i),B=Vertex(broken?3:i+1);
                if(broken)continue;
                for(int s=-1;s<=1;s+=2)
                    Rod(A+V.forward*s*.126f,B+V.forward*s*.126f,.046f,Cold?brass:bulb);
            }
            // Separate wood joins, brass fasteners and a recessed warning strip.
            for(int j=-14;j<=14;j++)
            {
                var board=p+P(j*.318f,3.05f,Deck);
                for(int k=-1;k<=1;k+=2)
                {
                    var tip=board+P(k*.083f,1.821f,.002f);
                    Rod(tip,tip+V.up*.009f,.021f,steelBlue,1,7);
                }
                Tile(board+P(.158f,.514f,.003f),new V(.009f,.006f,2.835f),walnut);
            }
            for(int j=0;j<CoasterCourse.Count;j++)
            {
                var lane=p+P(CoasterCourse.Stop(j),1.943f,Deck+.003f);
                Tile(lane,new V(2.19f,.009f,.644f),marine);
                Tile(lane+P(0,.278f,.006f),new V(2.17f,.011f,.053f),gold);
                for(int k=-6;k<=6;k++)
                    Tile(lane+P(k*.154f,.043f,.008f),new V(.064f,.014f,.287f),gold,Quaternion.Euler(0,29,0));
                for(int k=-1;k<=1;k+=2)
                {
                    var edge=lane+V.right*k*.965f;
                    Tile(edge+P(0,.671f,.003f),new V(.038f,.008f,.69f),cream);
                    Tile(edge+P(0,-.801f,.884f),new V(.118f,.294f,.156f),ink);
                    Stamp(edge+P(0,-.708f,.941f),.078f,.078f,.028f,red,0,Quaternion.Euler(0,180,0));
                }
                Tile(lane+P(0,-.742f,.613f),new V(.45f,.253f,.076f),marine);
                for(int k=0;k<=j;k++)
                    Tile(lane+P((k-j*.5f)*.077f,-.696f,.618f),new V(.041f,.143f,.037f),cream);
                V beam=lane+P(0,1.21f,3.921f);
                for(int s=-1;s<=1;s+=2)Tile(beam+P(0,s*1.12f,-.21f),new V(.115f,.146f,2.416f),marine,Quaternion.Euler(s*17,0,0));
            }
            for(int j=-1;j<=1;j++)
            {
                V lamp=p+P(j*2.48f,2.967f,Deck+3.14f);
                Rod(lamp,lamp+V.up*.996f,.026f,ink);
                Rod(lamp,lamp+V.up*.23f,.264f,marine,.204f,16);
                Rod(lamp-V.up*.042f,lamp,.272f,brass,1,16);
                Rod(lamp-V.up*.132f,lamp-V.up*.038f,.132f,Cold?walnut:bulb,1.21f,16);
            }
        }

        void Station(V p,int world)
        {
            var steel=world==1?teal:0x3b4055;
            var wood=world==1?0xae704d:0x5c4e52;
            Tile(p+P(0,3.05f,Deck/2-.06f),new V(9.14f,Deck-.12f,3.9f),steel);
            for(int j=0;j<29;j++)
                Tile(p+P((j-14)*.318f,3.05f,Deck-.061f),new V(.313f,.122f,3.9f),wood+(j%3)*0x050505);
            Tile(p+P(0,1.36f,Deck+.008f),new V(8.59f,.015f,.18f),gold);
            for(int i=0;i<CoasterCourse.Count;i++)
            {
                float x=CoasterCourse.Stop(i);
                Rail(p+P(x-1.11f,1.14f,Deck),p+P(x+1.11f,1.14f,Deck),1.02f,red);
                Tile(p+P(x,1.71f,Deck+.01f),new V(.81f,.018f,.22f),gold);
            }
            var slope=Quaternion.Euler(Atan2(Deck,8)*Rad2Deg,0,0);
            var mid=p+P(0,9,Deck*.5f);
            float length=Sqrt(64+Deck*Deck);
            for(int j=0;j<29;j++)
                Tile(mid+slope*P(0,(j-14)*length/29,-.099f),new V(3.54f,.198f,length/29-.006f),wood+(j%3)*0x050505,slope);
            for(int s=-1;s<=1;s+=2)
            {
                foreach(float z in new[]{1.42f,4.77f})
                {
                    var post=p+P(s*4.41f,z,Deck);
                    Tile(post+V.up*1.767f,new V(.26f,3.53f,.26f),steel);
                    foreach(float y in new[]{.18f,.36f,2.94f,3.4f})
                        Tile(post+V.up*y,new V(.36f,.111f,.36f),gold);
                    Beam(post+V.up*2.48f,post+P(-s*.93f,0,3.46f),.118f,gold);
                }
                for(int j=0;j<16;j++)
                {
                    float h=Deck*(1-(j+.5f)/16);
                    Tile(p+P(s*1.68f,5+(j+.5f)*.5f,h*.5f),new V(.14f,h,.49f),j%2==0?steel:ink);
                }
                for(int j=0;j<=10;j++)
                {
                    float t=j/10f;
                    var v=p+P(s*1.76f,5+8*t,(1-t)*Deck);
                    Tile(v+V.up*.435f,new V(.11f,1.18f,.11f),steel);
                    Tile(v+V.up*1.08f,new V(.142f,.131f,.142f),gold);
                    Tile(p+P(s*4.51f,1.16f+t*3.74f,Deck+.51f),new V(.08f,1.02f,.08f),steel);
                }
                for(int j=0;j<9;j++)
                    Tile(p+P(s*(1.76f+.343f*j),4.9f,Deck+.51f),new V(.08f,1.02f,.08f),steel);
                foreach(float h in new[]{.12f,.62f,1.03f})
                {
                    Beam(p+P(s*1.76f,5,Deck+h),p+P(s*1.76f,13,h),.087f,gold);
                    Tile(p+P(s*4.51f,3,Deck+h),new V(.092f,.09f,3.9f),gold);
                    Tile(p+P(s*3.13f,4.9f,Deck+h),new V(2.75f,.09f,.09f),gold);
                }
                for(int j=0;j<27;j++)
                {
                    var q=Quaternion.Euler(s*17,0,0);
                    Tile(p+P((j-13)*.36f,3+s*1.23f,Deck+3.83f),new V(.36f,.16f,2.64f),j%3==0?ivory:red,q);
                    Tile(p+P((j-13)*.36f,3+s*2.47f,Deck+3.39f),new V(.36f,.28f,.16f),steel);
                    Tile(p+P((j-13)*.36f,3+s*2.57f,Deck+3.4f),new V(.087f,.09f,.055f),bulb);
                }
            }
            Tile(p+P(0,3,Deck+4.22f),new V(9.86f,.172f,.27f),gold);
        }
    }
}
