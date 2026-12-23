using System.Collections;
using System.IO;
using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

public partial class Park
{
    void RenderReview(string name, V pos, V target, float fov = 48)
    {
        var cam = team[0].cam;
        Shader.SetGlobalVector("_StepA", team[0].cc.transform.position);
        Shader.SetGlobalVector("_StepB", team[1].cc.transform.position);
        var rect = cam.rect;
        var prev = RenderTexture.active;
        float field = cam.fieldOfView;
        float far=cam.farClipPlane;
        cam.farClipPlane=275;
        cam.rect = new Rect(0, 0, 1, 1);
        cam.fieldOfView = fov;
        cam.transform.position = pos;
        cam.transform.LookAt(target);
        var rt = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, Mathf.Max(1, QualitySettings.antiAliasing));
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var screen = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        screen.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        screen.Apply();
        File.WriteAllBytes(Path.Combine(albumPath, name + ".png"), screen.EncodeToPNG());
        Destroy(screen);
        RenderTexture.active = prev;
        cam.targetTexture = null;
        cam.rect = rect;
        cam.fieldOfView = field;
        cam.farClipPlane=far;
        RenderTexture.ReleaseTemporary(rt);
    }

    IEnumerator ReviewArt()
    {
        foreach (var g in team)
        {
            var skin = g.body.GetComponentInChildren<SkinnedMeshRenderer>();
            Expect(skin && skin.bones.Length == 17 && skin.sharedMesh.vertexCount > 50000 && System.Array.TrueForAll(skin.bones, b => b.name != "Bag"), "student rig " + g.i);
            g.body.localRotation = Quaternion.identity;
            g.Warp(P(g.i == 0 ? -.4f : .4f, -21.5f, -.12f));
            g.body.GetComponentInChildren<StudentRig>().Pose(.02f, false, false);
        }

        yield return null;
        RenderReview("cast", P(0, -24.9f, 1.08f), P(0, -21.5f, .85f), 32);
        RenderReview("uniform", P(-.4f, -22.83f, .86f), P(-.4f, -21.5f, .78f), 32);
        RenderReview("hands", P(.19f, -21.89f, .78f), P(-.19f, -21.5f, .78f), 36);
        RenderReview("portrait", P(0, -23.2f, 1.47f), P(0, -21.5f, 1.42f), 23);
        foreach (var g in team)
        {
            var rig = g.body.GetComponentInChildren<StudentRig>();
            var model = rig.GetComponent<SkinnedMeshRenderer>().sharedMesh;
            Expect(model.blendShapeCount >= 4 && model.GetBlendShapeName(2) == "Grip" &&
                model.GetBlendShapeName(3) == "SeatedPleats" && model.GetBlendShapeName(0) == "Blink" && model.GetBlendShapeName(1) == "Smile", "expression targets");
            rig.Blink(1);
        }

        yield return null;
        RenderReview("blink", P(0, -23.2f, 1.47f), P(0, -21.5f, 1.42f), 23);
        foreach (var g in team)
        {
            var rig = g.body.GetComponentInChildren<StudentRig>();
            rig.Blink(0);
            rig.Smile(1);
        }

        yield return null;
        RenderReview("smile", P(0, -23.2f, 1.47f), P(0, -21.5f, 1.42f), 23);
        RenderReview("angleA", P(-1.11f, -22.41f, 1.53f), P(-.4f, -21.5f, 1.47f), 24);
        RenderReview("angleB", P(1.15f, -22.49f, 1.51f), P(.455f, -21.5f, 1.43f), 24);
        RenderReview("locks", P(0, -19.91f, 1.52f), P(0, -21.5f, 1.42f), 26);
        foreach (var g in team)
            g.body.GetComponentInChildren<StudentRig>().Smile(0);
        RenderReview("avenue", Offset(1) + P(-5, -27, 1.47f), Offset(1) + P(-7.8f, -15, 2.12f), 48);
        RenderReview("market", Offset(1) + P(15.08f, -33.45f, 1.72f), Offset(1) + P(18.6f, -26.3f, 2.48f), 52);
        RenderReview("promenade", Offset(1) + P(-2, -34.3f, 1.36f), Offset(1) + P(.6f, -11.4f, 3.55f), 53);
        RenderReview("organ", Offset(1) + P(-.78f, -10.73f, 2.62f), Offset(1) + P(.2f, -7.42f, 3.03f), 68);
        RenderReview("garden", P(-33, -34.8f, 2.05f), P(-34, -23.5f, 2.65f), 51);
        RenderReview("swings", Offset(1) + P(-81, -9, 3.15f), Offset(1) + P(-77, 15, 7.8f), 48);
        RenderReview("midway", P(0, -25, 2.1f), P(0, -7, 4.5f), 51);
        RenderReview("festival", Offset(1) + P(0, -25, 2.1f), Offset(1) + P(0, -7, 4.5f), 51);
        RenderReview("studio", P(-17.5f, -24.6f, 1.74f), P(-18, -17, 2.1f));
        var survey=team[0].cam;
        float far=survey.farClipPlane;
        survey.farClipPlane=179;
        RenderReview("park",Offset(1)+P(0,-16,176),Offset(1)+P(0,16,0),49);
        RenderReview("arrival",Offset(1)+P(-47,-53,14),Offset(1)+P(-12,-39,0),49);
        RenderReview("crown",Offset(1)+P(0,-53,3.1f),Offset(1)+P(0,-36,4.55f),54);
        RenderReview("dial",Offset(1)+P(-3.5f,-31,5.5f),Offset(1)+P(0,-23,0),53);
        RenderReview("manor",Offset(1)+sites[5]+P(-3,-27,6),Offset(1)+sites[5]+P(0,0,7.6f),49);
        RenderReview("hollow",sites[5]+P(-3,-27,6),sites[5]+P(0,0,7.6f),49);
        void Detail(string name,V centre,V eye,V target,float lens=50,int era=1)
        {
            V pivot=Offset(era)+centre;
            RenderReview(name,pivot+eye,pivot+target,lens);
        }
        Detail("arbor",new V(13,0,31),P(-4,6,1.59f),P(.6f,0,2.85f),52);
        Detail("arborNight",new V(13,0,31),P(-4,6,1.59f),P(.6f,0,2.85f),52,0);
        Detail("verge",P(13,31),P(-4,3,1.12f),P(-.1f,.3f,.52f),53);
        Detail("pavers",P(0,-25),P(4.81f,-1,1.26f),P(1.1f,.25f,0),55);
        Detail("wetWalk",P(0,-25),P(4.81f,-1,1.26f),P(1.1f,.25f,0),55,0);
        Detail("counter",Service[0],P(-3.25f,-5.73f,1.612f),P(-2.96f,-1.51f,1.785f),47);
        Detail("counterNight",Service[0],P(-3.25f,-5.73f,1.612f),P(-2.96f,-1.51f,1.785f),47,0);
        Detail("shelves",Service[0],P(-4.37f,-2.49f,1.64f),P(-2.87f,2,1.53f),61);
        Detail("till",Service[0],P(-4.281f,-4.313f,1.691f),P(-4.831f,-2.932f,1.56f),45);
        Detail("office",Swings,P(-4.3f,-15,1.71f),P(-3.55f,-12.32f,1.65f),49);
        Detail("axle",sites[6],P(4,-9,17.4f),P(0,0,18.17f),41);
        Detail("bogie",sites[2],P(1.23f,-2.45f,2.7f),P(2.61f,0,2.59f),36);
        Detail("platform",sites[2],P(-2.5f,4.23f,4.1f),P(.39f,1.13f,3.2f),59);
        Detail("chain",sites[2],P(9.51f,-13.43f,10.23f),P(11.7f,-15.52f,10.98f),56);
        Detail("winch",sites[3],P(4.59f,-5.94f,2.06f),P(0,0,3.22f),55);
        RenderReview("grove",Offset(1)+P(30,38,2.1f),Offset(1)+P(12,38,2.2f),51);
        RenderReview("court",Offset(1)+P(22,14,2.1f),Offset(1)+P(20,23,1.6f),52);
        RenderReview("awning",Offset(1)+Swings+P(-3,-22,1.6f),Offset(1)+Swings+P(-1.7f,-13,2.11f),50);
        RenderReview("gate",Offset(1)+P(-5,-51,5.7f),Offset(1)+P(0,-36,1.8f),52);
        RenderReview("loop",Offset(1)+P(-19,-35,30),Offset(1)+P(-3,-7,0),55);
        RenderReview("queue",Offset(1)+sites[3]+P(9,-17,6),Offset(1)+sites[3]+P(0,-4,2),46);
        RenderReview("services",Offset(1)+Service[0]+P(-4,-13,2.7f),Offset(1)+Service[0]+V.up*2.09f,47);
        RenderReview("west",Offset(1)+P(-83,74,36),Offset(1)+P(-52,27,0),61);
        RenderReview("east",Offset(1)+P(40,-30,32),Offset(1)+P(55,5,0),61);
        RenderReview("north",Offset(1)+P(-6,25,28),Offset(1)+P(1,65,0),64);
        RenderReview("ring",Offset(1)+P(3,-20,3.2f),Offset(1)+P(0,-11,1.5f),58);
        RenderReview("rear",Offset(1)+P(53,41,14),Offset(1)+P(43,75,6),52);
        RenderReview("edge",Offset(1)+P(-65.3f,-6,2.9f),Offset(1)+P(-65,18,4),58);
        RenderReview("plaza",P(0,-50,4),P(0,-36,2),55);
        survey.farClipPlane=far;
        var a = team[0];
        Physics.SyncTransforms();
        foreach (var g in team)
        {
            g.Warp(Spawn(g.i));
            g.body.rotation = Quaternion.Euler(0, 180, 0);
            g.stick = Vector2.up;
            g.body.GetComponentInChildren<StudentRig>().Pose(.016f, false, false);
        }

        for (int i = 0; i < 49; i++)
        {
            foreach (var g in team)
            {
                PlayerActions.Walk(g, 0, i / 60f, 1f / 60);
                g.body.GetComponentInChildren<StudentRig>().Pose(1f / 60, false, false);
            }

            if (i == 24)
            {
                Debug.Log("ART_FEET " + a.At.y);
                Expect(Mathf.Abs(a.At.y + .011f) < .018f, "sole clearance");
            }

            if (i % 12 == 0)
            {
                yield return null;
                RenderReview("swing" + i, P(-4.15f, a.At.z + .78f, 1.05f), a.At + V.up * .86f, 37);
                RenderReview("stride" + i, P(4.15f, a.At.z - .55f, 1.05f), team[1].At + V.up * .86f, 37);
            }
        }

        View(a);
        RenderReview("roam", a.cam.transform.position, a.cam.transform.position + a.cam.transform.forward, 52);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sprintReview")>=0)
        {
            yield return BenchmarkRun();
            yield return TrackRun();
            yield return WalkReview(false,false,true);
        }
        yield return InspectRun();
        AuditStride();
        yield return null;
        RenderReview("loafer", a.At + P(-.761f, .345f, .21f), a.At + P(0, .014f, .158f), 26);
        a.Warp(P(0, -14.54f));
        Physics.SyncTransforms();
        for (int i = 0; i < 144; i++)
        {
            LocalInput.RotateView(a, 5, i < 72 ? -4 : 4);
            PlayerView.Orbit(a, a.cc.transform.position, .016f);
            Expect(a.pitch >= -26 && a.pitch <= 53 && V.Angle(a.cam.transform.forward, Quaternion.Euler(a.pitch, a.yaw, 0) * V.forward) < .1f, "camera pitch");
        }

        Expect(Mathf.Abs(Mathf.DeltaAngle(a.yaw, 0)) < .01f, "orbit wrap");
        foreach (var g in team)
        {
            g.Warp(Spawn(g.i));
            g.pitch = 12;
            g.cameraDistance = 3.65f;
            View(g);
        }

        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-walkReview") >= 0)
        {
            yield return WalkReview(false,false,true);
            yield return WalkReview(true);
            yield return WalkReview(false);
            yield return WalkReview(false, true);
        }

        yield return ReviewRides();
        yield return ReviewEscort();
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-walkReview") >= 0 ||
            System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rideReview") >= 0)
            yield return ParkReel();
        Debug.Log("ART_CHECK_COMPLETE");
    }

    // Track both contact pivots and the planted foot in world space over several steps.
    // This compares main-thread work, not total render time.
    IEnumerator BenchmarkRun()
    {
        var actual=new VertexLoop[2];
        var cpu=new VertexLoop[2];
        foreach(var g in team)
        {
            var loop=actual[g.i]=g.body.GetComponentInChildren<VertexLoop>(true);
            var test=cpu[g.i]=new GameObject("CPU reference").AddComponent<VertexLoop>();
            test.Setup(loop.Clip,loop.GetComponent<MeshRenderer>().sharedMaterial);
            test.Prepare(true);
            test.gameObject.SetActive(false);
        }
        foreach(var pair in new[]{cpu,actual})
        {
            var watch=new System.Diagnostics.Stopwatch();
            for(int j=0;j<52;j++)
            {
                if(j>=4)watch.Start();
                for(int i=0;i<2;i++)pair[i].Display(Mathf.Repeat(j*1.75f/60+i*.5f,1),true);
                watch.Stop();
                if(j%4==3)yield return null;
            }
            Debug.Log($"SPRINT_CPU_MS pair accelerated={pair[0].Accelerated} average={watch.Elapsed.TotalMilliseconds/48:F4}");
            foreach(var loop in pair)loop.Display(0,false);
        }
        foreach(var loop in cpu)Destroy(loop.gameObject);
    }

    // Fixed-step simulation on a real park lane. No readback, image encoding
    // or artificial delay between draws. Collect frame intervals after warmup.
    IEnumerator TrackRun()
    {
        const float dt=1f/60;
        var cam=team[0].cam;
        var rect=cam.rect;
        var rt=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32,
            RenderTextureReadWrite.Default,Mathf.Max(1,QualitySettings.antiAliasing));
        cam.targetTexture=rt;
        cam.rect=new Rect(0,0,1,1);
        var rigs=new StudentRig[2];
        foreach(var g in team)
        {
            rigs[g.i]=g.body.GetComponentInChildren<StudentRig>();
            g.Warp(P(12.5f+(g.i==0?-.62f:.62f),-27));
            g.yaw=0;
            g.pitch=12;
            g.body.localRotation=Quaternion.Euler(0,180,0);
        }
        var samples=new double[90];
        double last=0,total=0;
        for(int i=0;i<132;i++)
        {
            foreach(var g in team)
            {
                g.stick=Vector2.up;
                PlayerActions.Walk(g,0,i*dt,dt,true);
                rigs[g.i].Pose(dt,false,false);
            }
            TickRides(dt);
            PlayerView.Orbit(team[0],team[0].cc.transform.position,dt);
            cam.Render();
            yield return null;
            double now=Time.realtimeSinceStartupAsDouble;
            if(i>=42) total+=samples[i-42]=(now-last)*1000;
            last=now;
        }
        System.Array.Sort(samples);
        Debug.Log($"SPRINT_DRAW_720P avgMs={total/90:F2} p95Ms={samples[85]:F2} end={team[0].At} {team[1].At}");
        cam.targetTexture=null;
        cam.rect=rect;
        RenderTexture.ReleaseTemporary(rt);
    }

    // Sample real park rendering, including repeated starts, stops and the first handoff.
    // No image readbacks or file writes in the measured loop.
    IEnumerator ProfileRun(int viewsCount)
    {
        var rigs=new StudentRig[2];
        var targets=new RenderTexture[viewsCount];
        var elapsed=new double[3,240];
        var cpu=new double[3,240];
        int[] used=new int[3];
        const float dt=1f/60;
        foreach(var g in team)
        {
            g.Warp(P(12.5f+(g.i==0?-.62f:.62f),-27));
            g.body.localRotation=Quaternion.Euler(0,180,0);
            g.cam.enabled=false;
            rigs[g.i]=g.body.GetComponentInChildren<StudentRig>();
            rigs[g.i].Pose(dt,false,false);
            if(g.i>=viewsCount)continue;
            targets[g.i]=RenderTexture.GetTemporary(1920/viewsCount,1080,24,RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Default,Mathf.Max(1,QualitySettings.antiAliasing));
            g.cam.rect=new Rect(0,0,1,1);
            g.cam.targetTexture=targets[g.i];
        }
        for(int i=-20;i<240;i++)
        {
            int n=i%120;
            int kind=n<26 ? 0 : n<92 ? 1 : 2;
            double start=Time.realtimeSinceStartupAsDouble;
            foreach(var g in team)
            {
                g.yaw=0;
                g.stick=n>=0 && n<92?Vector2.up:Vector2.zero;
                PlayerActions.Walk(g,0,i*dt,dt,true);
                rigs[g.i].Pose(dt,false,false);
            }
            double after=Time.realtimeSinceStartupAsDouble;
            clock+=dt;
            TickRides(dt);
            for(int j=0;j<viewsCount;j++)
            {
                var g=team[j];
                g.yaw=27*Mathf.Sin(i*.039f);
                PlayerView.Orbit(g,g.cc.transform.position,dt);
                g.cam.Render();
            }
            yield return null;
            if(i<0)continue;
            cpu[kind,used[kind]]=(after-start)*1000;
            elapsed[kind,used[kind]++]=(Time.realtimeSinceStartupAsDouble-start)*1000;
        }
        // Check for queued GPU work that a hidden window can otherwise mask.
        double finish=Time.realtimeSinceStartupAsDouble;
        if(SystemInfo.supportsAsyncGPUReadback)
            UnityEngine.Rendering.AsyncGPUReadback.Request(targets[viewsCount-1],0,0,1,0,1,0,1).WaitForCompletion();
        Debug.Log($"DRAIN views={viewsCount} fpsTarget={Application.targetFrameRate} tailMs={(Time.realtimeSinceStartupAsDouble-finish)*1000:F2}");
        for(int i=0;i<3;i++)
        {
            int count=used[i],slow=0,late=0;
            var times=new double[count];
            double sum=0,high=0,meanCPU=0;
            for(int j=0;j<count;j++)
            {
                sum+=times[j]=elapsed[i,j];
                meanCPU+=cpu[i,j];
                high=System.Math.Max(high,cpu[i,j]);
                if(times[j]>22)slow++;
                if(times[j]>37)late++;
            }
            System.Array.Sort(times);
            Debug.Log($"PACE views={viewsCount} segment={i} n={count} cpuMs={meanCPU/count:F3} cpuMax={high:F3} mean={sum/count:F2} p95={times[(int)(count*.95)]:F2} worst={times[count-1]:F2} over22={slow} over37={late}");
        }
        foreach(var g in team)
        {
            g.cam.targetTexture=null;
            g.cam.enabled=true;
            g.cam.rect=new Rect(.5f*g.i,0,.5f,1);
            if(g.i<viewsCount)RenderTexture.ReleaseTemporary(targets[g.i]);
        }
    }

    bool strideCheck;
    IEnumerator CheckStrideOnly()
    {
        checking=strideCheck=true;
        Application.runInBackground=true;
        yield return null;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-strideProfile")>=0)
        {
            yield return ProfileRun(1);
            yield return ProfileRun(2);
        }
        yield return TrackRun();
        foreach(var g in team)
        {
            Expect(Mathf.Abs(g.locomotion.magnitude-PlayerActions.SprintSpeed)<.01f,"blocked sprint");
            Expect(g.body.GetComponentInChildren<VertexLoop>(true).Active,"run not displayed");
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-strideProbe")>=0)
            ProbeStride();
        foreach(var g in team)
        {
            var rig=g.body.GetComponentInChildren<StudentRig>();
            g.stick=Vector2.zero;
            for(int i=0;i<48;i++)
            {
                PlayerActions.Walk(g,0,i/60f,1f/60,true);
                rig.Pose(1f/60,false,false);
            }
            Expect(!rig.GetComponentInChildren<VertexLoop>(true).Active,"did not stop");
        }
        yield return CheckSolo(0);
        yield return CheckSolo(1);
        Debug.Log("STRIDE_CHECK failures="+failures);
        Application.Quit(failures==0?0:1);
    }

    // Optional single transient diagnostic in the OS temp directory.
    void ProbeStride()
    {
        var lens=new GameObject("Stride probe").AddComponent<Camera>();
        lens.enabled=false;
        lens.orthographic=true;
        lens.orthographicSize=.93f;
        lens.clearFlags=CameraClearFlags.SolidColor;
        lens.backgroundColor=new Color(.49f,.55f,.62f);
        const int w=190,h=268;
        var tex=new Texture2D(w*6,h*5,TextureFormat.RGB24,false);
        var prev=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(w,h,24);
        lens.targetTexture=rt;
        lens.aspect=(float)w/h;
        foreach(var g in team)
        {
            var loop=g.body.GetComponentInChildren<VertexLoop>(true);
            lens.cullingMask=1<<(12+g.i);
            var target=g.cc.transform.position+V.up*.84f;
            for(int i=0;i<12;i++)
            {
                loop.Display((i%6)/6f+.022f,true);
                lens.transform.position=target+(i<6 ? V.back : g.i==0 ? V.forward : new V(-1f,0,.34f))*3;
                lens.transform.LookAt(target);
                lens.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,w,h),i%6*w,(3-g.i*2-i/6)*h);
            }
        }
        // Compare a handoff to the visible walk at several weights.
        var actor=team[0];
        var skin=actor.body.GetComponentInChildren<SkinnedMeshRenderer>(true);
        var runner=actor.body.GetComponentInChildren<VertexLoop>(true);
        lens.cullingMask=1<<12;
        V aim=actor.cc.transform.position+V.up*.84f;
        lens.transform.position=aim+new V(-1,0,2.7f);
        lens.transform.LookAt(aim);
        for(int i=0;i<6;i++)
        {
            skin.enabled=i==0;
            runner.Display(.34f,i>0,skin,(i-1)*.25f);
            lens.Render();
            RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,w,h),i*w,4*h);
        }
        string path=Path.Combine(Path.GetTempPath(),"StarfallStride-"+System.Guid.NewGuid().ToString("N")+".png");
        File.WriteAllBytes(path,tex.EncodeToPNG());
        Debug.Log("STRIDE_PROBE "+path);
        RenderTexture.active=prev;
        lens.targetTexture=null;
        RenderTexture.ReleaseTemporary(rt);
        Destroy(lens.gameObject);
        Destroy(tex);
    }

    IEnumerator InspectRun()
    {
        var g=team[0];
        var rig=g.body.GetComponentInChildren<StudentRig>();
        g.Warp(P(-1,-31));
        g.body.localRotation=Quaternion.Euler(0,180,0);
        for(int i=0;i<=88;i++)
        {
            g.stick=i<70?Vector2.up:Vector2.zero;
            PlayerActions.Walk(g,0,i/60f,1f/60,true);
            rig.Pose(1f/60,false,false);
            if(i>=30 && (i-30)%4==0)
            {
                yield return null;
                var loop=rig.GetComponentInChildren<VertexLoop>(true);
                if(i==42)
                {
                    Expect(loop.Active && !rig.GetComponent<SkinnedMeshRenderer>().enabled && loop.GetComponent<MeshFilter>().sharedMesh.bindposes.Length==0,"run renderer");
                    Debug.Log("RUN_SURFACE active="+loop.Active+" skin="+rig.GetComponent<SkinnedMeshRenderer>().enabled);
                }
                RenderReview("run"+i,g.At+P(-3.22f,.13f,.93f),g.At+V.up*.855f,34);
            }
        }
    }

    void AuditStride()
    {
        foreach (var g in team)
        {
            var rig = g.body.GetComponentInChildren<StudentRig>();
            var joints = rig.GetComponent<SkinnedMeshRenderer>().bones;
            g.Warp(P(g.i == 0 ? -.55f : .55f, -31));
            g.body.rotation = Quaternion.Euler(0, 180, 0);
            g.stick = Vector2.up;
            rig.Pose(1f / 60, false, false);
            int contacts = 0;
            float lo = 2, hi = 0, slip = 0, clearance = 0, maxRise = 0;
            var planted = new bool[2];
            var last = new V[2];
            for (int k = 0; k < 168; k++)
            {
                PlayerActions.Walk(g, 0, k / 60f, 1f / 60);
                rig.Pose(1f / 60, false, false);
                if (k < 36)
                    continue;
                float footHeight = 1;
                lo = Mathf.Min(lo, joints[0].localPosition.y);
                hi = Mathf.Max(hi, joints[0].localPosition.y);
                for (int j = 0; j < 2; j++)
                {
                    var foot = joints[6 + 3 * j];
                    var toe = foot.TransformPoint(new V(0, -.091f, -.165f));
                    var heel = foot.TransformPoint(new V(0, -.091f, .037f));
                    float h = Mathf.Min(toe.y, heel.y) - g.At.y;
                    footHeight = Mathf.Min(h, footHeight);
                    maxRise = Mathf.Max(maxRise, h);
                    bool flat = Mathf.Abs(toe.y - heel.y) < .001f && Mathf.Abs(h) < .003f;
                    if (flat && planted[j])
                    {
                        slip = Mathf.Max(slip, V.Distance(heel, last[j]));
                        contacts++;
                    }

                    planted[j] = flat;
                    last[j] = heel;
                }

                clearance = Mathf.Max(clearance, Mathf.Abs(footHeight));
            }

            Debug.Log($"STRIDE_CHECK {g.i} pos {g.At} hips {hi - lo:F4} clearance {clearance:F4} slide {slip:F4} lift {maxRise:F4} flatPairs {contacts}");
            Expect(contacts > 20 && slip < .0035f && clearance < .005f && hi - lo < .058f && maxRise > .017f, "foot contact");
        }
    }

    IEnumerator WalkReview(bool closeup, bool profile = false, bool sprint = false)
    {
        var folder = Path.Combine(albumPath, sprint ? "Run" : closeup ? "Expressions" : profile ? "Footwork" : "Walk");
        Directory.CreateDirectory(folder);
        var camera = team[0].cam;
        var rect = camera.rect;
        var previous = RenderTexture.active;
        var rt = RenderTexture.GetTemporary(960, 540, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, Mathf.Max(1, QualitySettings.antiAliasing));
        var frameTex = new Texture2D(960, 540, TextureFormat.RGB24, false);
        camera.rect = new Rect(0, 0, 1, 1);
        camera.fieldOfView = closeup ? 22 : 39;
        camera.targetTexture = rt;
        var rigs = new StudentRig[2];
        foreach (var g in team)
        {
            g.Warp(closeup ? P(g.i == 0 ? -.295f : .295f, -21.5f) : P(g.i == 0 ? -.56f : .56f, -27.2f));
            g.body.localRotation = Quaternion.Euler(0, closeup ? 0 : 180, 0);
            if(sprint)g.Warp(P(12.5f+(g.i==0?-.62f:.62f),-27));
            if (profile && g.i == 1)
                g.Warp(P(3, -35));
            rigs[g.i] = g.body.GetComponentInChildren<StudentRig>();
            rigs[g.i].Pose(1f / 48, false, false);
        }

        for (int f = 0; f < (sprint?312:156); f++)
        {
            for (int j = 0; j < (profile || sprint ? 1 : 2); j++)
                foreach (var g in team)
                {
                    if (closeup)
                    {
                        rigs[g.i].LookToward(team[1 - g.i].At, true, 1f / 48);
                        rigs[g.i].Pose(1f / 48, false, false);
                        continue;
                    }

                    if (profile && g.i == 1)
                        continue;
                    float sample=sprint ? f*.5f : f;
                    g.stick = sample > 5 + g.i * 3 && sample < 143 - g.i * 3 ? Vector2.up : Vector2.zero;
                    PlayerActions.Walk(g, 0, sample / 24f, 1f / 48,sprint);
                    rigs[g.i].Pose(1f / 48, false, false);
                }

            Shader.SetGlobalVector("_StepA", team[0].cc.transform.position);
            Shader.SetGlobalVector("_StepB", team[1].cc.transform.position);
            if(sprint && f==260)
            {
                Debug.Log("SPRINT_ROUTE "+team[0].At+" "+team[1].At);
                foreach(var g in team)Expect(g.At.z> -27+PlayerActions.SprintSpeed*4.8f,"sprint path blocked "+g.i);
            }
            float angle = Mathf.SmoothStep(0, 180, Mathf.InverseLerp(15, 144, sprint ? .5f*f : f));
            V look = (team[0].At + team[1].At) * .5f + V.up * .88f;
            camera.transform.position = look + Quaternion.Euler(0, angle, 0) * P(0, -3.65f, .47f);
            if (closeup)
            {
                look = (team[0].At + team[1].At) * .5f + V.up * 1.449f;
                camera.transform.position = look + Quaternion.Euler(0, 10 * Mathf.Sin(f * Mathf.PI * 2 / 156), 0) * P(0, -1.44f, .057f);
            }

            if (profile)
            {
                look = team[0].At + V.up * .86f;
                camera.transform.position = look + P(-2.91f, .11f, .054f);
            }

            camera.transform.LookAt(look);
            // SkinnedMeshRenderer evaluates a new pose only once per Unity frame.
            yield return null;
            camera.Render();
            RenderTexture.active = rt;
            frameTex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            frameTex.Apply();
            File.WriteAllBytes(Path.Combine(folder, f.ToString("000") + ".jpg"), frameTex.EncodeToJPG(92));
            RenderTexture.active = previous;
        }

        camera.targetTexture = null;
        camera.fieldOfView = 52;
        camera.rect = rect;
        RenderTexture.ReleaseTemporary(rt);
        Destroy(frameTex);
        foreach (var g in team)
        {
            g.Warp(Spawn(g.i));
            View(g);
        }
    }
}
