using Starfall;
using UnityEngine;
using System.Collections;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

public partial class Park
{
    IEnumerator ReviewRides()
    {
        var a = team[0];
        var b = team[1];
        foreach (int id in new[]
        {
            0,
            2,
            3,
            4,
            6,
            5
        }

        )
        {
            foreach (var g in team)
            {
                g.w = g.i;
                Enter(g, id);
                g.ready = id != 5;
                if (id == 5)
                    g.body.rotation = Quaternion.Euler(0, 180, 0);
            }

            for (int i = 0; i < 38; i++)
                TickRides(1f / 60);
            foreach (var g in team)
            {
                View(g);
                g.body.GetComponentInChildren<StudentRig>(true).Pose(.03f, !g.cc.enabled, id == 0);
            }

            yield return null;
            foreach (var g in team)
            {
                Transform t = g.cam.transform;
                RenderReview("ride" + id + "-" + g.i, t.position, t.position + t.forward, g.cam.fieldOfView);
            }

            if (id == 0 || id == 6)
            {
                a.first = true;
                View(a);
                Transform t = a.cam.transform;
                RenderReview("eyes" + id, t.position, t.position + t.forward, 52);
            }

            foreach (var g in team)
            {
                Leave(g);
                g.w = 0;
                g.Warp(Spawn(g.i));
                g.body.gameObject.SetActive(true);
            }
        }

        foreach (var g in team)
            View(g);
        for(int i=0;i<400;i++)TickRides(.1f);
        yield return ReviewBoarding();
        for(int i=0;i<400;i++)TickRides(.1f);
        yield return CheckAdmission();
        yield return ReviewThrillRides();
        Debug.Log("ART_RIDES_OK");
    }

    // Flood from spawn on a half-metre grid using the guest's standing clearance.
    // A clear boarding point alone does not prove the path to it is open.
    void CheckRoutes(int world)
    {
        const int cols=373, rows=305;
        var seen=new bool[cols*rows];
        var goals=new System.Collections.Generic.List<V>();
        for(int i=0;i<sites.Length;i++)goals.Add(Door(i));
        foreach(var p in Service)goals.Add(p+V.back*4.5f);
        goals.Add(Ship+P(0,-12));
        goals.Add(P(73,-6));goals.Add(P(-65,12));goals.Add(P(0,90));goals.Add(P(78,67));
        var reached=new bool[goals.Count];
        var queue=new System.Collections.Generic.Queue<int>();
        var hits=new Collider[10];
        var origin=Offset(world);
        void Visit(int cell)
        {
            if(seen[cell])return;
            seen[cell]=true;
            var local=P((cell%cols)*.5f-WestEast,(cell/cols)*.5f+South);
            var low=origin+local+V.up*.41f;
            int count=Physics.OverlapCapsuleNonAlloc(low,low+V.up*1.05f,.32f,hits);
            for(int j=0;j<count;j++)if(!(hits[j] is CharacterController))return;
            queue.Enqueue(cell);
            for(int j=0;j<goals.Count;j++)
                if(!reached[j] && (local-goals[j]).sqrMagnitude<.4f)reached[j]=true;
        }
        Visit(65*cols+184);
        while(queue.Count>0)
        {
            int k=queue.Dequeue();
            if(k%cols>0)Visit(k-1);
            if(k%cols<cols-1)Visit(k+1);
            if(k>=cols)Visit(k-cols);
            if(k+cols<seen.Length)Visit(k+cols);
        }
        for(int j=0;j<goals.Count;j++)Expect(reached[j],$"no path to {j} {goals[j]} in {world}");
        if(world==1)Expect(!seen[16*cols+186],"ticket bypass through perimeter");
        Debug.Log("LAYOUT_ROUTES world="+world+" destinations="+goals.Count);
    }

    void CheckWalking(Guest g)
    {
        // Use the live character controller, with no teleport between lane and gate.
        void Walk(V direction,int n)
        {
            for(int k=0;k<n;k++)g.cc.Move(direction*.075f-V.up*.03f);
        }
        var c=sites[0];
        g.Warp(P(0,-20));
        Physics.SyncTransforms();
        Walk(V.forward,77);
        Expect(Flat(g.At-Door(0))<.25f,"south entry "+g.w+" "+g.At);
        float maxError=0;
        for(int j=1;j<=600;j++)
        {
            float t=j*Mathf.PI/300;
            V destination=c+P(Mathf.Sin(t),-Mathf.Cos(t))*7.28f;
            var delta=V.ProjectOnPlane(destination-g.At,V.up);
            g.cc.Move(V.ClampMagnitude(delta,.085f)-V.up*.031f);
            maxError=Mathf.Max(maxError,Flat(g.At-destination));
        }
        Expect(maxError<.3f,"physical circle "+g.w+" drift "+maxError);
        Walk(V.forward,32);
        Expect(Flat(g.At-c)>6.5f,"walked onto turntable");
        foreach(int id in new[]{3,4,5,6,SwingId})
        {
            var start=Door(id)+V.back*(id==5?10.8f:6.3f);
            g.Warp(start);
            Walk(V.forward,id==5?144:84);
            Scan(g);
            Expect(g.near==id,"walk-in "+id+" w"+g.w+" "+g.At);
            if(g.near!=id)continue;
            Board(g);
            Leave(g);
            Expect(g.At.x>Door(id).x+1.6f,"separate exit "+id+" "+g.At);
            Walk(V.back,id==5?148:87);
            Expect(g.At.z<start.z+.3f,"walk-out "+id+" w"+g.w+" "+g.At);
        }
        g.Warp(P(78,67));Walk(V.forward,24);
        Expect(g.At.z>67.66f && g.At.z<68.1f,"seat contact "+g.At);
        Walk(V.back,11);Walk(V.right,58);Walk(V.forward,102);Walk(V.left,36);
        Expect(g.At.z>73.4f && g.At.x<80.5f,"bench walkaround "+g.At);
        g.Warp(P(WestEast-2,53));Walk(V.right,44);
        Expect(g.At.x>WestEast-.7f && g.At.x<WestEast-.3f,"boundary contact "+g.At);
        Debug.Log("LAYOUT_WALK world="+g.w+" ringDeviation="+maxError);
    }

    void CheckSurfaces()
    {
        int n=0;
        foreach(var collider in FindObjectsOfType<Collider>())
        {
            if(!collider.enabled || collider is CharacterController || collider.isTrigger)continue;
            var filter=collider.GetComponent<MeshFilter>();
            var renderer=collider.GetComponent<Renderer>();
            Expect(filter && renderer && renderer.enabled &&
              (collider is MeshCollider m && m.sharedMesh==filter.sharedMesh ||
               collider is BoxCollider b && b.size==V.one && b.center==V.zero && b.name=="Signal"),
              "invisible collision "+collider.name);
            n++;
        }
        Debug.Log("LAYOUT_SURFACES "+n);
    }

    IEnumerator CheckAdmission()
    {
        var g=team[1];
        int baseline=failures;
        var rig=g.body.GetComponentInChildren<StudentRig>(true);
        for(int w=0;w<2;w++)
        {
            g.w=w;
            g.pass=false;
            var l=land[w];
            TickRides(0);
            if(w==1)
            {
                g.Warp(Door(0));
                Board(g);
                Expect(g.ride==-1,"pass required");
                g.Warp(Gate+P(1,-3));
                Physics.SyncTransforms();
                for(int step=0;step<60;step++)g.cc.Move(P(0,.1f,-.028f));
                Expect(g.At.z<Gate.z && g.At.z>Gate.z-.8f,"physical closed turnstile "+g.At);
                g.Warp(Machines[0]+P(-.64f,-1.21f,-.12f));
                g.body.rotation=Quaternion.Euler(0,180,0);
                rig.Pose(.03f,false,false);
                Scan(g);
                Expect(g.terminal==0,"dispenser");
                Buy(g);
                Expect(g.pass,"purchase");
                yield return null;
                RenderReview("tickets",Offset(w)+Machines[0]+P(2.23f,-5.1f,1.73f),Offset(w)+Machines[0]+P(-.2f,0,1.18f),32);
            }
            g.Warp(Gate+P(1,-3));
            Physics.SyncTransforms();
            for(int step=0;step<60;step++)g.cc.Move(P(0,.1f,-.028f));
            Expect(g.At.z>Gate.z+2,"physical open turnstile "+w+" "+g.At);
            CheckWalking(g);
            g.Warp(sites[0]+V.left*(PonyFence+.55f));
            Scan(g);Expect(g.near!=0,"outside carousel fence");
            for(int i=0;i<PonyCount;i++)
            {
                var dir=V.ProjectOnPlane(l.ponies[i].position-l.carousel.position,V.up).normalized;
                g.Warp(sites[0]+dir*7.55f);
                Board(g);
                Expect(g.ride==0 && g.ready && g.pick==i,"near pony "+i);
                Leave(g);
            }
            g.Warp(Door(2));g.yaw=180;
            Board(g);
            Expect(g.ride<0,"boarded from ground");
            g.stick=Vector2.up;
            for(int j=0;j<550;j++)
            {
                PlayerActions.Walk(g,0,clock,1f/60);
                if(g.At.z<sites[2].z+2.27f)break;
            }
            g.stick=Vector2.zero;
            rig.Pose(.05f,false,false);
            Scan(g);
            Expect(g.near==2 && g.At.y>Deck-.1f,"ramp "+w+" "+g.At);
            yield return null;
            RenderReview("station"+w,l.center+sites[2]+P(-9.6f,15,7.5f),l.center+sites[2]+P(0,5.2f,2.72f),50);
            RenderReview("train"+w,l.center+sites[2]+P(3.23f,4.58f,4.13f),l.center+sites[2]+P(.05f,.98f,3.23f),51);
            Board(g);
            Expect(g.ride==2 && !g.ready,"train at platform");
            ConfirmRide(g);View(g);
            Leave(g);
            Expect(g.cc.enabled && g.At.y>Deck-.13f,"train exit");
            g.w=0;g.pass=false;g.Warp(Spawn(g.i));View(g);
        }
        var a=team[0];
        var b=team[1];
        TickRides(0);
        var home=land[0];
        for(int i=0;i<2;i++)
        {
            var d=V.ProjectOnPlane(home.ponies[i].position-home.carousel.position,V.up).normalized;
            team[i].Warp(sites[0]+d*7.55f);
        }
        Board(a);
        float start=home.spin;
        TickRides(.5f);
        Expect(start==home.spin,"second rider grace");
        Board(b);TickRides(.5f);
        Expect(a.pick==0 && b.pick==1 && home.spin>start,"paired live ponies");
        foreach(var guest in team)Leave(guest);
        a.Warp(Berth+V.left*.65f);
        b.Warp(Berth+V.right*.65f);
        Board(a);ConfirmRide(a);TickRides(.25f);
        Board(b);
        Expect(b.ride<0,"boarding moving train");
        for(int i=0;i<500 && !land[0].Docked;i++)TickRides(.1f);
        Board(b);ConfirmRide(b);TickRides(.1f);
        Expect(b.ride==2 && b.ready && land[0].Docked,"second passenger");
        for(int i=0;i<33;i++)TickRides(.1f);
        Expect(!land[0].Docked && land[0].trip>0 && land[0].trip<1,"dispatch after stop");
        foreach(var guest in team)
        {
            Leave(guest);
            guest.Warp(Spawn(guest.i));
            View(guest);
        }
        TickRides(0);
        foreach(int id in new[]{1,3,4,5,6,9,10,11,12,13,14,15,16})
        {
            bool lane=id>=3 && id<=6;
            a.Warp(Door(id)+V.right*2.38f);
            Scan(a);
            Expect(lane?a.near!=id:a.near==id,"frontage "+id);
            if(lane)
            {
                a.Warp(Door(id));Scan(a);
                Expect(a.near==id,"loading lane "+id);
            }
        }
        a.Warp(Spawn(0));
        a.near=-1;
        Debug.Log("BOARDING_TEST ponies=16 walkUp=2 failures="+(failures-baseline));
    }

    IEnumerator ReviewBoarding()
    {
        var a=team[0];
        var b=team[1];
        Physics.SyncTransforms();
        int before=failures;
        CheckSurfaces();
        for(int w=0;w<WorldCount;w++)CheckRoutes(w);
        for(int w=0;w<WorldCount;w++)
        for(int id=0;id<sites.Length;id++)
        foreach(float side in new[]{-.59f,0,.59f})
        {
            var p=Offset(w)+Door(id)+V.right*side+V.up*.41f;
            foreach(var hit in Physics.OverlapCapsule(p,p+V.up*1.05f,.32f))
                if(!(hit is CharacterController))
                    Expect(false,$"blocked entrance w{w} ride{id} x{side} {hit.name}");
        }

        foreach(int id in new[]{0,2,3,4,6,SwingId})
        {
            Enter(a,id);
            Enter(b,id);
            ConfirmRide(a);
            if(id==0 || id==6)
            {
                b.pick=a.pick;
                ConfirmRide(b);
                Expect(!b.ready,"duplicate seat "+id);
                b.pick=1;
            }
            ConfirmRide(b);
            if(id==4)
            {
                a.stick=Vector2.right;
                b.stick=Vector2.left;
                float min=10;
                for(int i=0;i<100;i++)
                {
                    Drive(a,.016f);
                    Drive(b,.016f);
                    min=Mathf.Min(min,V.Distance(Bug(a).position,Bug(b).position));
                }
                Expect(min>=2.08f,"bumper overlap "+min);
                ParkBuggy(a);
                ParkBuggy(b);
            }
            TickRides(.02f);
            foreach(var g in team)
            {
                View(g);
                g.body.GetComponentInChildren<StudentRig>(true).Pose(.08f,true,id==0,id==SwingId);
                Expect(!g.cc.enabled && g.ready,"boarding "+id);
            }
            Expect(V.Distance(a.At,b.At)>.56f,"overlap "+id);
            yield return null;
            if(id==2)
            {
                Transform car=land[0].cars[a.car];
                RenderReview("paired",car.TransformPoint(P(.97f,-3.17f,1.58f)),car.TransformPoint(P(0,0,.85f)),36);
            }
            foreach(var g in team)
            {
                UpdateChoice(g,true,false);
                View(g);
                if(id==2)Expect(!g.first && (g.cam.cullingMask & (1<<(12+g.i)))!=0,"coaster stays in third person");
                else Expect(g.first && (g.cam.cullingMask & (1<<(12+g.i)))==0,"first person "+id);
                if(id==4)
                {
                    g.stick=Vector2.up;
                    g.speed=Vector2.zero;
                    var car=Bug(g);
                    var start=car.position;
                    var heading=-car.forward;
                    Drive(g,.04f);
                    Expect(V.Dot(car.position-start,heading)>0,"cockpit forward");
                    g.stick=Vector2.right;
                    Drive(g,.04f);
                    Expect(V.SignedAngle(heading,-car.forward,V.up)>0,"cockpit steering");
                }
                Leave(g);
                View(g);
                Expect(g.cc.enabled && !g.first && g.body.up.y>.999f && Reachable(g,id) &&
                    (g.cam.cullingMask & (1<<(12+g.i)))!=0 && Mathf.Abs(g.At.y-(id==2?Deck:0))<.12f,"exit "+id);
            }
            Expect(Flat(a.At-b.At)>.66f,"crowded exit "+id);
        }
        foreach(var g in team)
        {
            g.Warp(Spawn(g.i));
            View(g);
        }
        Debug.Log("RIDE_TEST entrances="+(WorldCount*sites.Length*3)+" routes="+(WorldCount*sites.Length)+" paired=6 failures="+(failures-before));
    }
}
