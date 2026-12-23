using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;
using V=UnityEngine.Vector3;

namespace Starfall
{
    // Reusable tapered solids aligned from a to b. Split normals at the caps,
    // share the side normals and bevel the rims to catch the evening light.
    public sealed partial class Scenery
    {
        readonly Dictionary<(int,int,int),Mesh> turned=new Dictionary<(int,int,int),Mesh>();
        void Rod(V a,V b,float radius,int color,float endScale=1,int n=10)
        {
            int taper=RoundToInt(endScale*100);
            var key=(color,taper,n);
            if(!turned.TryGetValue(key,out var m))
            {
                var v=new List<V>();var c=new List<Color32>();var tris=new List<int>();
                void Ring(float z,float r,float shade)
                {
                    for(int k=0;k<n;k++)
                    {
                        float t=k*2*PI/n;
                        v.Add(new V(Cos(t)*r,Sin(t)*r,z));
                        c.Add(new Color32((byte)Min(255,(color>>16)*shade),(byte)Min(255,((color>>8)&255)*shade),(byte)Min(255,(color&255)*shade),0));
                    }
                }
                Ring(0,.91f,.81f);Ring(.041f,1,.93f);Ring(.959f,endScale,1);Ring(1,endScale*.91f,1.1f);
                Ring(0,.91f,.86f);Ring(1,.91f*endScale,.96f);
                for(int j=0;j<3;j++)for(int k=0;k<n;k++)
                {
                    int u=n*j+k,w=n*j+(k+1)%n;
                    tris.AddRange(new[]{u,w,u+n,w,w+n,u+n});
                }
                for(int k=1;k<n-1;k++)
                    tris.AddRange(new[]{4*n,4*n+k+1,4*n+k,5*n,5*n+k,5*n+k+1});
                m=new Mesh{name="Turned section"};
                m.SetVertices(v);m.SetColors(c);m.SetTriangles(tris,0);m.RecalculateNormals();
                turned[key]=m;views.Own(m);
            }
            var dir=b-a;
            batch.Add(new CombineInstance{mesh=m,transform=Matrix4x4.TRS(a,Quaternion.FromToRotation(V.forward,dir.normalized),new V(radius,radius,dir.magnitude))});
        }
        void Bolt(V p,V normal,float r)
        {
            Rod(p,p+normal*r*.32f,r,0x192737,1,10);
            Rod(p+normal*r*.32f,p+normal*r*.94f,r*.745f,0xd5b389,1,6);
        }
        const int steelBlue=0x34465b,steelEdge=0x96acb2,oxide=0x844339;

        // The wheel tread already exists in the imported mesh. Saddle, safety
        // fairing and side rollers share its local coordinates on the moving car.
        void WheelTrucks()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V outwards=s*V.right;
                Tile(P(s*.842f,0,.353f),new V(.105f,.135f,1.304f),steelBlue);
                Tile(P(s*.893f,0,.334f),new V(.024f,.038f,1.265f),steelEdge);
                Tile(P(s*.872f,0,.209f),new V(.08f,.172f,.354f),ink);
                for(int k=-2;k<=2;k++)
                    Tile(P(s*.918f,.055f*k,.212f),new V(.022f,.113f,.024f),steelEdge,Quaternion.Euler(-27,0,0));
                for(int j=-1;j<=1;j+=2)
                {
                    V axle=P(.825f*s,.396f*j,.18f);
                    var hub=axle+outwards*.144f;
                    for(int i=-1;i<=1;i+=2)
                    {
                        var lug=axle+P(.111f*s,.166f*i,.201f);
                        Rod(hub,lug,.039f,steelBlue,1.25f);
                        Rod(lug-outwards*.109f,lug+outwards*.021f,.065f,steelBlue);
                        Bolt(lug+outwards*.022f,outwards,.041f);
                    }
                    Rod(hub-outwards*.009f,hub+outwards*.033f,.091f,steelBlue,1,16);
                    Rod(hub+outwards*.033f,hub+outwards*.048f,.072f,brass,1,16);
                    Bolt(hub+outwards*.048f,outwards,.052f);
                    V lateral=P(.996f*s,.396f*j,-.076f);
                    Rod(lateral-V.up*.045f,lateral+V.up*.045f,.078f,ink,1,16);
                    Rod(lateral,lateral+V.up*.178f,.035f,steelEdge);
                    Rod(hub,lateral+V.up*.153f,.047f,steelBlue);
                    Bolt(lateral+V.up*.094f,outwards,.032f);
                }
                var link=P(0,s*.618f,.195f);
                Tile(link,new V(.428f,.126f,.223f),steelBlue);
                for(int k=-1;k<=1;k+=2)
                    Bolt(link+P(k*.151f,s*.111f),V.forward*s,.044f);
            }
        }

        void LiftHardware(Transform towerAnchor)
        {
            V centre=V.forward*2.53f;
            for(int i=0;i<4;i++)
            {
                var q=Quaternion.Euler(0,i*90,0);
                V outward=q*V.forward;
                V post=outward*1.566f;
                V channel=post+outward*.206f;
                Tile(channel+V.up*15.02f,new V(.197f,29.93f,.122f),steelBlue,q);
                Tile(channel+outward*.064f+V.up*15.02f,new V(.121f,29.93f,.033f),steelEdge,q);
                for(int k=0;k<12;k++)
                {
                    V at=post+V.up*(.32f+k*2.515f);
                    Rod(at-V.up*.14f,at+V.up*.14f,.234f,steelBlue,1,12);
                    Tile(at+outward*.226f,new V(.444f,.172f,.114f),brass,q);
                    foreach(float sign in new[]{-1f,1f})
                        Bolt(at+q*P(sign*.143f,.285f),outward,.057f);
                }
                V piston=q*P(.765f,.765f);
                Rod(piston,piston+V.up*1.14f,.187f,enamel);
                Rod(piston+V.up*1.14f,piston+V.up*1.82f,.097f,steelEdge);
                for(int j=0;j<5;j++)
                    Rod(piston+V.up*(1.1f+j*.147f),piston+V.up*(1.163f+j*.147f),.152f,ink,1,14);
                Rod(piston+V.up*1.79f,piston+V.up*1.884f,.183f,brass);
                var pulley=q*V.right;
                Rod(post+V.up*29.66f-pulley*.18f,post+V.up*29.66f+pulley*.18f,.543f,brass,1,24);
                for(int j=-1;j<=1;j+=2)
                {
                    var cable=post+outward*(.531f*j);
                    Rod(cable,cable+V.up*29.66f,.024f,ink,1,6);
                }
            }
            views.BindTrim(ModelKey.Tower,towerAnchor,FinishDetail("Tower rails and buffers",towerAnchor,true));
            for(int j=0;j<8;j++)
            {
                var q=Quaternion.Euler(0,j*45,0);
                V at=centre+q*P(0,-2.52f,-.153f);
                PassengerShell(centre+q*P(0,-2.53f),q,1,true);
                Tile(at,new V(1.93f,.241f,1.15f),marine,q);
                for(int k=0;k<2;k++)
                    Tile(at+q*P(0,-.581f,.103f-k*.162f),new V(1.948f,.052f,.06f),k==0?steelEdge:brass,q);
                for(int i=-4;i<=4;i++)
                    Tile(at+q*P(i*.207f,-.597f,.015f),new V(.076f,.111f,.04f),gold,q*Quaternion.Euler(0,0,31));
            }
            views.BindTrim(ModelKey.LiftCar,l.tower,FinishDetail("Lift carriage sill",l.tower,true));
        }
        void PassengerShell(V centre,Quaternion q,float scale,bool lift)
        {
            V At(float x,float z,float y)=>centre+q*P(x,z,y)*scale;
            V face=q*V.back;
            void Box(V at,float w,float h,float d,int color)=>Tile(at,new V(w,h,d)*scale,color,q);
            // Individual recessed headlights, skirt and padded restraint grips.
            Box(At(0,-.674f,.313f),1.617f,.367f,.033f,marine);
            Box(At(0,-.695f,.504f),1.665f,.054f,.043f,brass);
            Box(At(0,-.698f,.144f),1.675f,.048f,.061f,steelBlue);
            for(int s=-1;s<=1;s+=2)
            {
                var lens=At(.52f*s,-.698f,.399f);
                Stamp(lens,.272f*scale,.239f*scale,.054f,brass,0,q);
                Stamp(lens+face*.029f,.217f*scale,.194f*scale,.046f,ink,0,q);
                Stamp(lens+face*.057f,.157f*scale,.146f*scale,.044f,Cold?steelEdge:bulb,0,q);
                Box(At(s*.754f,-.705f,.317f),.067f,.347f,.061f,brass);
                for(int k=0;k<3;k++)
                    Box(At(s*.446f,-.713f,.218f+k*.036f),.417f-k*.057f,.018f,.022f,mint);
                for(int k=0;k<2;k++)Bolt(At(.754f*s,-.741f,.202f+.224f*k),face,.031f);
                Rod(At(s*.156f,-.43f,.88f),At(s*.548f,-.43f,.88f),.068f*scale,ink,1,12);
                for(float x=.169f;x<.54f;x+=.351f)
                    Rod(At(s*x,-.43f,.88f),At(s*(x+.022f),-.43f,.88f),.072f*scale,brass);
                var corner=At(s*.733f,-.422f,.818f);
                Rod(corner-V.up*.13f,corner+V.up*.057f,.072f,steelBlue);
                Bolt(corner+face*.065f,face,.048f);
                if(lift)
                {
                    var a=At(s*.71f,.485f,1.218f);
                    Rod(At(s*.71f,.485f,.459f),a,.062f,marine);
                    Rod(a,At(s*.71f,-.361f,.893f),.042f,brass);
                    Bolt(a+q*V.right*s*.055f,q*V.right*s,.051f);
                }
                else
                {
                    for(int z=-1;z<=1;z+=2)
                    {
                        var post=At(s*.76f,z*.57f,.76f);
                        Rod(post,post+V.up*.29f,.071f,marine);
                        for(int j=0;j<2;j++)
                            Rod(post+V.up*(.261f+j*1.18f),post+V.up*(.312f+j*1.18f),.082f,brass);
                    }
                    Box(At(s*.797f,0,.574f),.093f,.40f,1.255f,marine);
                    Box(At(s*.797f,0,.802f),.148f,.061f,1.297f,brass);
                    Seal(At(s*.865f,0,.552f),.322f,q*Quaternion.Euler(0,-s*90,0));
                    for(int k=0;k<5;k++)
                        Rod(At((k-2)*.33f,s*.53f,.041f),At((k-2)*.33f,s*.53f,-.107f),.056f,steelBlue);
                }
            }
            Seal(At(0,-.731f,.317f),.376f*scale,q);
        }
        void CabinDetails()
        {
            PassengerShell(V.zero,Quaternion.identity,.94f,false);
            Tile(P(0,0,-.061f),new V(1.57f,.113f,1.13f),marine);
            for(int j=0;j<12;j++)
            {
                var q=Quaternion.Euler(0,j*30,0);
                Rod(q*P(0,-1.163f,2.426f),q*P(0,-.186f,2.845f),.022f,brass);
                Stamp(q*P(0,-1.105f,2.38f),.115f,.115f,.072f,Cold?brass:bulb,0,q);
            }
            var first=FinishDetail("Gondola fittings",l.cabins[0],true);
            for(int j=1;j<l.cabins.Length;j++)
                views.BindTrim(ModelKey.Cabin,l.cabins[j],Object.Instantiate(first,l.cabins[j],false));
            views.BindTrim(ModelKey.Cabin,l.cabins[0],first);
        }
        void AxleHardware()
        {
            for(int side=-1;side<=1;side+=2)
            {
                V face=V.forward*side;
                for(int i=0;i<32;i++)
                {
                    var rot=Quaternion.Euler(0,0,i*11.25f);
                    V ray=rot*V.up;
                    V root=ray*1.625f;
                    Tile(root+face*2.56f,new V(.325f,.227f,.313f),i%2==0?steelBlue:oxide,rot);
                    Bolt(root+face*2.72f,face,.094f);
                    var flange=ray*2.029f;
                    Tile(flange+face*1.08f,new V(.416f,.274f,.23f),steelBlue,rot);
                    Tile(flange+face*1.21f,new V(.337f,.133f,.086f),brass,rot);
                    if(i%2==0)
                    {
                        Rod(root+face*2.26f,ray*3.19f+face*.98f,.086f,marine,.65f);
                        Rod(root+face*2.557f,root+face*2.231f,.131f,gold);
                    }
                }
                for(int i=0;i<CabinCount;i++)
                {
                    V pivot=Quaternion.Euler(0,0,360f*i/CabinCount)*V.down*14.6f;
                    Rod(pivot+face*.843f,pivot+face*1.207f,.31f,marine,1,16);
                    Rod(pivot+face*1.207f,pivot+face*1.261f,.233f,brass,1,16);
                    Bolt(pivot+face*1.261f,face,.17f);
                }
            }
            views.BindTrim(ModelKey.WheelRim,l.wheel,FinishDetail("Wheel rotor and pivot bolts",l.wheel,true));
        }
        void ChairFittings()
        {
            // Reuse a single mesh on all twenty swings. The lower forks stay on
            // the seat frame and the upper joints pivot with the suspension.
            for(int s=-1;s<=1;s+=2)
            {
                var side=V.right*s;
                var eye=P(s*.422f,0,.821f);
                Rod(eye-side*.089f,eye+side*.047f,.074f,steelBlue);
                Bolt(eye+side*.048f,side,.052f);
                for(int k=-1;k<=1;k+=2)
                {
                    V end=P(.426f*s,k*.314f,.402f);
                    Rod(eye,end,.024f,steelEdge);
                    Rod(end, V.Lerp(end,eye,.29f),.041f,brass,.85f);
                    Rod(end-side*.037f,end+side*.061f,.057f,steelBlue);
                    Bolt(end+side*.062f,side,.041f);
                }
                for(int k=0;k<2;k++)
                {
                    var tip=P(s*(k==0?.421f:.388f),0,k==0?.896f:SkyChairs.Drop-.386f);
                    Rod(tip,tip+V.up*.314f,.035f,steelEdge);
                    for(int j=0;j<3;j++)
                        Rod(tip+V.up*(.036f+.106f*j),tip+V.up*(.076f+.106f*j),.05f,brass,1,8);
                }
                var joint=P(s*.389f,0,SkyChairs.Drop);
                Rod(joint-side*.079f,joint+side*.079f,.121f,marine);
                Bolt(joint+side*.08f,side,.071f);
            }
            for(int i=-3;i<=3;i++)Tile(P(i*.102f,.472f,-.218f),new V(.013f,.011f,.172f),brass);
            var prototype=FinishDetail("Suspension clevis",l.flying.seats[0],true);
            prototype.transform.localRotation=Quaternion.Euler(0,180,0);
            for(int i=1;i<SkyChairs.Count;i++)
                Object.Instantiate(prototype,l.flying.seats[i],false);
        }
    }
}
