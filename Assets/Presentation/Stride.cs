using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

namespace Starfall
{
    // Local space is in metres. The character travels along negative Z.
    // Phase zero is left heel strike. The other heel arrives half a cycle later.
    internal static class Stride
    {
        internal struct Contact
        {
            public V ankle;
            public float roll;
            public bool grounded;
        }

        static float Hermite(float a,float b,float va,float vb,float t)
        {
            return a+(b-a)*t*t*(3-2*t)+t*(1-t)*((1-t)*va-t*vb);
        }

        // Roll around the heel or toe while the contact patch travels at road speed.
        static V Pivot(float pitch)
        {
            V sole=new V(0,-.091f,pitch<0?-.165f:.037f);
            return sole-Q.Euler(pitch,0,0)*sole;
        }

        internal static float Distance(float speed)
        {
            return Lerp(.86f,1.325f,Clamp01(speed/1.40f));
        }

        internal static Contact Sample(float cycle,float stride,float sign)
        {
            float t=Repeat(cycle,1);
            float stance=.582f;
            float land=.225f*stride;
            float heel=12;
            float toe=-35;
            float forward=land-stride*t;
            float clearance=0;
            float pitch;
            if(t<stance)
            {
                float k=t/stance;
                pitch=SmoothStep(heel,0,Clamp01(k/.191f))+SmoothStep(0,toe,Clamp01((k-.634f)/.366f));
                forward-=Pivot(pitch).z;
            }
            else
            {
                float u=(t-stance)/(1-stance);
                float start=land-stride*stance-Pivot(toe).z;
                float end=land-Pivot(heel).z;
                float arc=Sin(PI*u);
                forward=Hermite(start,end,-.24f*stride*(1-stance),-stride*(1-stance),u);
                pitch=u<.26f?SmoothStep(toe,toe-8,u/.26f):SmoothStep(toe-8,heel,(u-.26f)/.65f);
                clearance=arc*arc*.027f;
            }
            var offset=Pivot(pitch);
            return new Contact{
                ankle=new V(-.009f+sign*.064f,.091f+offset.y+clearance,.046f-forward),
                roll=pitch,grounded=t<stance
            };
        }

        internal static float MaxHeight(V relativeHip,Contact foot)
        {
            V d=foot.ankle-relativeHip;
            return d.y+Sqrt(Max(0,.752f*.752f-d.x*d.x-d.z*d.z));
        }

        // Solve in pelvis space, then rotate the shoe back into character space.
        // This also compensates for the nonvertical rest axes of the shin and foot.
        internal static void Solve(Transform[] joints,V[] rest,int leg,Contact foot,float blend)
        {
            V vector=Q.Inverse(joints[0].localRotation)*(foot.ankle-joints[0].localPosition)-(rest[leg]-rest[0]);
            V a=rest[leg+1]-rest[leg],b=rest[leg+2]-rest[leg+1];
            float distance=Clamp(vector.magnitude,.22f,a.magnitude+b.magnitude-.0001f);
            V down=vector.normalized;
            V pole=V.ProjectOnPlane(V.back,down).normalized;
            float projection=(a.sqrMagnitude+distance*distance-b.sqrMagnitude)/(2*distance);
            V knee=down*projection+pole*Sqrt(Max(0,a.sqrMagnitude-projection*projection));
            Q thigh=Q.FromToRotation(a,knee);
            Q calf=Q.FromToRotation(b,down*distance-knee);
            Q ankle=Q.Inverse(joints[0].localRotation)*Q.Euler(foot.roll,0,0);
            joints[leg].localRotation=Q.Slerp(Q.identity,thigh,blend);
            joints[leg+1].localRotation=Q.Slerp(Q.identity,Q.Inverse(thigh)*calf,blend);
            joints[leg+2].localRotation=Q.Slerp(Q.identity,Q.Inverse(calf)*ankle,blend);
        }
    }
}
