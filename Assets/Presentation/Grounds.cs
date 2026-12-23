using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;

namespace Starfall
{
    public sealed partial class Scenery
    {
        // Flush in local coordinates. The exact same triangles are submitted to PhysX.
        Transform Structure(string name,Transform parent)
        {
            var mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            views.Own(mesh);
            for(int j=0;j<batch.Count;j++)
            {
                var item=batch[j];
                item.transform=parent.worldToLocalMatrix*item.transform;
                batch[j]=item;
            }
            mesh.CombineMeshes(batch.ToArray());
            batch.Clear();
            var colors=mesh.colors32;
            for(int k=0;k<colors.Length;k++)colors[k].a=0;
            mesh.colors32=colors;
            var obj=Obj(name,V.zero,parent);
            obj.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.gameObject.AddComponent<MeshRenderer>().sharedMaterial=views.Structural;
            ParkCollisions.Fit(obj);
            return obj;
        }
        void Rail(V a,V b,float h=1.22f,int paint=teal)
        {
            int count=Max(1,CeilToInt(V.Distance(a,b)/2.35f));
            for(int j=0;j<=count;j++)
            {
                var foot=V.Lerp(a,b,j/(float)count);
                Tile(foot+V.up*h*.5f,new V(.118f,h,.118f),paint);
                Tile(foot+V.up*.106f,new V(.179f,.212f,.179f),marine);
                Tile(foot+V.up*(h-.136f),new V(.137f,.056f,.137f),brass);
                Tile(foot+V.up*h,V.one*.15f,gold);
            }
            foreach(float level in new[]{.21f,.58f,.96f})
                Beam(a+V.up*(level*h),b+V.up*(level*h),.085f,level>.9f?gold:paint);
        }
        void Wall(V a,V b)
        {
            int n=CeilToInt(V.Distance(a,b)/5);
            var q=Quaternion.LookRotation(b-a);
            Tile((a+b)*.5f+V.up*.46f,new V(.39f,.92f,V.Distance(a,b)),slate,q);
            Rail(a+.92f*V.up,b+.92f*V.up,1.45f,ink);
            for(int j=0;j<=n;j++)
            {
                V p=V.Lerp(a,b,j/(float)n);
                Tile(p+V.up*1.22f,new V(.54f,2.44f,.54f),walnut);
                Tile(p+V.up*2.46f,new V(.67f,.15f,.67f),ivory);
            }
        }
        void Enclose(V p,float width,float front,float rear,float opening=0)
        {
            Rail(p+P(-width,rear),p+P(width,rear),1.55f);
            foreach(int s in new[]{-1,1})
            {
                Rail(p+P(s*width,front),p+P(s*width,rear),1.55f);
                Rail(p+P(s*width,front),p+P(s*opening,front),1.55f);
            }
        }
        // The front loading rail separates accessible waiting lanes from the sweep.
        // The short lane on the east returns directly to the perimeter path.
        void Loading(V p,float width,float front,float rear)
        {
            Enclose(p,width,front,rear,1.55f);
            Rail(p+P(-1.55f,front),p+P(1.55f,front),1.09f,red);
            Rail(p+P(-1.55f,front),p+P(-1.55f,front-6));
            Rail(p+P(1.55f,front),p+P(1.55f,front-6));
            Rail(p+P(4.38f,front),p+P(4.38f,front-4.9f));
            Canopy(p+P(0,front-3),1.55f,4.65f,teal);
            Attendant(p+P(-3.55f,front-1.61f));
            DeckArrow(p+P(0,front-4.4f),1);
            DeckArrow(p+P(3,front-3),-1);
        }
        void DeckArrow(V p,int sign)
        {
            p+=V.up*.012f;
            for(int j=-1;j<=1;j+=2)
                Beam(p+P(.49f*j,-.23f*sign),p+P(0,.28f*sign),.038f,sign==1?gold:ivory);
        }
        // The access road stays outside the ticket line. Parking bays face a footpath.
        void Arrival(V o)
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<=14;j++)
                {
                    var p=o+P(s*(32+2.92f*j),-44.94f,.01f);
                    Tile(p,new V(.10f,.02f,5.5f),ivory);
                    if(j==14)break;
                    Tile(p+P(s*1.46f,2.09f,.063f),new V(1.82f,.14f,.19f),gold);
                }
                Rail(o+P(s*31,-41.53f),o+P(s*50,-41.53f),1.04f);
                Rail(o+P(s*54,-41.53f),o+P(s*74,-41.53f),1.04f);
                var shelter=o+P(s*24,-40);
                for(int j=-1;j<=1;j+=2)
                {
                    Tile(shelter+P(j*2.9f,1.38f,1.62f),new V(.19f,3.24f,.19f),teal);
                    Tile(shelter+P(j*1.83f,1,.235f),new V(.23f,.47f,.49f),ink);
                }
                Tile(shelter+P(0,1,.51f),new V(4.75f,.13f,.6f),walnut);
                Tile(shelter+V.up*3.25f,new V(6.6f,.21f,3.93f),cherry);
                Tile(shelter+P(0,1.54f,1.47f),new V(6,.67f,.09f),teal);
                for(int j=0;j<12;j++)
                    Tile(o+P(s*(9+j*6.5f),-50.7f,.01f),new V(2.97f,.02f,.15f),ivory);
                for(int j=0;j<7;j++)
                    Tile(o+P(s*(.42f+j*.97f),-50.5f,.01f),new V(.49f,.02f,5.86f),ivory);
                for(int j=0;j<5;j++)
                {
                    var bollard=o+P(s*(2.7f+j*3.3f),-47.58f);
                    Tile(bollard+V.up*.46f,new V(.19f,.92f,.19f),ink);
                    Tile(bollard+V.up*.85f,new V(.21f,.13f,.21f),gold);
                }
            }
        }

        void Canopy(V p,float halfWidth,float length,int roof)
        {
            roofs.Add((p,halfWidth,length,roof));
            foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
                Tile(p+P(halfWidth*i,length*j*.46f,1.54f),new V(.123f,3.08f,.123f),ink);
            Tile(p+V.up*3.13f,new V(2*halfWidth+.54f,.2f,length+.49f),roof);
            Tile(p+P(0,-length*.5f-.24f,3.01f),new V(2*halfWidth+.54f,.18f,.1f),gold);
        }

        void Attendant(V p)
        {
            Tile(p+V.up*.51f,new V(2.32f,1.02f,1.83f),teal);
            Tile(p+V.up*1.08f,new V(2.47f,.12f,1.96f),ivory);
            Tile(p+P(0,.87f,1.89f),new V(2.32f,1.52f,.11f),teal);
            Tile(p+P(-.46f,-.37f,1.35f),new V(.69f,.42f,.21f),ink);
            Canopy(p,1.13f,1.96f,cherry);
        }

        void Entry(V o,int w)
        {
            Wall(o+P(-WestEast,South),o+P(WestEast,South));
            Wall(o+P(-WestEast,North),o+P(WestEast,North));
            for(int s=-1;s<=1;s+=2)
            {
                float x=WestEast*s;
                Wall(o+P(x,South),o+P(x,North));
                Wall(o+P(x,-36),o+P(s==1?24.55f:-18.6f,-36));
                Rail(o+P(s*6.34f,-36),o+P(s*1.92f,-36),1.68f,ink);
                var kiosk=o+P(1.93f*s,-36);
                Tile(kiosk+V.up*.615f,new V(.53f,1.23f,1.64f),teal);
                Tile(kiosk+V.up*1.28f,new V(.59f,.09f,1.7f),gold);
                Tile(kiosk+P(0,-.56f,1.38f),new V(.34f,.12f,.45f),ink);
                Rail(o+P(s*2.07f,-36.8f),o+P(s*2.07f,-41));
                DeckArrow(o+P(s*.87f,-39.7f),-s);
                foreach(float a in new[]{8f,14f,19f})
                    Rail(o+P(s*a,-38.3f),o+P(s*a,-42.5f));
            }
            Wall(o+P(18.6f,-36),o+P(21.46f,-36));
            Tile(o+P(0,-36,.61f),new V(.48f,1.22f,1.82f),teal);
            Tile(o+P(0,-36,1.26f),new V(.56f,.09f,1.9f),gold);
            for(int j=-1;j<=1;j+=2)
            {
                V p=o+P(j*1.93f,-36);
                Tile(p+V.up*2,new V(.17f,4,.17f),gold);
            }
            Tile(o+P(0,-36,3.87f),new V(4.54f,.32f,2.84f),cherry);
            Arrival(o);
            if(w==1)foreach(var point in Machines)Dispenser(o+point);
            Structure("Entry court and site boundary",l.origin);
            if(w==1)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    var p=o+P(.96f*s,-36);
                    Tile(p+V.up*.71f,new V(1.49f,1.28f,.14f),red);
                    Tile(p+V.up*.93f,new V(1.22f,.12f,.18f),ivory);
                }
                l.entryBarrier=Structure("Ticket gates",l.origin);
            }
        }
        void Grounds(V o,int w)
        {
            Entry(o,w);
            var c=o+sites[0];
            for(int j=0;j<48;j++)
            {
                if(j==35 || j==36 || j==47 || j==0)continue;
                float a=j*PI/24,b=(j+1)*PI/24;
                Rail(c+P(Cos(a),Sin(a))*PonyFence,c+P(Cos(b),Sin(b))*PonyFence,1.18f,ink);
            }
            // A fixed low rail keeps pedestrians clear of the turning timber deck.
            for(int j=0;j<48;j++)
            {
                float a=j*PI/24,b=(j+1)*PI/24;
                var u=c+P(Cos(a),Sin(a))*6.39f;
                var v=c+P(Cos(b),Sin(b))*6.39f;
                if(j%2==0)Tile(u+V.up*.43f,new V(.09f,.86f,.09f),ink);
                Beam(u+V.up*.82f,v+V.up*.82f,.075f,j%6<2?red:gold);
                Beam(u+V.up*.38f,v+V.up*.38f,.068f,ink);
            }
            // South entrance and east egress leave an accessible ring inside.
            for(int s=-1;s<=1;s+=2)
                Rail(c+P(1.17f*s,-8.05f),c+P(1.65f*s,-12.1f),1.04f);
            DeckArrow(c+P(0,-10.4f),1);
            Structure("Carousel concourse",l.origin);
            var track=o+sites[2];
            Station(track,w);
            Enclose(track,14.2f,-51.4f,5,1.73f);
            DeckArrow(track+P(-.69f,13.82f),-1);
            DeckArrow(track+P(.69f,13.82f),1);
            Structure("Rail enclosure and station",l.origin);
            Loading(o+sites[3],5.62f,-3.89f,4.94f);
            Loading(o+P(sites[4].x,sites[4].z),10.59f,-8.66f,9.07f);
            var floor=o+sites[4];
            for(int s=-1;s<=1;s+=2)
            {
                Tile(floor+P(s*(DriveX+1.16f),0,.24f),new V(.24f,.48f,2*(DriveZ+1.28f)),ink);
                Tile(floor+P(0,s*(DriveZ+1.16f),.24f),new V(2*(DriveX+1.04f),.48f,.24f),ink);
            }
            Loading(o+sites[6],16.5f,-6.87f,6.07f);
            Loading(o+Swings,10.75f,-10.75f,10.75f);
            Enclose(o+Ship,19.59f,-10.12f,10.12f);
            Attendant(o+Ship+P(-7,-11.85f));
            Attendant(track+P(3.7f,11.89f));
            var manor=o+sites[5];
            Rail(manor+P(-4,-8.18f),manor+P(4,-8.18f),1.07f,red);
            Rail(manor+P(1.15f,-8.18f),manor+P(1.15f,-18.5f));
            DeckArrow(manor+P(-1.16f,-17),1);
            DeckArrow(manor+P(2.25f,-17),-1);
            Structure("Attraction fences and public queue lanes",l.origin);
            foreach(var p in Service)Pavilion(o+p);
            // Shade the larger seating courts without closing off the walkways.
            foreach(var p in new[]{P(-76,40),P(78,71),P(20,23),P(-20,43),P(15,64)})
                Canopy(o+p,3.48f,6.52f,teal);
            foreach(var p in GardenPlan.Seats)
                Court(o+p);
            Structure("Public services and rest areas",l.origin);
        }

        void Court(V p)
        {
            Tile(p+V.up*.27f,new V(6.5f,.54f,3.58f),walnut);
            Tile(p+V.up*.565f,new V(6.14f,.11f,3.21f),0x437458);
            for(int s=-1;s<=1;s+=2)
            {
                var q=p+P(s*1.51f,0);
                Tile(q+V.up*.98f,new V(2.74f,.73f,2.71f),0x274a47);
                Tile(q+V.up*1.4f,new V(2.23f,.23f,2.19f),0x427554);
                V seat=p+P(0,s*2.59f);
                Tile(seat+V.up*.46f,new V(4.1f,.12f,.6f),brass);
                Tile(seat+P(0,-s*.33f,.76f),new V(4.1f,.55f,.1f),walnut);
                foreach(int k in new[]{-1,1})Tile(seat+P(k*1.67f,0,.2f),new V(.17f,.4f,.5f),ink);
            }
        }

        void Pavilion(V p)
        {
            // Open counter and accessible passage to two separate washrooms.
            Tile(p+P(0,2.9f,1.65f),new V(12,.24f+3.06f,.25f),ivory);
            Tile(p+V.up*3.41f,new V(13.41f,.29f,7.76f),teal);
            Tile(p+P(0,-3.82f,3.29f),new V(13.49f,.31f,.23f),red);
            foreach(float x in new[]{-5.89f,-.06f,2.91f,5.89f})
                Tile(p+P(x,0,1.65f),new V(.22f,3.3f,6),ivory);
            Tile(p+P(-3,-2.91f,.56f),new V(6,1.12f,.24f),teal);
            Tile(p+P(-3,-3,1.15f),new V(6.2f,.137f,.74f),gold);
            Tile(p+P(-3,-2.91f,2.93f),new V(6,.74f,.24f),teal);
            for(int j=0;j<2;j++)
            {
                var q=p+P(j*3,0);
                Tile(q+P(.75f,-2.91f,1.65f),new V(1.6f,3.3f,.22f),ivory);
                Tile(q+P(1.5f,-2.92f,2.99f),new V(2.9f,.63f,.24f),teal);
                Tile(q+P(2.24f,-3.06f,2.96f),new V(.32f,.32f,.04f),bulb,Quaternion.Euler(0,0,45));
                Tile(q+P(2.02f,.74f,1.14f),new V(1.67f,2.28f,.13f),cherry);
                Tile(q+P(.46f,-.74f,.81f),new V(.78f,.2f,1.05f),ivory);
                Tile(q+P(.24f,-.74f,1.53f),new V(.07f,.78f,1.02f),0x89b5bc);
                Tile(q+P(1.83f,2.42f,.32f),new V(.61f,.64f,.86f),ivory);
            }
        }
    }
}
