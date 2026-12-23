using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Park : MonoBehaviour
{
    Guest[] team = new Guest[2];
    int act;
    float sync, clock, photoTimer = -1, flash, ending, linger;
    bool started, paused, split, oldPhoto, cleanShot;
    readonly List<ChatLine> chat = new List<ChatLine>();
    AudioSource sound,score;
    AudioClip note, music;
    string albumPath;
    Texture2D photo, echo;
    int frame;
    readonly RideRig[] land = new RideRig[WorldCount];
    ModelPresenter views;
    readonly ParkAir[] air = new ParkAir[WorldCount];
    readonly Planting[] planting = new Planting[WorldCount];
    public void RefreshModels(ModelCatalog catalog) => views?.Refresh(catalog);
    void OnDestroy()
    {
        DisposePortraits();
        if(titleFace)Destroy(titleFace);
        if(font)Destroy(font);
        foreach (var garden in planting)
            garden?.Dispose();
        ReleasePointer();
        foreach (var atmosphere in air)
            atmosphere?.Dispose();
        views?.Dispose();
        foreach (var s in signals)
            s?.Dispose();
        if (knock)
            Destroy(knock);
        if (keyTap)
            Destroy(keyTap);
        if (chime)
            Destroy(chime);
        if (photo)
            Destroy(photo);
        if (echo)
            Destroy(echo);
        if (note)
            Destroy(note);
        if (music)
            Destroy(music);
    }

    void Start()
    {
        bool capture = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-captureMode") >= 0;
        Application.targetFrameRate = capture ? 30 : 60;
        QualitySettings.vSyncCount = 0;
        QualitySettings.shadows = capture ? ShadowQuality.Disable : ShadowQuality.All;
        QualitySettings.shadowDistance = 42;
        QualitySettings.shadowResolution = ShadowResolution.High;
        // Shared graphics memory is reported as VRAM on integrated adapters.
        // Leave headroom for capture even when Windows reports several GB.
        QualitySettings.shadowCascades = 2;
        QualitySettings.antiAliasing = 2;
        QualitySettings.maxQueuedFrames = 2;
        var sun = Obj("Park key light", V.zero, transform).gameObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(44, 32, 0);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = .82f;
        sun.shadowNormalBias = .28f;
        RenderSettings.sun = sun;
        var randomState = Random.state;
        Random.InitState(178);
        views = new ModelPresenter(Resources.Load<ModelCatalog>(ModelCatalog.ResourceName));
        for (int world = 0; world < WorldCount; world++)
        {
            var rig = land[world] = new RideRig(world);
            new Scenery(views, rig, world);
            air[world] = new ParkAir(rig.origin, world == 0);
            planting[world] = new Planting(rig.origin, world == 0);
            signals[world] = new RelayLights(rig.origin);
        }

        Random.state = randomState;
        gameObject.AddComponent<AudioListener>();
        sound = gameObject.AddComponent<AudioSource>();
        knock=Strike(false);
        keyTap=Strike(true);
        chime = Melody(new[] { 76, 83, 88 }, .151f);
        note = Melody(new[] { 76, 83 }, .115f);
        music=CarouselWaltz();
        sound.volume=.54f;
        score=gameObject.AddComponent<AudioSource>();
        score.clip=music;
        score.loop=true;
        score.volume=.23f;
        score.Play();
        for (int i = 0; i < 2; i++)
        {
            var g = team[i] = new Guest
            {
                i = i
            };
            var t = Obj(i == 0 ? "A" : "B", V.zero);
            g.cc = t.gameObject.AddComponent<CharacterController>();
            g.cc.height = 1.75f;
            g.cc.center = V.up * .894f;
            g.cc.skinWidth = .032f;
            g.cc.radius = .32f;
            g.cc.stepOffset = .29f;
            g.body = Obj("Facing", V.zero, t);
            g.ears = views.AttachPlayer(g.body, i, false);
            g.body.GetComponentInChildren<VertexLoop>(true)?.Prepare();
            g.cam = Obj("View " + i, V.zero).gameObject.AddComponent<Camera>();
            g.cam.rect = new Rect(i * .5f, 0, .5f, 1);
            g.cam.nearClipPlane = .045f;
            g.cam.farClipPlane = 125;
            g.cam.fieldOfView = 52;
            var effect = g.cam.gameObject.AddComponent<PrintLight>();
            if (capture) effect.UseColorEdges();
            g.Warp(Spawn(i));
            g.body.localEulerAngles = V.up * 180;
        }

        albumPath = Path.Combine(Application.persistentDataPath, "Photostrips");
        InitUI();
        PreparePortraits();
        stamps = PlayerPrefs.GetInt(StampKey, 0) & 7;
        furthest = Clamp(PlayerPrefs.GetInt(SaveKey, 0), 0, Last);
        TickRides(0);
        foreach (var g in team)
            View(g);
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-strideCheck") >= 0)
            StartCoroutine(CheckStrideOnly());
        else if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-storyCheck") >= 0)
            StartCoroutine(Check(true));
        else if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-parkCheck") >= 0)
            StartCoroutine(Check());
        else if (!reviewedStory && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-storyReview") >= 0)
            StartCoroutine(StoryReview());
    }

    AudioClip Melody(int[] tones, float step)
    {
        int l = (int)(step * 22050);
        var data = new float[l * tones.Length];
        for (int i = 0; i < data.Length; i++)
        {
            float t = (i % l) / 22050f, a = 2 * PI * 440 * t * Pow(2, (tones[i / l] - 69) / 12f);
            data[i] = (.27f * Sin(a) + .084f * Sin(a * 2.005f) + .05f * Sin(a / 2)) * Exp(-7 * t) * Min(t * 85, 1) * Clamp01((step - t) * 50);
        }

        var clip = AudioClip.Create("Music box", data.Length, 1, 22050, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Send(int who,string s)
    {
        AppendChat(who, s, act);
        sound.PlayOneShot(note);
        linger = 7;
    }

    void Leave(Guest g)
    {
        int id = g.ride;
        if (id < 0)
            return;
        g.ride = -1;
        if (id == 3 && act == 2 && g.i == 1)
            team[0].lockIn = false;
        g.ready = g.first = g.lockIn = false;
        g.elapsed = 0;
        g.speed = Vector2.zero;
        g.body.localScale = V.one;
        Platform(g,id);
        if(id==4)ParkBuggy(g);
        sync=0;
        if (id == 1)
            photoTimer = -1;
    }

    void ParkBuggy(Guest g)
    {
        var car=Bug(g);
        car.localPosition=sites[4]+P(g.i==0?-1.15f:1.15f,0);
        car.localRotation=Quaternion.identity;
        g.speed=Vector2.zero;
        g.lockIn=false;
    }

    void Enter(Guest g, int id, bool nearby=false)
    {
        if(g.ride>=0 || id<0 || id>=sites.Length)return;
        g.localBoarding=nearby;
        g.departure=P(g.At.x,g.At.z);
        g.ride = id;
        g.near=-1;
        g.locomotion=V.zero;
        if(id!=5 && !nearby)Platform(g,id);
        g.elapsed = g.shot = 0;
        g.pick = 0;
        g.panel = 0;
        g.reply = 0;
        g.first = false;
        g.score = g.tries = 0;
        g.ready = g.lockIn = false;
        if (id == 5)
        {
            g.yaw = 0;
            g.pitch = 12;
            g.body.rotation=Quaternion.Euler(0,180,0);
            g.Warp(P(g.i == 0 ? -1 : 1, 58));
        }

        if (id == 4)
        {
            ParkBuggy(g);
            g.ready=true;
            var other=team[1-g.i];
            if(other.w==g.w && other.ride==4 && (Bug(other).position-Bug(g).position).sqrMagnitude<4.6f)
                Bug(g).localPosition=sites[4]+P(g.i==0?-3.8f:3.8f,-2.4f);
            g.steer = 0;
        }

        if (id == 9 || id == 10 || id == 11)
            g.ball = Vector2.zero;
        if (id == 0 || id == 6)
            g.pick = g.i;
        if(id==SwingId)
        {
            var partner=team[1-g.i];
            int taken=partner.w==g.w && partner.ride==SwingId ? partner.pick:-1;
            g.pick=land[g.w].flying.Nearest(taken);
            g.ready=true;
        }
        if (id == 1)
            g.style = g.i;
    }

    int pointerReady;
    static void ReleasePointer()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus)
            ReleasePointer();
        pointerReady = Time.frameCount + 3;
    }

    void LateUpdate()
    {
        if (checking)
            return;
        Guest g = team[Solo ? soloIndex : 0];
        bool lockMouse = Application.isFocused && started && !reading && !paused && ending == 0 && !g.phone && !g.map && !g.album && (g.ride < 0 || g.ride == 5);
        if (!lockMouse)
        {
            if (Cursor.lockState != CursorLockMode.None)
                ReleasePointer();
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            pointerReady = Time.frameCount + 3;
        }
    }

    void Update()
    {
        if (checking)
            return;
        score.volume=MoveTowards(score.volume,paused?.07f:reading?.12f:.23f,Time.unscaledDeltaTime*.33f);
        if (!started)
        {
            ChooseMode();
            return;
        }

        if(ending==0 && Input.GetKeyDown(KeyCode.F10))cleanShot=!cleanShot;
        if (ending == 0 && (Input.GetKeyDown(KeyCode.Escape) || team[0].Hit(6) || team[1].Hit(6)))
        {
            paused = !paused;
            if(paused){leaf=act;turning=true;}
        }
        if (reading && !paused)
        {
            foreach (var g in team)
                if (!g.automated && (g.Hit(0) || Solo && Input.GetMouseButtonDown(0)))
                {
                    ReadPage(g.i);
                    if (pageReady == 0) break;
                }
            return;
        }

        if (paused || ending > 0)
        {
            if(paused)
            {
                AlbumInput();
                if(Input.GetMouseButtonDown(0) && Inside(114,574,320,61)){paused=false;return;}
            }
            bool tap=Input.GetMouseButtonDown(0);
            if (team[0].Hit(2) || team[1].Hit(2) || tap && Inside(114,711,160,52))
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            if (team[0].Hit(1) || team[1].Hit(1) || tap && Inside(284,711,160,52))
                Application.Quit();
            if (team[0].Hit(0) || team[1].Hit(0))
                paused = false;
            return;
        }

        float dt = Min(.05f, Time.deltaTime);
        clock += dt;
        linger -= dt;
        flash -= dt;
        if (Solo)
        {
            Control(team[soloIndex], dt);
            TickPartner(dt);
        }
        else
            foreach (var g in team)
                Control(g, dt);
        Shader.SetGlobalVector("_StepA", team[0].cc.transform.position);
        Shader.SetGlobalVector("_StepB", team[1].cc.transform.position);
        TickRides(dt);
        Progress(dt);
        RefreshSignals();
        foreach (var g in team)
            View(g);
    }

    void Control(Guest g, float dt)
    {
        g.toast -= dt;
        int i = g.i;
        g.stick = LocalInput.Movement(g.InputIndex);
        if (g.Hit(3))
        {
            g.phone = !g.phone;
            historyOffset[i] = 0;
            scrollAt[i] = Time.unscaledTime + .18f;
            g.reply = 0;
            g.album = g.map = false;
        }

        if (g.Hit(4))
        {
            g.map = !g.map;
            g.album = g.phone = false;
        }

        if (g.Hit(5))
        {
            g.album = !g.album;
            g.phone = g.map = false;
        }

        if (g.phone || g.album || g.map)
        {
            bool click=Input.GetMouseButtonDown(0);
            float u=Solo ? 360 : i*720;
            if (g.Hit(1) || click && (g.phone ? Inside(u+93,41,97,67) : Inside(u+53,669,133,62)))
                g.phone = g.album = g.map = false;
            if (g.phone) ScrollChat(g);
            if (g.phone && (g.Hit(2) || click && Inside(u+102,665,400,64)))
                g.reply = (g.reply + 1) % 3;
            if (g.phone && (g.Hit(0) || click && Inside(u+512,665,105,64)))
                PostReply(g);
            return;
        }

        if (g.Hit(1) && g.ride >= 0)
        {
            Leave(g);
            return;
        }

        if (g.ride < 0 || g.ride == 5)
        {
            LocalInput.Look(g, dt, Cursor.lockState == CursorLockMode.Locked && Time.frameCount >= pointerReady);
            PlayerActions.Walk(g, 0, clock, dt);
            if (g.ride == 5)
            {
                Chase(g, dt, g.Hit(0));
                return;
            }

            Scan(g);
            if(g.Hit(0) && g.terminal>=0){Buy(g);return;}
            if (g.Hit(0) && g.near >= 0)
            {
                int n = g.near;
                if (n == 8)
                {
                    g.hat ^= 1;
                    g.ears.gameObject.SetActive(g.hat == 1);
                    g.Say(g.hat == 1 ? "戴上兔耳发箍" : "收好发箍");
                }
                else if (n == 12 || n == 13 || n == 14 || n == 15)
                {
                    g.Say(new[] { "草莓棉花糖  ·  分你一半！", "咔嗒！拿到冰汽水", "许愿成功  ·  明年还要一起来", "园区广播  ·  切换音乐" }[n - 12]);
                    if (n == 15)
                    {
                        if (score.isPlaying)
                            score.Pause();
                        else
                            score.UnPause();
                    }
                    else
                    {
                        sound.PlayOneShot(note);
                        g.points++;
                    }
                }
                else if (n == 16)
                    g.map = true;
                else
                    Board(g);
            }

            return;
        }

        int r = g.ride;
        if (r == 1 && !g.ready && (team[1-i].ride != 1 || !team[1-i].ready))
        {
            int side = Abs(g.stick.x) > .6f ? (g.stick.x > 0 ? 1 : -1) : 0;
            if (side != 0 && g.panel == 0)
                frame = (frame + side + FrameCount) % FrameCount;
            g.panel = side;
        }

        UpdateChoice(g, g.Hit(2), g.Hit(0));
        if (g.ready)
            g.elapsed += dt;
        if (r == 4)
            Drive(g, dt);
        if (r >= 9 && r <= 11)
            Mini(g, dt);
    }

    void Drive(Guest g, float dt)
    {
        var buddy = team[1 - g.i];
        PlayerActions.Drive(g, Bug(g), buddy, buddy.w!=g.w ? null : Bug(buddy), dt);
    }

    void Mini(Guest g, float dt)
    {
        if (PlayerActions.Mini(g, g.Hit(0), clock, dt))
        {
            sound.PlayOneShot(note);
            Stamp(g);
        }
    }

    Vector2 Goal(Guest g) => PlayerActions.Goal(g, clock);
}
