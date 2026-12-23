using System.Collections;
using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Park
{
    IEnumerator ReviewThrillRides()
    {
        var a=team[0];var b=team[1];
        var l=land[1];var o=l.center;var p=o+sites[2];
        int before=failures;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-rideReview")>=0)yield return FilmRides();
        foreach(var g in team)
        {
            g.w=1;g.pass=true;
            g.Warp(Door(SwingId)+V.right*(g.i==0?-.5f:.5f));
            Board(g);View(g);
        }
        Expect(a.ride==SwingId && b.ride==SwingId && a.pick!=b.pick,"flight pair");
        void PoseRiders()
        {
            foreach(var g in team)
            {
                View(g);
                g.body.GetComponentInChildren<StudentRig>(true).Pose(.13f,true,false,g.ride==SwingId);
            }
        }
        void InspectSling(string phase)
        {
            PoseRiders();
            foreach(var g in team)
            {
                var skin=g.body.GetComponentInChildren<SkinnedMeshRenderer>();
                var frame=l.flying.seats[g.pick];
                var local=frame.worldToLocalMatrix*skin.localToWorldMatrix;
                var mesh=new Mesh();
                skin.BakeMesh(mesh);
                float sole=10,low=10,front=10;
                foreach(var vtx in mesh.vertices)
                {
                    V point=local.MultiplyPoint3x4(vtx);
                    sole=Min(sole,point.y);
                    if(Abs(point.x)<.18f && Abs(point.z)<.11f)low=Min(low,point.y);
                    if(Abs(point.x)<.18f && point.z<-.12f && point.z>-.28f)front=Min(front,point.y);
                }
                Destroy(mesh);
                V hip=frame.InverseTransformPoint(skin.bones[0].position);
                Expect(Abs(hip.y-.28f)<.02f && low<=SkyChairs.Cushion+.012f && low>SkyChairs.Cushion-.085f && sole>-.258f,"sling "+phase+" "+g.i);
                Debug.Log($"SEATING {phase} player={g.i} hip={hip:F3} gap={low-SkyChairs.Cushion:F4} thigh={front:F4} sole={sole:F3}");
                var eye=frame.TransformPoint(P(g.i==0?-2.12f:2.12f,-.69f,.61f));
                RenderReview("sling"+g.i+phase,eye,frame.position+frame.up*.36f,44);
            }
        }
        PoseRiders();yield return null;
        InspectSling("idle");
        RenderReview("flygate",o+Swings+P(7,-22,4),o+Swings+P(0,-5,2.5f),48);
        for(int j=0;j<120;j++)TickRides(.05f);
        PoseRiders();yield return null;
        InspectSling("air");
        Expect(!l.flying.Open && a.At.y>3 && Flat(a.At-Swings)>8.7f,"chair lift "+a.At);
        var anchor=l.flying.seats[a.pick];
        var radial=V.ProjectOnPlane(anchor.position-o-Swings,V.up).normalized;
        RenderReview("flying",anchor.position+radial*4.2f-anchor.forward*3.2f+V.up*1.51f,anchor.position+V.up*.77f,36);
        RenderReview("flywide",o+Swings+P(14,-19,8.4f),o+Swings+V.up*7f,51);
        UpdateChoice(a,true,false);View(a);
        Expect(a.first && !a.cc.enabled,"chair view");
        Leave(a);a.Warp(Door(SwingId));Board(a);Expect(a.ride<0,"reboard in motion");
        Leave(b);
        for(int j=0;j<90;j++)TickRides(.05f);
        Expect(l.flying.Open,"chair return");
        foreach(var g in team)g.Warp(Spawn(g.i));
        for(int j=0;j<CoasterCourse.Count;j++)
        {
            a.Warp(Berth+V.right*CoasterCourse.Stop(j));
            Scan(a);Expect(a.near==2 && a.car==j,"train platform "+j);
        }
        foreach(var g in team)
        {
            g.Warp(Berth+V.right*CoasterCourse.Stop(g.i));
            Board(g);ConfirmRide(g);
        }
        PoseRiders();
        RenderReview("cars",p+P(-6.35f,-7.5f,5.54f),p+P(0,.4f,3.18f),39);
        RenderReview("inversions",p+P(-22,-24,7.6f),p+P(-9,-24,7.45f),63);
        RenderReview("track",p+P(-39,-50,25),p+P(1,-25,6.5f),50);
        yield return null;
        int inverted=0;
        float high=0,peak=0,gap=10;
        var last=l.cars[0].rotation;float twist=0;
        bool down=false;
        var shots=new bool[9];
        int obstruction=0;
        float maxPitch=-1,roll=1,jerk=0;
        int blocked=0,stage=-1,clips=0;
        var carBuffers=new Bounds(new V(0,.52f,0),new V(1.90f,1.1f,1.57f));
        var previous=new Quaternion[2*l.cars.Length];
        var probe=new GameObject("Chase test").transform;
        for(int j=0;j<3200 && !l.Complete;j++)
        {
            TickRides(1f/60);
            View(a);
            var eye=a.cam.transform;
            var t=l.cars[0];
            for(int i=0;i<l.cars.Length;i++)
            for(int side=0;side<2;side++)
            {
                int id=i*2+side;
                var car=l.cars[i];
                var seat=car.TransformPoint(SeatOffset(2,side));
                CoasterView.Follow(probe,l,i,seat);
                maxPitch=Max(maxPitch,probe.forward.y);
                roll=Min(roll,1-Abs(probe.right.y));
                if(j>0)jerk=Max(jerk,Quaternion.Angle(probe.rotation,previous[id]));
                previous[id]=probe.rotation;
                V chest=seat+car.up*1.05f;
                if(Physics.Linecast(probe.position,chest,out var hit) && !(hit.collider is CharacterController))
                {
                    int seg=CoasterCourse.Sample(l.metres+CoasterCourse.Stop(i)).section;
                    if(stage!=seg)Debug.Log($"CHASE_BLOCK seg={seg} car={i} side={side} object={hit.collider.name} frame={j}");
                    stage=seg;
                    blocked++;
                }
                for(int k=0;k<l.cars.Length;k++)
                {
                    if(k==i)continue;
                    var back=l.cars[k];
                    var ray=new Ray(back.InverseTransformPoint(probe.position),back.InverseTransformDirection(chest-probe.position).normalized);
                    if(carBuffers.IntersectRay(ray,out float depth) && depth<(chest-probe.position).magnitude)
                    {
                        if(clips++%5==0)Debug.Log($"CHASE_CAR car={i} side={side} j={j} hit={k}");
                        break;
                    }
                }
            }
            if(j%96==0 || j==888 || j==900 || j==1104 || j==1200)
            {
                PoseRiders();
                RenderReview("driver"+j,eye.position,eye.position+eye.forward,a.cam.fieldOfView);
            }
            var sample=CoasterCourse.Sample(l.metres);
            bool flipped=t.up.y<-.4f;
            if(flipped && !down)inverted++;
            down=flipped;high=Max(high,t.position.y);peak=Max(peak,sample.speed);
            twist=Max(twist,Quaternion.Angle(t.rotation,last));last=t.rotation;
            for(int k=1;k<l.cars.Length;k++)gap=Min(gap,V.Distance(l.cars[k-1].position,l.cars[k].position));
            for(int side=-1;side<=1;side+=2)
            if(Physics.CheckCapsule(t.position+t.right*(side*.365f)+t.up*.50f,t.position+t.right*(side*.365f)+t.up*1.76f,.345f,~0,QueryTriggerInteraction.Ignore))
            {
                if(obstruction++==0)Debug.Log("COASTER_CLEARANCE "+t.localPosition+" stage="+sample.section);
            }
            int s=sample.section;
            if(shots[s])continue;
            if(s==1 && t.position.y>14)
            {
                PoseRiders();RenderReview("climb",p+P(24,-7,16),p+P(11,-18,12),45);
            }
            else if(s==2 && t.position.y<11)
            {
                PoseRiders();RenderReview("drop",p+P(25,-40,11),p+P(11,-30,10),56);
            }
            else if((s==4 || s==6) && t.up.y<-.92f)
            {
                PoseRiders();
                RenderReview("loop"+s,p+P(-26,t.localPosition.z-sites[2].z-3,8),t.position+V.down*4,48);
                View(a);
                var cam=a.cam.transform;
                RenderReview("chase"+s,cam.position,cam.position+cam.forward,a.cam.fieldOfView);
            }
            else continue;
            shots[s]=true;
        }
        Destroy(probe.gameObject);
        Expect(blocked==0 && clips==0,"chase view obstruction");
        Debug.Log($"CHASE_TEST maxUp={maxPitch:F3} rollCheck={roll:F3} delta={jerk:F2} blocked={blocked} clips={clips}");
        Expect(maxPitch<0 && roll>.999f,"level third-person view");
        Debug.Log($"COASTER_TEST length={CoasterCourse.Length:F1} duration={CoasterCourse.Duration:F2} peak={peak:F1} rise={high:F1} loops={inverted} minPitch={gap:F2} angleStep={twist:F2} contact={obstruction}");
        Expect(obstruction==0,"passenger contact");
        Expect(inverted==2 && gap>2 && high>19 && twist<12 && peak>15 && l.Complete && l.Docked,"coaster dynamics");
        foreach(var g in team)
        {
            Leave(g);g.w=0;g.pass=false;g.Warp(Spawn(g.i));g.car=1;View(g);
        }
        TickRides(0);
        Debug.Log("SWING_TEST paired=2 failures="+(failures-before));
    }
}
