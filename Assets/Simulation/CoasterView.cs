using UnityEngine;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;
using V=UnityEngine.Vector3;

namespace Starfall
{
    public static class CoasterView
    {
        // Follow distance along the selected car's track, independent of frame rate.
        static readonly float first=CoasterCourse.AtSection(4,0);
        static readonly float last=CoasterCourse.AtSection(6,1);
        static V Direction(float d)
        {
            var sample=CoasterCourse.Sample(d);
            // A vertical loop has no unique horizontal tangent. Keep the approach
            // heading through both inversions, including the connecting hill.
            if(sample.section==4 || sample.section==6)return V.forward;
            return V.ProjectOnPlane(sample.travel,V.up).normalized;
        }
        public static void Follow(Transform cam,RideRig l,int car,V seat)
        {
            float d=Repeat(l.metres+CoasterCourse.Stop(car),CoasterCourse.Length);
            var frame=CoasterCourse.Sample(d);
            V heading=(Direction(d-2)+Direction(d)*2+Direction(d+2)).normalized;
            float loops=SmoothStep(0,1,InverseLerp(first-11,first-.75f,d))*
                        SmoothStep(0,1,InverseLerp(last+10,last+1,d));
            float grade=(CoasterCourse.Sample(d-3).pos.y-CoasterCourse.Sample(d+1.2f).pos.y)/3.45f;
            float drop=SmoothStep(0,1,InverseLerp(.04f,.96f,grade))*(1-loops);
            float lift=SmoothStep(0,1,InverseLerp(.07f,.86f,-grade))*(1-loops);
            float bank=1-Clamp01(frame.up.y);
            float tilt=bank*(1-loops)*(1-lift);
            float side=SmoothStep(0,1,InverseLerp(first,first+7,d))*
                       SmoothStep(0,1,InverseLerp(last,last-7,d));
            V forward=Quaternion.AngleAxis(loops*75+side*14+drop*16-lift*20,V.up)*heading;
            var origin=l.center+sites[2]+frame.pos;
            // The lens stays clear of the next car on the drop. Only the car
            // inverts. The horizon stays level with a slight downward pitch.
            var passenger=V.Lerp(seat,origin,.75f)+frame.up*1.02f;
            var target=passenger+heading*(.48f-.40f*loops)+V.up*.15f;
            float distance=Lerp(2.78f,2.96f,loops)+lift*.48f-drop*1.32f;
            var pos=passenger-forward*distance+V.up*(1.52f+drop*1.92f+tilt*.85f-.29f*loops-.68f*side-lift*.91f);
            cam.SetPositionAndRotation(pos,Quaternion.LookRotation(target-pos,V.up));
        }
    }
}
