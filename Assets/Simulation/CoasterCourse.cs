using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;
using V=UnityEngine.Vector3;

namespace Starfall
{
    // One centreline for the physical rails, the carriages and the cameras.
    // Distances are in metres. Pitch is never recovered from an Euler angle.
    public static class CoasterCourse
    {
        public const int Count=4;
        public const float Pitch=2.24f, Height=2.48f, Summit=19.4f;
        public static float Stop(int car)=>(1.5f-car)*Pitch;
        public struct Point
        {
            public V pos,up,side,travel;
            public Quaternion facing;
            public float distance,seconds,speed;
            public int section;
        }
        public static readonly string[] Names={"出站","链条提升","首降","倾斜弯道","第一翻转","起伏坡","第二翻转","回程小坡","进站制动"};
        static readonly List<Point> path=new List<Point>();
        static Point End=>path[path.Count-1];
        public static float Length=>End.distance;
        public static float Duration=>End.seconds;
        public static float AtSection(int section,float u)
        {
            int first=path.FindIndex(p=>p.section==section),last=path.FindLastIndex(p=>p.section==section);
            return path[RoundToInt(Lerp(first,last,u))].distance;
        }
        static float Ease(float t)=>t*t*(3-2*t);
        static float Hill(float t)=>Sin(PI*t)*Sin(PI*t);
        static CoasterCourse()
        {
            // A flat transfer road, chain lift and short rounded crest.
            void Section(int id,int samples,System.Func<float,V> position,System.Func<float,float> bank=null)
            {
                for(int j=path.Count==0?0:1;j<=samples;j++)
                {
                    float t=j/(float)samples;
                    V p=position(t);
                    float d=path.Count>0?End.distance+V.Distance(p,End.pos):0;
                    path.Add(new Point{pos=p,section=id,distance=d,speed=bank==null?0:bank(t)});
                }
            }
            const float turn=6.35f,span=11.35f;
            Section(0,70,t=>P(5*t,0,Height));
            Section(0,135,t=>P(5+turn*Sin(t*PI*.5f),turn*(Cos(t*PI*.5f)-1),Height));
            Section(1,360,t=>P(span,-turn-17.65f*t,Lerp(Height,Summit,Ease(t))));
            Section(2,330,t=>P(span,-24-14*t,Lerp(Summit,3.2f,Ease(t))),t=>48*Ease(InverseLerp(.65f,1,t)));
            Section(3,460,t=>P(span*Cos(PI*t),-38-span*Sin(PI*t),3.2f+3.2f*Hill(t)-.72f*Ease(t)),
                t=>48+7*Hill(t)-48*Ease(InverseLerp(.76f,1,t)));
            Section(3,56,t=>P(-span,-38+4*t,Height));
            // Separate entry and exit laterally. Wider radii at the foot reduce the
            // curvature at high speed and leave clearance between the two returns.
            void Loop(int id,float start,float x,float shift,float radius)
            {
                Section(id,520,t=>{
                    float a=2*PI*t,c=Cos(a),rise=1-c;
                    float offset=Ease(t);
                    return P(x+shift*offset,start+3*offset+radius*Sin(a)*(1+.15f*c),
                        Height+radius*rise*(.95f-.1f*c));
                });
            }
            Loop(4,-34,-span,4.5f,5.35f);
            Section(5,190,t=>P(-span+4.5f,-31+12.6f*t,Height+2.26f*Hill(t)));
            Loop(6,-18.4f,-span+4.5f,-4.5f,4.68f);
            Section(7,135,t=>P(-span,-15.4f+9.05f*t,Height+1.13f*Hill(t)));
            Section(8,135,t=>P(-5-turn*Cos(t*PI*.5f),turn*(Sin(t*PI*.5f)-1),Height),t=>17*Hill(t));
            Section(8,70,t=>P(-5+5*t,0,Height));
            float brake=AtSection(7,0);
            for(int i=0;i<path.Count;i++)
            {
                var p=path[i];
                V before=path[i==0?path.Count-2:i-1].pos, after=path[i==path.Count-1?1:i+1].pos;
                V f=(after-before).normalized;
                V up=p.section==4 || p.section==6 ? V.Cross(f,V.right).normalized : V.ProjectOnPlane(V.up,f).normalized;
                up=Quaternion.AngleAxis(-p.speed,f)*up;
                p.facing=Quaternion.LookRotation(-f,up);
                p.travel=f;p.up=up;p.side=V.Cross(up,f).normalized;
                // The timing table integrates ds/v. Gravity supplies speed after the
                // chain releases. A trim brake limits the speed into the return bend.
                float loss=InverseLerp(58,Length,p.distance)*5.2f;
                float energy=Sqrt(Max(22,3.25f*3.25f+2*9.81f*(Summit-p.pos.y-loss)));
                p.speed=p.section<2 ? Min(3.25f,Sqrt(3.6f*p.distance)) : energy;
                if(p.distance>brake-9)
                    p.speed=Min(p.speed,Sqrt(Max(0,2*5.2f*(brake+7-p.distance))+29));
                if(p.distance>=brake)
                    p.speed=Min(p.speed,Sqrt(Max(0,3.1f*(Length-p.distance))));
                if(i>0)p.seconds=path[i-1].seconds+2*(p.distance-path[i-1].distance)/Max(.001f,p.speed+path[i-1].speed);
                path[i]=p;
            }
        }
        static int Lower(float value,bool byTime)
        {
            int low=0,high=path.Count-1;
            while(high-low>1)
            {
                int mid=(low+high)/2;
                if((byTime?path[mid].seconds:path[mid].distance)<=value)low=mid;
                else high=mid;
            }
            return low;
        }
        public static float DistanceAt(float seconds)
        {
            int i=Lower(seconds,true);
            var a=path[i];var b=path[i+1];
            return Lerp(a.distance,b.distance,InverseLerp(a.seconds,b.seconds,seconds));
        }
        public static Point Sample(float distance)
        {
            float d=Repeat(distance,Length);
            int i=Lower(d,false);
            var a=path[i];var b=path[i+1];
            float t=InverseLerp(a.distance,b.distance,d);
            a.pos=V.Lerp(a.pos,b.pos,t);
            a.facing=Quaternion.Slerp(a.facing,b.facing,t);
            a.up=a.facing*V.up;a.side=a.facing*V.left;a.travel=a.facing*V.back;
            a.speed=Lerp(a.speed,b.speed,t);
            return a;
        }
    }
}
