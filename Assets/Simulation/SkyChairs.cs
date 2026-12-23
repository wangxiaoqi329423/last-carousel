using UnityEngine;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
namespace Starfall
{
    public sealed class SkyChairs
    {
        public const int Count=20;
        public const float Drop=9.34f, Cushion=.18f;
        // Seated hip, not shoe height, determines the passenger root in this frame.
        public static V RiderOrigin(int player)=>new V(0,Cushion-(player==0?.747f:.732f),-.035f);
        public readonly Transform hub;
        public readonly Transform[] seats=new Transform[Count],hang=new Transform[Count];
        public float speed,angle;
        public bool Open=>speed<.01f;
        public SkyChairs(Transform world)
        {
            hub=Obj("Canopy spindle",Swings,world);
            for(int i=0;i<Count;i++)
            {
                var frame=Obj("Suspension "+i,V.zero,hub);
                frame.localRotation=Quaternion.Euler(0,-18*i,0);
                hang[i]=Obj("Hinge",P(6.09f,0,10.64f),frame);
                var seat=seats[i]=Obj("Swing "+i,V.down*Drop,hang[i]);
                seat.localRotation=Quaternion.Euler(0,180,0);
            }
        }
        public void Step(float dt,bool active)
        {
            speed=MoveTowards(speed,active?39:0,dt*(active?8:12));
            angle=Repeat(angle+speed*dt,360);
            hub.localRotation=Quaternion.Euler(0,-angle,0);
            hub.localPosition=Swings+V.up*(1.67f*SmoothStep(0,1,speed/39));
            // Equilibrium between gravity and the outward component at the sling.
            float omega=speed*Deg2Rad;
            float tilt=Atan2(omega*omega*8.33f,9.81f)*Rad2Deg;
            for(int j=0;j<Count;j++)
                hang[j].localRotation=Quaternion.Euler(0,0,tilt);
        }
        public int Nearest(int except)
        {
            int winner=-1;
            float best=100;
            for(int j=0;j<Count;j++)
            {
                if(j==except)continue;
                float d=Abs(DeltaAngle(angle+18*j,270));
                if(d<best){winner=j;best=d;}
            }
            return winner;
        }
    }
}
