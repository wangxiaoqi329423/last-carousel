using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;
using UnityEngine;
using System.Collections;
using System.IO;

public partial class Park
{
    bool checking;
    bool storyCheck;
    bool SkipCaptures => strideCheck || storyCheck;
    bool testHold;
    IEnumerator Snapshot(string name)
    {
        if(SkipCaptures)yield break;
        yield return CaptureScreen(name+"-ui");
        if(reading)yield break;
        {
            var rt = RenderTexture.GetTemporary(640, 720, 24);
            var both = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            foreach (var g in team)
            {
                var rect = g.cam.rect;
                g.cam.rect = new Rect(0, 0, 1, 1);
                g.cam.targetTexture = rt;
                g.cam.Render();
                RenderTexture.active = rt;
                both.ReadPixels(new Rect(0, 0, 640, 720), g.i * 640, 0);
                RenderTexture.active = null;
                g.cam.targetTexture = null;
                g.cam.rect = rect;
            }

            both.Apply();
            if (name == "worlds" || name == "chapter1" || name == "entrance" || name=="gate" || name=="charge")
                File.WriteAllBytes(Path.Combine(albumPath, name + "-views.png"), both.EncodeToPNG());
            RenderTexture.ReleaseTemporary(rt);
            Destroy(both);
        }
    }

    int failures;
    void Expect(bool passed,string label)
    {
        if(!passed){failures++;Debug.LogError("STORY_FAIL "+label);}
    }

    void ReadTogether()
    {
        int remaining=dialogue.Length-lineIndex;
        while(remaining-->0) ReadPairLine();
    }

    void ReadPairLine()
    {
        Acknowledge(0); Acknowledge(0);
        Expect(reading && pageReady==1,"one player skipped the page");
        Acknowledge(1);
    }

    static bool reviewedStory;
    bool ReviewKey() => Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E);
    // Optional interactive demonstration. No save progress or puzzle state carries into play.
    IEnumerator StoryReview()
    {
        reviewedStory=checking=true;
        albumPath=Path.GetFullPath(Path.Combine(Application.dataPath,"../../QA/Story"));
        Directory.CreateDirectory(albumPath);
        SelectMode(2);
        BeginRun(0);
        yield return new WaitForSecondsRealtime(.4f);
        IEnumerator Shot(string name)
        {
            yield return CaptureScreen(name);
            float until=Time.realtimeSinceStartup+2.2f;
            while(Time.realtimeSinceStartup<until && !ReviewKey()) yield return null;
        }
        yield return Shot("intro-ui");
        ReadPairLine();
        yield return Shot("story-b");
        ReadPairLine();
        yield return Shot("story-a");
        ReadTogether();
        yield return Shot("entrance-ui");
        SelectMode(0);
        yield return Shot("solo-spawn-0");
        SelectMode(2);
        Advance(1);
        ReadTogether();
        foreach(var p in team)
        {
            p.pass=true;
            p.Warp(Door(2));
            Enter(p,2);
            View(p);
            p.phone=true;
            PostReply(p);
        }
        yield return Shot("qq-split");
        SelectMode(0);
        yield return Shot("qq-solo-0");
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    IEnumerator Check(bool storyOnly=false)
    {
        checking = true;
        storyCheck = storyOnly;
        Application.runInBackground = true;
        if(!storyOnly)
        {
            albumPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../../QA/Story"));
            Directory.CreateDirectory(albumPath);
            yield return new WaitForSecondsRealtime(.45f);
            yield return CaptureScreen("mode-select");
            yield return CheckBindings();
            yield return ReviewArt();
        }
        Expect(keepsakes.Length==Last+1 && notes.Length==Last+1,"keepsake index");
        if(storyOnly)
        {
            LobbyView();
            Expect(!team[1].cam.enabled && team[0].cam.rect.width==1,"title camera");
            yield return null;
            SelectMode(2);
            Expect(team[1].cam.enabled && team[0].cam.rect.width==.5f,"restore split from title");
            for(int chapter=1;chapter<=Last;chapter++)
            {
                BeginRun(chapter);
                Expect(act==chapter && reading && dialogue==scenes[chapter] && team[1].w==1,"resume "+chapter);
                Expect(team[1].pass==(chapter>1),"pass on resume "+chapter);
                if(chapter>=6)Expect(photo && echo && oldPhoto,"photos on resume "+chapter);
                paused=true;
                leaf=chapter;
                yield return null;
                paused=false;
            }
            oldPhoto=split=false;
            foreach(var guest in team)
            {
                guest.w=0;
                guest.Warp(Spawn(guest.i));
            }
            land[1].entryBarrier.gameObject.SetActive(true);
        }
        Expect(scenes.Length==Last+1 && closingTitles.Length==closing.Length,"story chapters");
        var a=team[0]; var b=team[1];
        stamps=0;
        BeginRun(0);
        Expect(chat.Count==beforeEntry.Length && !dialogue[1].inChat,"opening history");
        yield return Snapshot("intro");
        ReadPairLine();
        yield return CaptureScreen("story-b");
        ReadPairLine();
        yield return CaptureScreen("story-a");
        ReadTogether();
        yield return Snapshot("entrance");
        a.map=true;
        yield return Snapshot("guidemap");
        a.map=false;
        for(int i=0;i<sites.Length;i++)
        {
            a.Warp(Door(i));
            Expect(Nearest(a)==i,"wrong entrance "+i);
            if(i>=9&&i<=11){Enter(a,i); a.ball=Goal(a); if(PlayerActions.Mini(a,true,clock,.02f))Stamp(a); Leave(a);}
        }

        void In(int id)
        {
            foreach(var p in team){p.album=p.phone=p.map=false;Enter(p,id);}
        }
        void Ready(){UpdateChoice(a,false,true); UpdateChoice(b,false,true);}
        void Cycle(Guest g,int count){for(int n=0;n<count;n++)UpdateChoice(g,true,false);}
        void Step(float seconds)
        {
            for(int n=0;n<Mathf.RoundToInt(seconds*30)&&!reading;n++)
            {
                TickRides(1f/30); Progress(1f/30); RefreshSignals();
                View(a);View(b);
            }
        }
        void Chapter(int next)
        {
            Expect(act==next && reading,"entry "+next);
            Debug.Log("STORY_STEP "+next);
            ReadTogether();
        }

        Expect(FrameCount==4,"stamp book");
        frame=3;
        In(1); Ready();Step(3.2f);
        Expect(photo && !oldPhoto && act==0,"free photograph");
        Leave(a);Leave(b);
        In(0);
        Cycle(a,2); Ready();Step(8.2f);
        Expect(act==0 && !split,"free carousel");
        UpdateChoice(a,false,true); Cycle(a,6); UpdateChoice(a,false,true);
        Step(8.2f); Chapter(1);
        Expect(split&&a.w==0&&b.w==1,"world split");
        Expect(!b.pass && b.At.z<Gate.z && land[1].entryBarrier.gameObject.activeSelf,"arrive at public gate");
        View(a);View(b);
        yield return Snapshot("worlds");

        b.Warp(Machines[0]+Vector3.back*1.3f);Scan(b);Buy(b);Expect(b.pass,"story pass");
        In(2); Cycle(a,1); Cycle(b,2);Ready();Step(CoasterCourse.Duration+3.25f);
        Expect(act==1,"ride without QQ");
        Ready();
        a.phone=b.phone=true;
        PostReply(a);PostReply(b);
        Expect(a.phone && b.phone && chat[chat.Count-2].sender==0 && chat[chat.Count-1].sender==1,"chat direction");
        yield return CaptureScreen("qq-split");
        a.phone=b.phone=false;
        Expect(link.Exchanged,"signal exchange");
        Cycle(b,1);Ready();Step(CoasterCourse.Duration+3.25f);
        Expect(act==1,"wrong switch");
        UpdateChoice(b,false,true);Cycle(b,2);UpdateChoice(b,false,true);
        Step(1); yield return Snapshot("chapter1");
        Step(CoasterCourse.Duration+3.3f);Chapter(2);
        In(3);Ready();Step(2.4f);
        ConfirmRide(a);Expect(!a.lockIn,"platform order");
        for(int n=0;n<400 && !b.lockIn;n++){
            Step(.04f); if(Mathf.Abs(land[1].lift-5)<.5f)ConfirmRide(b);
        }
        for(int n=0;n<400 && !a.lockIn;n++){
            Step(.04f); if(Mathf.Abs(land[0].lift-8)<.5f)ConfirmRide(a);
        }
        Step(1);Chapter(3);
        In(4);
        void ParkCar(Guest p)
        {
            p.stick=new Vector2(p.i==0?-1:1,.5f);
            for(int k=0;k<19;k++)Drive(p,.02f);
            p.stick=Vector2.zero;
            for(int k=0;k<50;k++)Drive(p,.02f);
        }
        ParkCar(a);Step(.8f);
        Expect(!link.Charged && act==3,"premature charge");
        Step(1);Expect(link.Charged && act==3,"independent power");
        yield return Snapshot("charge");
        ParkCar(b);Step(1);Chapter(4);

        In(5);RefreshSignals();Physics.SyncTransforms();
        Chase(a,.02f,true);
        Expect(link.OpenCount(1)==0,"premature gate");
        for(int j=0;j<2;j++)
        {
            float z=j==0?LinkPuzzle.GateOne:LinkPuzzle.GateTwo;
            foreach(var p in team){
                p.Warp(P(0,z-1)); Physics.SyncTransforms();
                p.cc.Move(Vector3.forward*1.3f);
                Expect(p.At.z<z,"gate collision");
                View(p);
            }
            if(j==0)yield return Snapshot("gate");
            Chase(a,.02f,true);Chase(b,.02f,true);Physics.SyncTransforms();
            foreach(var p in team){
                p.cc.Move(Vector3.forward*1.1f);
                Expect(p.At.z>z,"remote latch failed");
            }
        }
        foreach(var p in team){p.Warp(P(0,76.1f));Chase(p,.02f,false);}
        Step(1);Chapter(5);
        In(1);frame=0;Ready();Step(3.3f);
        Expect(!oldPhoto && act==5 && photo,"wrong film");
        a.album=b.album=false;frame=1;Cycle(a,2);Ready();Step(3.3f);
        Expect(oldPhoto&&echo&&photo,"recover negative");
        yield return Snapshot("film");
        Chapter(6);
        In(6);Cycle(b,9);Ready();Step(15);
        Expect(act==6,"wrong cabin");
        Ready();Cycle(a,5);Cycle(b,5);Ready();Step(17);Chapter(7);
        In(7);testHold=true;Step(4);Expect(act==7,"door before rhythm");
        ConfirmRide(a);Expect(link.Knocks==0,"bad knock");
        ConfirmRide(b);ConfirmRide(b);ConfirmRide(a);Step(1);
        testHold=false;Step(.2f);Expect(sync==0,"released too early");
        testHold=true;Step(3.3f);Chapter(8);
        In(0);Ready();Step(9);Expect(ending==0,"first seats at finale");
        Ready();Cycle(a,1);Cycle(b,7);Ready();Step(8.3f);
        Expect(ending>0 && reading,"ending unavailable");
        for(int j=0;j<closing.Length;j++){Expect(lastPage==j,"missing page");ReadTogether();}
        Expect(!reading,"ending did not complete");
        var finale=closing[closing.Length-1];
        Expect(finale[finale.Length-3].cue==Cue.Call && finale[finale.Length-2].cue==Cue.Answer,"final response");
        ending=0;
        BeginRun(6);ReadTogether();
        Expect(oldPhoto&&echo&&photo&&b.w==1&&act==6&&a.album,"checkpoint film");
        int logged=beforeEntry.Length;
        for(int chapter=1;chapter<=6;chapter++)
            foreach(var line in scenes[chapter])
                if(line.inChat)
                {
                    Expect(logged<chat.Count && chat[logged].body==line.text && chat[logged].sender==line.speaker,"chat history");
                    logged++;
                }
        Expect(logged==chat.Count,"narration entered chat");
        yield return CheckSolo(0);
        yield return CheckSolo(1);
        SelectMode(2);
        Expect(!Solo && team[1].InputIndex==1 && team[0].cam.enabled && team[1].cam.enabled && team[1].cam.rect.width==.5f,"split restore");
        if(failures==0)Debug.Log("PARK_CHECK_OK");
        Application.Quit(failures==0?0:1);
    }
}
