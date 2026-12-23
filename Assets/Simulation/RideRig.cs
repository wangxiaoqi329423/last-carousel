using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    // Motion and seat reference frames exist even in a scene without any graphics.
    public sealed class RideRig
    {
        public Transform entryBarrier;
        public readonly Transform origin, carousel, wheel, tower, ghost, buggy, buggy2;
        public readonly Transform[] ponies = new Transform[PonyCount], cabins = new Transform[CabinCount];
        public readonly Transform[] visitors;
        public readonly V center;
        public readonly Transform[] cars=new Transform[CoasterCourse.Count],drawbars=new Transform[CoasterCourse.Count-1];
        public readonly SkyChairs flying;
        public float spin, angle, lift, lit;
        public float trip,metres;
        public float dwell;
        public bool Complete=>trip>=CoasterCourse.Duration;
        public bool Docked=>trip==0 || Complete;
        public void PositionTrain(float distance)
        {
            metres=distance;
            for(int i=0;i<cars.Length;i++)
            {
                var p=CoasterCourse.Sample(distance+CoasterCourse.Stop(i));
                cars[i].localPosition=sites[2]+p.pos;
                cars[i].localRotation=p.facing;
                if(i==0)continue;
                var a=cars[i-1].TransformPoint(P(0,.57f,.192f));
                var b=cars[i].TransformPoint(P(0,-.57f,.192f));
                var bar=drawbars[i-1];
                bar.position=(a+b)*.5f;
                bar.rotation=Quaternion.LookRotation(b-a);
                bar.localScale=new V(.16f,.14f,(b-a).magnitude+.075f);
            }
        }
        public RideRig(int world)
        {
            center = Offset(world);
            origin = Obj(world == 0 ? "01 余烬" : "02 庆典", center);
            carousel = Obj("Carousel pivot", sites[0], origin);
            for (int j = 0; j < PonyCount; j++)
            {
                float a = (new[]
                {
                    8,
                    9,
                    10,
                    0,
                    1,
                    2,
                    4,
                    5
                }

                )[j] * PI / 6 + .12f;
                ponies[j] = Obj("Pony " + j, P(4.77f * Cos(a), 4.77f * Sin(a), 1.03f), carousel);
                ponies[j].localEulerAngles = V.up * (a * -Rad2Deg);
            }

            wheel = Obj("Wheel axle", sites[6] + V.up * AxleHeight, origin);
            for (int j = 0; j < CabinCount; j++)
                cabins[j] = Obj("Cabin " + j, Quaternion.Euler(0, 0, 360f * j / CabinCount) * V.down * 14.6f, wheel);
            flying=new SkyChairs(origin);
            for(int j=0;j<cars.Length;j++)cars[j]=Obj("Train "+(j+1),V.zero,origin);
            for(int j=0;j<drawbars.Length;j++)drawbars[j]=Obj("Coupling",V.zero,origin);
            PositionTrain(0);
            tower = Obj("Lift", sites[3], origin);
            buggy = Obj("Buggy 1", sites[4] + V.left*1.2f, origin);
            buggy2 = Obj("Buggy 2", sites[4] + V.right*1.2f, origin);
            ghost = Obj("Chase", Corridor + P(0, 53), origin);
            visitors = new Transform[0];
            for (int j = 0; j < visitors.Length; j++)
                visitors[j] = Obj("Visitor " + j, P(-12 + j * 5, 11), origin);
        }

        public void Tick(float dt, bool turn, bool roll, bool rise, bool circle, bool locked, int stopHeight, bool linked)
        {
            if (turn)
                spin += dt * 45;
            if(!roll && Complete)trip=0;
            dwell=Max(0,dwell-dt);
            if(dwell<=0 && (!Docked || roll && !Complete))
            {
                trip=Min(trip+dt,CoasterCourse.Duration);
                PositionTrain(CoasterCourse.DistanceAt(trip));
                if(Complete)dwell=3;
            }
            if (rise)
                angle += dt * (linked ? .74f : 1.04f);
            if (circle)
                lit += dt * 26;
            carousel.localEulerAngles = V.up * spin;
            for (int j = 0; j < ponies.Length; j++)
            {
                var h = ponies[j];
                var p = h.localPosition;
                p.y = 1.035f + .18f * Sin(spin * .054f + j);
                h.localPosition = p;
            }

            lift = locked ? (linked ? stopHeight : 8) : (1 - Cos(angle)) * 6.52f;
            tower.localPosition = sites[3] + P(0, -2.53f, lift + 1.3f);
            wheel.localRotation = Quaternion.Euler(0, 0, lit);
            for (int i = 0; i < cabins.Length; i++)
            {
                var h = cabins[i];
                h.rotation = Quaternion.identity;
                h.position = wheel.position + Quaternion.Euler(0, 0, lit + 360f * i / CabinCount) * V.down * 14.6f - V.up * 2.49f;
            }
        }
    }
}
