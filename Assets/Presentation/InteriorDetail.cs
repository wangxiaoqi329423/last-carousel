using UnityEngine;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace Starfall
{
    public sealed partial class Scenery
    {
        const int oak=0x86523f,linen=0xf7dfb1,jade=0x337d78;
        bool Cold=>era==Appearance.Ruins;
        void Soda(V p,int shade,float h)
        {
            V H(float t)=>p+V.up*t*h;
            Rod(p,H(.67f),.069f,shade,1,9);
            Rod(H(.67f),H(.802f),.069f,shade,.444f,9);
            Rod(H(.802f),H(.958f),.031f,shade,1,9);
            Rod(H(.958f),H(1),.038f,brass,1,8);
            Rod(H(.179f),H(.535f),.072f,linen,1,9);
            Tile(H(.346f)+V.back*.072f,new V(.057f,.054f,.011f),shade,Quaternion.Euler(0,0,45));
        }
        void Mug(V p,int shade)
        {
            Rod(p,p+V.up*.126f,.057f,shade,1.27f,12);
            Rod(p+V.up*.124f,p+V.up*.135f,.076f,ivory,1,12);
            Rod(p+V.up*.135f,p+V.up*.137f,.063f,walnut,1,12);
            for(int j=0;j<6;j++)
            {
                V Handle(float a)=>p+P(.056f+Sin(a)*.049f,0,.07f+Cos(a)*.043f);
                Rod(Handle(j*PI/6),Handle((j+1)*PI/6),.011f,shade,1,6);
            }
        }
        void Merchandise(V tray,int shelf,int bay,int index)
        {
            int[] colors={0xa63346,0x318689,0xd28237,0x864662,0x33546c,0x52825c};
            int type=(shelf+2*bay+index)%3;
            int n=type==1?5:7;
            for(int b=0;b<n;b++)
            {
                if(Cold && (b*5+bay+shelf)%4<2)continue;
                V p=tray+P((b-(n-1)*.5f)*(1.37f/n),-.044f,.036f);
                int color=colors[(b/2+2*index+bay+shelf)%colors.Length];
                if(type==0)Soda(p,color,b%3==0?.353f:.313f);
                if(type==1)
                {
                    Tile(p+V.up*.138f,new V(.232f,.276f,.19f),color);
                    Tile(p+V.up*.269f,new V(.241f,.039f,.202f),linen);
                    Tile(p+P(0,-.096f,.143f),new V(.184f,.131f,.009f),marine);
                    Stamp(p+P(0,-.103f,.147f),.105f,.114f,.012f,gold,1);
                }
                if(type==2)
                {
                    Rod(p,p+V.up*.221f,.081f,color,1,10);
                    Rod(p+V.up*.22f,p+V.up*.249f,.086f,brass,1,10);
                    Rod(p+V.up*.028f,p+V.up*.043f,.083f,cream,1,10);
                    Stamp(p+P(0,-.083f,.134f),.094f,.128f,.011f,ivory);
                }
            }
            Tile(tray+V.back*.217f,new V(1.591f,.094f,.024f),oak);
            for(int j=-1;j<=1;j++)
            {
                Tile(tray+P(.52f*j,-.237f),new V(.199f,.079f,.019f),linen);
                for(int k=0;k<3;k++)Tile(tray+P(.52f*j-.045f+.038f*k,-.25f),new V(.024f,.034f,.009f),walnut);
            }
        }
        void Broadsheet(V centre,float side,int palette)
        {
            var q=Quaternion.Euler(0,-90*side,0);
            V At(float x,float y,float z)=>centre+q*new V(x,y,-z);
            Tile(centre,new V(1.242f,1.778f,.063f),oak,q);
            Tile(At(0,0,.039f),new V(1.168f,1.69f,.034f),ivory,q);
            Tile(At(0,0,.063f),new V(1.087f,1.582f,.022f),palette,q);
            // Screen-printed Ferris wheel at dusk.
            Stamp(At(.196f,.362f,.076f),.585f,.585f,.008f,cream,0,q);
            for(int j=0;j<20;j++)
            {
                V Rim(int k)=>At(-.078f+.394f*Sin(k*PI*.1f),.071f+.394f*Cos(k*PI*.1f),.089f);
                Beam(Rim(j),Rim(j+1),.02f,ink);
                if(j%2==0)
                {
                    Beam(At(-.078f,.071f,.089f),Rim(j),.012f,ink);
                    Tile(Rim(j),new V(.069f,.068f,.034f),gold,q);
                }
            }
            for(int s=-1;s<=1;s+=2)
                Beam(At(-.078f,.071f,.101f),At(-.078f+s*.287f,-.533f,.101f),.036f,marine);
            for(int j=0;j<3;j++)
                Tile(At(0,-.553f-.064f*j,.088f),new V(.921f-j*.195f,.03f,.019f),ivory,q);
            Stamp(At(-.078f,.071f,.122f),.145f,.145f,.014f,gold,1,q);
        }

        void Coffee(V p,int tint)
        {
            // Counter machine with warming shelf, two group heads, drip tray and gauge.
            Tile(p+V.up*.036f,new V(.924f,.072f,.52f),ink);
            Tile(p+P(0,.147f,.319f),new V(.907f,.539f,.189f),tint);
            Tile(p+V.up*.555f,new V(.948f,.244f,.518f),tint);
            Tile(p+V.up*.695f,new V(.964f,.056f,.536f),brass);
            Tile(p+P(0,-.263f,.528f),new V(.878f,.146f,.025f),marine);
            for(int j=-7;j<=7;j++)Tile(p+P(j*.054f,-.102f,.078f),new V(.026f,.022f,.285f),steelEdge);
            for(int s=-1;s<=1;s+=2)
            {
                V head=p+P(s*.229f,-.127f,.43f);
                Rod(head,head-V.up*.08f,.112f,steelBlue);
                Rod(head-V.up*.08f,head-V.up*.11f,.071f,brass);
                Rod(head-V.up*.109f,head-V.up*.168f,.02f,ink);
                Rod(head-V.up*.062f,head+P(s*.146f,-.113f,-.062f),.023f,walnut);
                Mug(p+P(s*.229f,-.127f,.09f),ivory);
                for(int k=0;k<3;k++)Stamp(p+P(s*(.18f+k*.081f),-.285f,.54f),.05f,.051f,.023f,k==0?red:cream);
            }
            Stamp(p+P(0,-.291f,.565f),.186f,.186f,.046f,brass);
            Stamp(p+P(0,-.319f,.565f),.146f,.146f,.012f,ivory);
            Beam(p+P(0,-.334f,.558f),p+P(.044f,-.334f,.593f),.01f,ink);
            for(int k=-1;k<=1;k++)Mug(p+P(k*.246f,0,.725f),k==0?red:marine);
        }
        void Checkout(V p,int tint)
        {
            Tile(p+V.up*.059f,new V(.592f,.118f,.372f),marine);
            Tile(p+P(0,-.189f,.061f),new V(.486f,.052f,.024f),brass);
            Tile(p+V.up*.207f,new V(.106f,.286f,.087f),ink);
            Tile(p+V.up*.382f,new V(.618f,.377f,.078f),ink);
            Tile(p+P(0,-.042f,.382f),new V(.55f,.303f,.016f),Cold?0x222336:0x2d646d);
            if(Cold)return;
            for(int j=0;j<3;j++)
            {
                Tile(p+P(-.081f,-.055f,.464f-.059f*j),new V(.306f-.064f*j,.02f,.011f),ivory);
                Tile(p+P(.173f,-.056f,.464f-.059f*j),new V(.089f,.024f,.012f),gold);
            }
            Tile(p+P(0,-.056f,.284f),new V(.51f,.057f,.01f),tint);
        }

        void Interior(V p,int index)
        {
            int accent=new[]{cherry,jade,0x345271,0xb25437}[index];
            // Checker tile, wainscot, beams and ledger under the retail window.
            for(int j=0;j<12;j++)for(int k=0;k<12;k++)
                Tile(p+P(-5.536f+j*.471f,-2.57f+k*.462f,.01f),new V(.466f,.023f,.456f),
                    (j+k)%2==0?0x65555a:0xc5ae8d);
            for(int side=-1;side<=1;side+=2)
            {
                var wall=p+V.right*(-2.975f+side*2.793f);
                Tile(wall+V.up*.561f,new V(.064f,1.102f,5.747f),oak);
                for(int j=0;j<18;j++)
                    Tile(wall+P(-.035f*side,-2.71f+j*.307f,.56f),new V(.063f,.997f,.283f),walnut);
                Tile(wall+V.up*1.138f,new V(.207f,.103f,5.749f),brass);
                for(int j=0;j<2;j++)Broadsheet(wall+P(-side*.057f,-1.32f+2*j,2.067f),-side,j==0?accent:0x397780);
            }
            for(int k=0;k<6;k++)
                Tile(p+P(-2.982f,-2.43f+k*1.008f,3.147f),new V(5.696f,.158f,.098f),oak);
            for(int j=-1;j<=1;j++)
            {
                var v=p+P(-3.024f+1.756f*j,2.412f);
                Tile(v+V.up*.504f,new V(1.751f,1.01f,.627f),walnut);
                Tile(v+V.up*1.01f,new V(1.768f,.099f,.764f),oak);
                for(int s=-1;s<=1;s+=2)
                {
                    Tile(v+P(s*.427f,-.327f,.51f),new V(.819f,.86f,.047f),accent);
                    Tile(v+P(s*.427f,-.349f,.51f),new V(.714f,.758f,.03f),marine);
                    Stamp(v+P(.129f*s,-.406f,.657f),.073f,.073f,.084f,gold);
                }
                Tile(v+P(0,.077f,2.824f),new V(1.539f,.398f,.193f),accent);
                Seal(v+P(0,-.053f,2.824f),.354f);
                for(int s=-1;s<=1;s+=2)for(int n=0;n<3;n++)
                    Tile(v+P(s*.464f,-.046f,2.751f+n*.072f),new V(.492f-.068f*n,.025f,.03f),cream);
                var lamp=p+P(-3.024f+1.756f*j,-2.283f,2.587f);
                Rod(lamp+V.up*.076f,lamp+V.up*.334f,.234f,accent,.31f,16);
                Rod(lamp+V.up*.061f,lamp+V.up*.096f,.244f,gold,1,16);
            }
            for(int k=0;k<5;k++)
            {
                var tray=p+P(-4.043f+k*.423f,-3,1.215f);
                Tile(tray+V.up*.032f,new V(.388f,.064f,.457f),oak);
                for(int j=0;j<2;j++)
                    Soda(tray+P((j-.5f)*.159f,.062f,.064f),k%2==0?teal:accent,.278f+k*.013f);
                Tile(tray+P(0,-.207f,.126f),new V(.237f,.142f,.027f),linen);
                Stamp(tray+P(0,-.232f,.126f),.106f,.118f,.019f,accent,1);
            }
            Checkout(p+P(-1.328f,-3,1.226f),accent);
            Coffee(p+P(-5.122f,-3,1.227f),accent);
            for(int k=0;k<4;k++)
                Tile(p+P(-.558f,-3,1.239f+k*.041f),new V(.432f,.039f,.319f),k%2==0?ivory:accent);
            // Preserve the original passage into the washrooms.
            for(int j=0;j<2;j++)
            {
                var q=p+V.right*(j*3);
                Rod(q+P(.25f,-.74f,.905f),q+P(.25f,-.74f,1.164f),.034f,steelEdge);
                Rod(q+P(.25f,-.74f,1.164f),q+P(.481f,-.74f,1.164f),.032f,steelEdge);
                Rod(q+P(.481f,-.74f,1.164f),q+P(.481f,-.74f,1.092f),.032f,steelEdge);
                for(int k=-1;k<=1;k+=2)
                {
                    Tile(q+P(.265f,-.74f+k*.528f,1.53f),new V(.075f,.875f,.068f),brass);
                    Tile(q+P(.265f,-.74f,1.53f+k*.409f),new V(.075f,.071f,1.11f),brass);
                }
                Tile(q+P(2.02f,.667f,1.118f),new V(1.471f,2.097f,.045f),oak);
                Tile(q+P(2.02f,.615f,1.118f),new V(1.348f,1.981f,.077f),accent);
                Stamp(q+P(2.56f,.547f,1.089f),.104f,.104f,.103f,brass);
            }
        }
        void Operator(V p)
        {
            Tile(p+P(.466f,-.402f,1.195f),new V(.948f,.109f,.473f),steelBlue);
            Tile(p+P(.466f,-.402f,1.266f),new V(.923f,.048f,.462f),steelEdge);
            for(int i=0;i<4;i++)for(int j=0;j<2;j++)
            {
                var c=p+P(.207f+i*.117f,-.498f+.152f*j,1.289f);
                Rod(c,c+V.up*.028f,.041f,ink);
                Rod(c+V.up*.028f,c+V.up*.056f,.034f,(i+j)%2==0?teal:gold);
            }
            var stop=p+P(.762f,-.401f,1.29f);
            Rod(stop,stop+V.up*.052f,.106f,gold);
            Rod(stop+V.up*.052f,stop+V.up*.135f,.063f,ink);
            Rod(stop+V.up*.114f,stop+V.up*.178f,.094f,red,1.06f,16);
            for(int s=-1;s<=1;s+=2)
            {
                var axis=p+P(-.46f+.164f*s,-.492f,1.361f);
                Stamp(axis,.263f,.263f,.042f,brass);
                Stamp(axis+V.back*.033f,.218f,.218f,.035f,linen);
                Beam(axis+V.back*.057f,axis+P(.058f*s,-.057f,.063f),.012f,red);
                Stamp(axis+V.back*.064f,.036f,.036f,.024f,ink);
                Tile(p+P(.515f*s,.681f,1.836f),new V(.796f,.859f,.047f),oak);
            }
            Tile(p+P(.515f,.649f,1.85f),new V(.721f,.781f,.036f),linen);
            for(int k=0;k<8;k++)
            {
                var row=p+P(.51f,.622f,2.16f-.087f*k);
                Tile(row,new V(.63f,.021f,.027f),k==0?red:brass);
                for(int j=0;j<4;j++)Tile(row+P(-.244f+.16f*j,-.014f,-.038f),new V(.092f,.013f,.015f),marine);
            }
            Tile(p+P(-.515f,.65f,1.836f),new V(.736f,.791f,.048f),marine);
            if(!Cold)for(int k=0;k<11;k++)
            {
                V Graph(int j)=>p+P(-.822f+j*.055f,.609f,1.87f+.194f*Sin(j*.63f));
                Beam(Graph(k),Graph(k+1),.027f,0x83e1a1);
            }
            for(int j=0;j<4;j++)Stamp(p+P(-.755f+.157f*j,.61f,1.558f),.071f,.071f,.034f,Cold?walnut:j==3?red:gold);
        }
    }
}
