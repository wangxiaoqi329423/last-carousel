using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;

namespace Starfall
{
    // Decorative skins are batched separately from the walkable structure.
    // Keep the collision surface of the matching counter, fence or roof.
    public sealed partial class Scenery
    {
        const int marine=0x15314a, mint=0x468c8c, cream=0xffdda1, enamel=0xaf2942;
        readonly Dictionary<long,Mesh> stamps=new Dictionary<long,Mesh>();
        // Extrude a bevelled medallion, eight point star or half-round fabric drop.
        void Stamp(V at,float width,float height,float depth,int color,int shape=0,Quaternion rot=default)
        {
            long key=((long)color<<4)+shape;
            if(!stamps.TryGetValue(key,out var part))
            {
                int count=shape==2?11:16;
                var vertices=new List<V>();var faces=new List<int>();var colors=new List<Color32>();
                V Rim(int j)
                {
                    float a=shape==2?PI*j/(count-1):2*PI*j/count;
                    float r=shape!=1?1:j%2==1?.33f:j%4==0?1:.69f;
                    return new V(.5f*Cos(a)*r,-(shape==2?1:.5f)*Sin(a)*r,0);
                }
                void Tri(V a,V b,V c,float brightness)
                {
                    var col=new Color32((byte)Min(255,((color>>16)&255)*brightness),(byte)Min(255,((color>>8)&255)*brightness),(byte)Min(255,(color&255)*brightness),0);
                    int k=vertices.Count;
                    vertices.Add(a);vertices.Add(b);vertices.Add(c);
                    colors.Add(col);colors.Add(col);colors.Add(col);
                    faces.Add(k);faces.Add(k+1);faces.Add(k+2);
                }
                V mid=shape==2?V.down*.12f:V.zero;
                for(int i=0;i<count;i++)
                {
                    var a=Rim(i);var b=Rim((i+1)%count);
                    var c=a*.88f+V.back*.42f;var d=b*.88f+V.back*.42f;
                    var u=a+V.forward*.48f;var v=b+V.forward*.48f;
                    Tri(mid+V.back*(shape==1?1.24f:.5f),c,d,shape==1 && i%2==0?.74f:1);
                    Tri(c,a,b,.89f);Tri(c,b,d,.89f);
                    Tri(a,u,v,.71f);Tri(a,v,b,.71f);Tri(mid+V.forward*.48f,v,u,.87f);
                }
                part=new Mesh{name="Festival moulding"};
                part.SetVertices(vertices);part.SetColors(colors);part.SetTriangles(faces,0);
                part.RecalculateNormals();views.Own(part);stamps[key]=part;
            }
            batch.Add(new CombineInstance{mesh=part,transform=Matrix4x4.TRS(at,rot==default?Quaternion.identity:rot,new V(width,height,depth))});
        }
        void Seal(V p,float size,Quaternion q=default)
        {
            if(q==default)q=Quaternion.identity;
            V f=q*V.back*size;
            Stamp(p,size,size,size*.12f,gold,0,q);
            Stamp(p+f*.068f,size*.87f,size*.87f,size*.063f,marine,0,q);
            Stamp(p+f*.116f,size*.69f,size*.76f,size*.068f,cream,1,q);
            Stamp(p+f*.202f,size*.13f,size*.13f,size*.057f,red,0,q);
        }
        void Fringe(V p,float span,int number,int color,Quaternion q)
        {
            for(int j=0;j<number;j++)
            {
                var point=p+q*V.right*(span*((j+.5f)/number-.5f));
                Stamp(point,span/number,.245f,.069f,gold,2,q);
                Stamp(point+V.up*.026f+q*V.back*.019f,span/number*.969f,.226f,.07f,j%2==0?color:ivory,2,q);
            }
        }
        void Marquee(V p,float half,float length,int paint)
        {
            float a=half+.268f,b=length*.5f+.248f;
            int panels=CeilToInt(a*2.17f)*2+1;
            float pitch=Atan2(.56f,b)*Rad2Deg;
            int line=paint==teal?marine:enamel;
            for(int s=-1;s<=1;s+=2)
            {
                Quaternion tilt=Quaternion.Euler(pitch*s,0,0);
                for(int i=0;i<panels;i++)
                {
                    float x=a*((i+.5f)*2/panels-1);
                    Tile(p+P(x,s*b*.5f,3.54f),new V(2*a/panels,.096f,Sqrt(b*b+.56f*.56f)),i%2==0?paint:line,tilt);
                }
                Tile(p+P(0,s*b,3.18f),new V(a*2+.11f,.213f,.12f),marine);
                Tile(p+P(0,s*b,3.278f),new V(a*2+.15f,.055f,.153f),gold);
                Fringe(p+P(0,s*(b+.023f),3.052f),2*a,panels,paint,Quaternion.Euler(0,s<0?0:180,0));
                for(int j=-panels/2;j<=panels/2;j++)
                    Stamp(p+P(j*2*a/panels,s*(b+.074f),3.163f),.094f,.094f,.067f,bulb,0,Quaternion.Euler(0,s<0?0:180,0));
                for(int k=-1;k<=1;k+=2)
                {
                    V post=p+P(s*half,k*length*.46f);
                    Tile(post+V.up*.45f,new V(.201f,.9f,.201f),line);
                    foreach(float y in new[]{.14f,.902f,2.35f,2.93f})
                        Tile(post+V.up*y,new V(.233f,.072f,.233f),gold);
                    Beam(post+V.up*2.39f,post+P(-s*.61f,0,3.01f),.082f,brass);
                    Beam(post+V.up*2.39f,post+P(0,-k*.61f,3.01f),.082f,brass);
                    Beam(p+P(s*a,0,3.85f),p+P(s*a,k*b,3.26f),.097f,gold);
                    Tile(p+P(s*a,k*b*.5f,3.49f),new V(.082f,.49f,b*.97f),line,Quaternion.Euler(k*pitch*.6f,0,0));
                }
                Tile(p+P(s*a,0,3.08f),new V(.126f,.3f,b*2),marine);
                Tile(p+P(s*a,0,2.96f),new V(.146f,.047f,b*2),gold);
            }
            Tile(p+V.up*3.865f,new V(a*2+.19f,.11f,.146f),brass);
            Seal(p+P(0,-b-.102f,3.4f),.83f);
            for(int s=-1;s<=1;s+=2)for(int i=0;i<3;i++)
                Tile(p+P(s*(.34f+.078f*i),-b-.082f,3.3f+i*.094f),new V(.884f-i*.156f,.061f,.078f),gold);
        }

        void TicketCourt(V o)
        {
            for(int s=-1;s<=1;s+=2)
            {
                foreach(float x in new[]{6.74f,12.46f,18.18f})
                {
                    var tower=o+P(x*s,-37.302f);
                    Tile(tower+P(0,0,2.393f),new V(1.28f,4.34f,.086f),marine);
                    Tile(tower+P(0,-.058f,2.4f),new V(1.071f,4.1f,.057f),teal);
                    for(int k=-1;k<=1;k+=2)
                    {
                        Tile(tower+P(k*.72f,-.055f,2.4f),new V(.134f,4.58f,.166f),walnut);
                        Tile(tower+P(k*.597f,-.073f,2.4f),new V(.061f,4.36f,.103f),gold);
                        for(int j=0;j<11;j++)
                            Stamp(tower+P(k*.722f,-.151f,.68f+j*.338f),.083f,.083f,.064f,bulb);
                    }
                    foreach(float y in new[]{.225f,.437f,4.33f,4.51f})
                        Tile(tower+P(0,1.302f,y),new V(1.82f,.118f,2.948f),y<.24f?marine:brass);
                    for(int j=-2;j<=2;j++)
                    {
                        float h=1.53f-.29f*Abs(j);
                        Tile(tower+P(j*.169f,-.1f,1.3f+h*.5f),new V(.075f,h,.07f),gold);
                        Tile(tower+P(j*.169f,-.105f,3.75f-h*.3f),new V(.054f,h*.6f,.07f),gold);
                    }
                    Seal(tower+P(0,-.15f,2.7f),1.02f);
                    Stamp(tower+P(0,-.108f,.926f),.5f,.56f,.104f,cream,1);
                    Tile(tower+P(0,1.3f,8.196f),new V(.052f,1.08f,.052f),gold);
                    Stamp(tower+P(0,1.3f,8.585f),.54f,.714f,.16f,gold,1);
                }
                foreach(float x in new[]{9.611f,15.331f})
                {
                    var booth=o+P(s*x,-37.24f);
                    Tile(booth+P(0,0,.224f),new V(3.98f,.406f,.175f),marine);
                    for(int k=-1;k<=1;k++)
                    {
                        Tile(booth+P(k*1.147f,-.02f,.789f),new V(1.058f,.57f,.086f),gold);
                        Tile(booth+P(k*1.147f,-.062f,.789f),new V(.977f,.481f,.064f),cherry);
                        Stamp(booth+P(k*1.147f,-.124f,.789f),.354f,.373f,.079f,gold,1);
                        Tile(booth+P(k*.98f,-.072f,1.973f),new V(.878f,1.265f,.045f),0x294359);
                        Tile(booth+P(k*.98f,-.106f,2.343f),new V(.93f,.037f,.039f),gold);
                        for(int j=0;j<2;j++)
                        {
                            var offset=booth+P(k*.98f-.297f+.115f*j,-.102f,1.91f);
                            Tile(offset,new V(j==0?.064f:.024f,.727f,.012f),0x517582,Quaternion.Euler(0,0,-22));
                        }
                    }
                    for(int k=0;k<13;k++)
                        Tile(booth+P((k-6)*.31f,1.11f,3.865f),new V(.31f,.134f,3.65f),k%2==0?enamel:cream,Quaternion.Euler(-10,0,0));
                    Tile(booth+P(0,-.69f,3.57f),new V(4.17f,.147f,.136f),walnut);
                    Fringe(booth+P(0,-.733f,3.503f),4.08f,13,enamel,Quaternion.identity);
                }
            }
            var roof=o+P(0,-36,3.98f);
            for(int j=-7;j<=7;j++)
            {
                Tile(roof+V.right*j*.302f,new V(.30f,.17f,2.91f),j%2==0?marine:teal);
                Stamp(roof+P(j*.302f,-1.467f,-.1f),.09f,.09f,.08f,bulb);
            }
            Fringe(roof+P(0,-1.437f,-.24f),4.54f,15,cherry,Quaternion.identity);
            Seal(roof+P(0,-1.504f,.09f),.79f);
            // Crown rises above the lettering, not in front of it.
            var top=o+P(0,-36,9.061f);
            Seal(top,1.901f);
            for(int j=0;j<13;j++)
            {
                float a=j*PI/12;
                var ray=new V(Cos(a),Sin(a),0);
                Beam(top+ray*.886f,top+ray*(j%2==0?1.57f:1.245f),.068f,gold);
                Stamp(top+ray*(j%2==0?1.57f:1.245f),.139f,.139f,.154f,bulb);
            }
            for(int j=1;j<60;j++)
            {
                float x=-6.89f+13.78f*j/60;
                float y=4.865f+1.667f*Sin(PI*j/60);
                Stamp(o+P(x,-36.128f,y+.053f),.088f,.088f,.071f,bulb);
            }
        }

        void Arcade(V p,int index)
        {
            // Standing seam roof and ridge cap, individual brass ribs.
            for(int s=-1;s<=1;s+=2)
            {
                var q=Quaternion.Euler(19*s,0,0);
                for(int j=-12;j<=12;j++)
                {
                    Tile(p+P(j*.543f,2*s,4.234f),new V(.544f,.139f,4.28f),j%2==0?marine:0x244456,q);
                    Tile(p+P(j*.543f+.267f,2*s,4.307f),new V(.042f,.083f,4.28f),mint,q);
                }
                Tile(p+P(0,3.989f*s,3.555f),new V(13.77f,.21f,.191f),brass);
                for(int k=-1;k<=1;k+=2)
                {
                    Beam(p+P(s*6.79f,0,5.02f),p+P(s*6.79f,k*4.052f,3.598f),.14f,gold);
                    for(int j=0;j<12;j++)
                    {
                        float h=1.354f-j*.109f;
                        Tile(p+P(s*6.69f,k*(j+.5f)*.326f,3.54f+h*.5f),new V(.147f,h,.327f),marine);
                    }
                }
                Tile(p+P(s*5.985f,0,.34f),new V(.183f,.68f,5.98f),marine);
                for(int j=-1;j<=1;j++)
                {
                    V pane=p+P(s*6.026f,j*1.847f,1.995f);
                    Tile(pane,new V(.061f,1.936f,1.584f),walnut);
                    Tile(pane+V.right*s*.04f,new V(.052f,1.733f,1.374f),0x315269);
                    for(int k=-1;k<=1;k++)
                        Tile(pane+P(s*.093f,k*.351f),new V(.049f,1.73f,.039f),brass);
                    Tile(pane+P(s*.091f,0,.41f),new V(.056f,.047f,1.413f),brass);
                    Tile(pane+P(s*.081f,0,-.964f),new V(.192f,.11f,1.748f),gold);
                }
                Tile(p+P(0,3.974f*s,3.266f),new V(13.587f,.36f,.126f),marine);
                for(int j=-19;j<=19;j++)
                    Stamp(p+P(j*.342f,4.061f*s,3.27f),.106f,.106f,.09f,bulb);
            }
            Tile(p+V.up*4.96f,new V(13.81f,.17f,.225f),gold);
            foreach(float x in new[]{-5.89f,-.06f,2.91f,5.89f})
            {
                Tile(p+P(x,-3.03f,1.607f),new V(.265f,3.214f,.173f),marine);
                Tile(p+P(x,-3.122f,1.625f),new V(.097f,3.031f,.03f),mint);
                foreach(float y in new[]{.24f,.475f,2.654f,2.871f,3.011f})
                    Tile(p+P(x,-3.077f,y),new V(.357f,.09f,.253f),gold);
            }
            for(int j=0;j<5;j++)
            {
                V panel=p+P(-5.21f+j*1.109f,-3.036f,.572f);
                Tile(panel,new V(1.043f,.851f,.049f),brass);
                Tile(panel+V.back*.024f,new V(.951f,.748f,.053f),marine);
                Stamp(panel+V.back*.071f,.418f,.55f,.069f,gold,1);
            }
            for(int j=0;j<3;j++)
            {
                V point=p+P(-4.78f+j*1.756f,2.719f,1.94f);
                Tile(point,new V(1.618f,2.504f,.137f),walnut);
                Tile(point+V.back*.082f,new V(1.455f,2.277f,.083f),marine);
                for(int k=0;k<3;k++)
                {
                    var tray=point+P(0,-.242f,k*.48f-.851f);
                    Tile(tray,new V(1.58f,.072f,.433f),brass);
                    Merchandise(tray,k,j,index);
                }
                var light=p+P(-4.78f+j*1.756f,-2.283f,2.576f);
                Tile(light+V.up*.37f,new V(.039f,.736f,.039f),ink);
                Stamp(light,.268f,.268f,.246f,Cold?0x635655:bulb);
            }
            for(int j=0;j<2;j++)
            {
                V plaque=p+P(.76f+3*j,-3.053f,1.786f);
                Tile(plaque,new V(1.16f,1.85f,.087f),brass);
                Tile(plaque+V.back*.041f,new V(1.037f,1.736f,.061f),marine);
                Stamp(plaque+P(0,-.088f,.478f),.231f,.231f,.049f,cream);
                Tile(plaque+P(0,-.103f,.022f),new V(.213f,.572f,.034f),cream);
                for(int s=-1;s<=1;s+=2)
                {
                    Beam(plaque+P(.129f*s,-.106f,.276f),plaque+P(.273f*s,-.106f,-.17f),.081f,cream);
                    Tile(plaque+P(.084f*s,-.102f,-.46f),new V(.089f,.419f,.046f),cream);
                    if(j==1)Beam(plaque+P(.043f*s,-.103f,.114f),plaque+P(.157f*s,-.103f,-.254f),.134f,cream);
                }
            }
            Fringe(p+P(0,-4.003f,3.091f),13.43f,33,cherry,Quaternion.identity);
            Seal(p+P(0,-4.094f,3.891f),1.42f);
            for(int s=-1;s<=1;s+=2)for(int j=0;j<4;j++)
                Tile(p+P(s*(1.41f-.141f*j),-4.066f,3.59f+j*.14f),new V(2.38f-.431f*j,.084f,.085f),gold);
        }

        void Belfry(V p)
        {
            const int stone=0x4b5062,lead=0x202239,stoneEdge=0x848293,iron=0x232336;
            int amber=era==Appearance.Festival?0xffcf89:0x616377;
            int glass=era==Appearance.Festival?0xb45651:0x372f43;
            for(int s=-1;s<=1;s+=2)
            {
                var wing=p+P(s*4.93f,-3.156f);
                foreach(float height in new[]{1.32f,1.61f,5.464f,8.34f,8.723f})
                {
                    Tile(wing+V.up*height,new V(4.457f,.187f,.248f),stone);
                    Tile(wing+V.up*(height+.092f),new V(4.501f,.062f,.3f),stoneEdge);
                }
                for(int j=0;j<4;j++)
                {
                    var axis=p+P(s*(2.806f+1.382f*j),-3.215f);
                    Tile(axis+V.up*4.789f,new V(.216f,7.616f,.23f),stone);
                    Tile(axis+P(0,-.131f,4.789f),new V(.078f,7.616f,.065f),stoneEdge);
                    foreach(float h in new[]{1.271f,1.97f,5.187f,5.778f,8.404f})
                        Tile(axis+V.up*h,new V(.338f,.234f,.361f),iron);
                    if(j==3)continue;
                    var a=axis+V.right*(.691f*s);
                    Tile(a+V.up*3.117f,new V(.958f,2.173f,.121f),lead);
                    Tile(a+P(0,-.087f,3.18f),new V(.753f,1.861f,.087f),glass);
                    Tile(a+P(0,-.154f,3.18f),new V(.064f,1.86f,.075f),iron);
                    for(int k=-1;k<=1;k+=2)
                    {
                        Tile(a+P(k*.192f,-.139f,3.357f),new V(.232f,1.436f,.035f),amber);
                        Tile(a+P(k*.483f,-.107f,3.071f),new V(.097f,2.22f,.135f),stoneEdge);
                        Beam(a+P(k*.484f,-.103f,4.158f),a+P(k*.337f,-.103f,4.665f),.105f,stoneEdge);
                        Beam(a+P(k*.337f,-.103f,4.665f),a+P(0,-.103f,5.057f),.105f,stoneEdge);
                    }
                    foreach(float h in new[]{2.59f,3.201f,3.841f})
                        Tile(a+P(0,-.161f,h),new V(.862f,.062f,.074f),lead);
                    Stamp(a+P(0,-.133f,4.429f),.405f,.405f,.107f,brass);
                    Stamp(a+P(0,-.196f,4.429f),.247f,.271f,.084f,amber,1);
                    Stamp(a+P(0,-.051f,7.063f),1.075f,1.975f,.121f,lead);
                    Stamp(a+P(0,-.127f,7.063f),.797f,1.587f,.08f,stone);
                    Stamp(a+P(0,-.198f,7.063f),.657f,1.348f,.088f,brass,1);
                    Tile(a+V.up*2,new V(1.147f,.175f,.36f),stoneEdge);
                }
                // Eight-sided tower bands and leaded glass.
                var spire=p+V.right*(5.799f*s);
                for(int j=0;j<8;j++)
                {
                    var rot=Quaternion.Euler(0,45*j+22.5f,0);
                    foreach(float h in new[]{9.17f,12.26f,12.508f})
                        Tile(spire+rot*P(0,-2.489f,h),new V(2.092f,.11f,.188f),h>12.4f?brass:stone,rot);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    var pane=spire+P(.696f*j,-2.572f,10.92f);
                    Tile(pane,new V(.062f,2.594f,.056f),iron);
                    foreach(float h in new[]{-.646f,.053f,.693f})
                        Tile(pane+V.up*h,new V(.579f,.057f,.068f),iron);
                    Tile(pane+V.down*1.326f,new V(.8f,.182f,.32f),stoneEdge);
                }
                for(int j=0;j<7;j++)
                {
                    float x=s*(.179f+.29f*j);
                    Tile(p+P(x,-3.367f,3.51f),new V(.27f,4.873f,.123f),j%2==0?walnut:0x402838);
                }
                foreach(float h in new[]{1.499f,3.671f,5.695f})
                {
                    Tile(p+P(s*1.043f,-3.45f,h),new V(1.988f,.149f,.097f),iron);
                    for(int j=0;j<6;j++)Stamp(p+P(s*(.31f+.305f*j),-3.509f,h),.063f,.063f,.045f,gold);
                }
                Stamp(p+P(.371f*s,-3.481f,3.114f),.269f,.343f,.111f,brass);
                Beam(p+P(.371f*s,-3.55f,3.26f),p+P(.371f*s,-3.55f,2.913f),.077f,gold);
                Beam(p+P(s*2.51f,-3.311f,5.966f),p+P(0,-3.311f,7.996f),.166f,stoneEdge);
            }
            for(int j=0;j<32;j++)
            {
                float a=PI*j/16;
                var dir=new V(Cos(a),Sin(a),0);
                var pivot=p+P(0,-3.438f,8.979f);
                Stamp(pivot+dir*1.349f,.126f,.126f,.161f,j%4==0?amber:brass);
                if(j%2==0)Beam(pivot+dir*1.421f,pivot+dir*(j%4==0?1.919f:1.626f),.068f,brass);
            }
        }
        void CarSkin(Transform car)
        {
            for(int s=-1;s<=1;s+=2)
            {
                Tile(P(s*.831f,0,.604f),new V(.047f,.393f,1.26f),marine);
                Tile(P(s*.859f,0,.598f),new V(.025f,.289f,1.253f),mint);
                Tile(P(s*.759f,0,.829f),new V(.19f,.057f,1.296f),gold);
                Tile(P(s*.76f,.04f,.863f),new V(.159f,.048f,.818f),walnut);
                var rot=Quaternion.Euler(0,-s*90,0);
                Seal(P(s*.876f,0,.593f),.369f,rot);
                for(int j=-1;j<=1;j+=2)
                {
                    Tile(P(s*.883f,j*.38f,.591f),new V(.023f,.048f,.458f),gold);
                    Tile(P(s*.844f,j*.579f,.462f),new V(.072f,.71f,.076f),brass);
                    Stamp(P(s*.928f,j*.396f,.18f),.186f,.186f,.031f,brass,0,rot);
                    Stamp(P(s*.949f,j*.396f,.18f),.125f,.125f,.024f,ink,0,rot);
                    Stamp(P(s*.964f,j*.396f,.18f),.075f,.075f,.019f,cream,0,rot);
                }
                Tile(P(s*.352f,.571f,.65f),new V(.662f,.49f,.048f),brass);
                Tile(P(s*.352f,.6f,.65f),new V(.606f,.44f,.035f),cherry);
                for(int j=0;j<3;j++)Tile(P(s*(.182f+.078f*j),.631f,.579f+j*.076f),new V(.345f,.033f,.024f),gold);
                Tile(P(s*.707f,.563f,.659f),new V(.064f,.623f,.111f),walnut);
            }
            Seal(P(0,.642f,.633f),.417f,Quaternion.Euler(0,180,0));
            Tile(P(0,-.68f,.314f),new V(1.649f,.066f,.042f),brass);
            Seal(P(0,-.695f,.338f),.314f);
            WheelTrucks();
            views.BindTrim(ModelKey.CoasterCar,car,FinishDetail("Comet coach trim",car,true));
        }
        GameObject FinishDetail(string label,Transform parent,bool local=false)
        {
            if(!local)
            {
                var inverse=parent.worldToLocalMatrix;
                for(int j=0;j<batch.Count;j++)
                {
                    var part=batch[j];part.transform=inverse*part.transform;batch[j]=part;
                }
            }
            var mesh=new Mesh{name=label,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            mesh.CombineMeshes(batch.ToArray());batch.Clear();views.Own(mesh);
            var t=Obj(label,V.zero,parent);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=views.Structural;
            return t.gameObject;
        }
        readonly List<(V position,float half,float length,int tint)> roofs=new List<(V,float,float,int)>();
        void FestivalDetail(V o,Transform landscape,Transform manor)
        {
            foreach(var roof in roofs)
            {
                Marquee(roof.position,roof.half,roof.length,roof.tint);
                if(roof.tint==cherry)
                {
                    Operator(roof.position);
                    V desk=roof.position+P(0,-.935f,.52f);
                    Tile(desk,new V(2.178f,.866f,.054f),brass);
                    Tile(desk+V.back*.034f,new V(2.094f,.761f,.052f),marine);
                    for(int j=-4;j<=4;j++)
                        Tile(desk+P(.223f*j,-.062f),new V(.111f,.707f,.031f),teal);
                    Seal(desk+V.back*.086f,.552f);
                    Tile(roof.position+P(0,.791f,1.87f),new V(2.11f,1.246f,.069f),walnut);
                    Tile(roof.position+P(0,.747f,1.87f),new V(1.929f,1.072f,.052f),marine);
                    for(int k=-1;k<=1;k++)
                        Tile(roof.position+P(.494f*k,.711f,1.87f),new V(.047f,1.088f,.043f),brass);
                }
                FinishDetail("Scalloped canopy",l.origin);
            }
            foreach(var p in GardenPlan.Seats)SeatingDetails(o+p);
            FinishDetail("Bench carpentry",l.origin);
            Grove();
            TicketCourt(o);
            views.BindTrim(ModelKey.Landscape,landscape,FinishDetail("Ticket court gilding",landscape));
            Belfry(o+sites[5]);
            views.BindTrim(ModelKey.Manor,manor,FinishDetail("Belfry tracery",manor));
            for(int index=0;index<Service.Length;index++)
            {
                var p=Service[index];
                Arcade(o+p,index);
                Interior(o+p,index);
                FinishDetail("Arcade",l.origin);
            }
            PlatformTrim(o+sites[2]);
            FinishDetail("Station fixtures",l.origin);
            foreach(var car in l.cars)CarSkin(car);
        }
    }
}
