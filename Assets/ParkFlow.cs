using Starfall;
using UnityEngine;
using static Starfall.Chapters;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

public partial class Park
{
    const string SaveKey = "Starfall.Story.Furthest.v1";
    const string StampKey = "Starfall.Souvenir.Stamps.v1";
    int stamps;
    int FrameCount => stamps == 7 ? 4 : 3;

    int furthest, pageReady, lastPage;
    void Stamp(Guest guest)
    {
        int mask = 1 << (guest.ride - 9);
        if ((stamps & mask) != 0)
            return;
        stamps |= mask;
        if (!checking)
        {
            PlayerPrefs.SetInt(StampKey, stamps);
            PlayerPrefs.Save();
        }

        sound.PlayOneShot(chime);
        if (stamps == 7)
            Send(1, "凑齐了！等会儿去拍张带金星的，我要拿来当头像");
        guest.Say(names[guest.ride] + "印章已盖好，在地图上查看。", 2);
    }

    bool reading;
    LinkPuzzle link = new LinkPuzzle();
    readonly RelayLights[] signals = new RelayLights[2];
    AudioClip knock, chime;
    readonly string[] routes =
    {
        "铃铛",
        "小鱼",
        "月亮"
    };
    readonly string[] poses =
    {
        "正面",
        "靠近",
        "歪头"
    };
    readonly string[] frames =
    {
        "薄荷蓝",
        "樱桃粉",
        "暮光紫",
        "金星纪念"
    };
    void BeginRun(int chapter)
    {
        started = true;
        foreach(var guest in team)guest.pass=chapter>=2;
        chat.Clear();
        for (int j = 0; j < chapter; j++)
            LogChapter(j);
        if (chapter > 0)
        {
            split = true;
            team[1].w = 1;
            for (int i = 0; i < 2; i++)
                Platform(team[i],target[chapter - 1]);
        }

        if (chapter >= 6)
        {
            // Reconstruct the puzzle evidence without writing duplicate pictures to the album folder.
            team[0].style = 2;
            team[1].style = 1;
            frame = 1;
            if (photo)
                Destroy(photo);
            if (echo)
                Destroy(echo);
            photo = PhotoStudio.Capture(views, team, 1, false);
            echo = PhotoStudio.Capture(views, team, 1, true);
            oldPhoto = true;
        }

        Advance(chapter);
        foreach (var g in team)
            View(g);
    }

    void Advance(int next)
    {
        act = next;
        sync = 0;
        link = new LinkPuzzle();
        if (next == 1 && !split)
        {
            split = true;
            team[1].w = 1;
        }
        if(next==1)
        {
            var visitor=team[1];
            visitor.pass=visitor.automated;
            land[1].entryBarrier.gameObject.SetActive(!visitor.pass);
            if(visitor.automated)Platform(visitor,0);
            else
            {
                visitor.Warp(Plaza+V.right);
                visitor.yaw=0;
                visitor.pitch=12;
                visitor.body.rotation=Quaternion.Euler(0,180,0);
            }
        }

        foreach (var g in team)
        {
            g.phone = g.album = g.map = false;
            g.toast = 0;
            g.reply = 0;
            g.near = -1;
        }

        if (next == 6)
            land[0].lit = land[1].lit = 0;
        if (next == 2)
            land[0].angle = land[1].angle = 0;
        if (!checking && next > furthest)
        {
            furthest = next;
            PlayerPrefs.SetInt(SaveKey, furthest);
            PlayerPrefs.Save();
        }

        LogChapter(next);
        ShowPage();
        RefreshSignals();
    }

    void ShowPage()
    {
        reading = true;
        PrepareDialogue();
        pageReady = 0;
        flash = 0;
        linger = 0;
        if (act > 0)
            sound.PlayOneShot(chime, .67f);
    }

    void Acknowledge(int i)
    {
        if (!reading || (pageReady & (1 << i)) != 0)
            return;
        pageReady |= 1 << i;
        if (pageReady != 3)
            return;
        pageReady = 0;
        if (++lineIndex < dialogue.Length)
        {
            StoryView();
            return;
        }
        if (ending > 0 && lastPage + 1 < closing.Length)
        {
            lastPage++;
            PrepareDialogue();
            return;
        }

        reading = false;
        StoryView();
        if (act == 6 && oldPhoto && ending == 0)
            foreach (var g in team)
                g.album = true;
    }

    bool AtObjective(Guest g) => g.ride == target[act];
    string Reply(Guest g)
    {
        switch (g.reply)
        {
            case 0:
                if (AtObjective(g)) return LinkPuzzle.Clue(act, g.i);
                string place=names[Nearest(g)];
                return g.i==0 ? "我到"+place+"这儿了。你在哪儿？" : "我就在"+place+"边上，你看得见我吗？";
            case 1:
                return g.i==0 ? "你先别走，我过来" : "走慢点儿，等等我";
            default:
                return g.i==0 ? "我好了。听你的" : "那我数三下，咱俩一起";
        }
    }

    void PostReply(Guest g)
    {
        Send(g.i, Reply(g));
        if (act == 1 && AtObjective(g) && g.reply == 0)
        {
            link.Relay(g.i);
            if (link.Exchanged)
                foreach (var p in team)
                    p.Say("收到检票线索了，按对方发来的图案选轨。", 3);
        }

        historyOffset[g.i] = 0;
    }

    void RefreshSignals()
    {
        for (int i = 0; i < 2; i++)
        {
            int count = act == 4 ? link.OpenCount(i) : 2;
            var g = team[i];
            signals[i].Apply(count, act == 3, link.Charged, i == 0 ? -1 : 1, act == 4 && g.ride == 5 && g.shot > 0, act == 7 ? link.Knocks : -1);
        }
    }

    void Chase(Guest g, float dt, bool help)
    {
        var buddy = team[1 - g.i];
        bool partner = buddy.ride == 5;
        if (act == 4 && partner && help)
        {
            if (link.Illuminate(buddy.i, buddy.At.z))
            {
                sound.PlayOneShot(chime);
                buddy.Say("灯亮了，快过门！", 1.5f);
                RefreshSignals();
            }
        }

        PlayerActions.Chase(g, buddy, land[g.w].ghost, help, dt);
    }

    void ConfirmRide(Guest g)
    {
        int r = g.ride;
        if (r == 1)
        {
            g.ready = true;
            return;
        }

        if (r == 7 && act == 7)
        {
            if (link.Tap(g.i))
                sound.PlayOneShot(g.i==0 ? keyTap : knock);
            else if (!link.Answered)
                g.Say("先听听门另一边。", 1.3f);
            return;
        }

        if (r == 3 && g.ready)
        {
            if (g.lockIn)
                return;
            bool can = act != 2 || g.i == 1 || team[1].lockIn;
            if (!can)
            {
                g.Say("先等 B 把下层平台停好。", 1.45f);
                return;
            }

            float h = land[g.w].lift;
            g.lockIn = act == 2 ? LinkPuzzle.CanBrake(g.i, h, team[1].lockIn) : Mathf.Abs(h - 8) < 1;
            g.Say(g.lockIn ? "检修口已对齐。" : "差一点，等下一趟。", 1.33f);
            if (g.lockIn)
                sound.PlayOneShot(chime);
            return;
        }

        if (r != 0 && r != 2 && r != 3 && r != 6)
            return;
        if(r==2 && g.localBoarding && !land[g.w].Docked)
        {
            g.Say("等车厢回站，再确认上车。",1.6f);
            return;
        }
        var buddy = team[1 - g.i];
        if ((r==0 || r==6) && g.w==buddy.w && buddy.ride == r && buddy.ready && buddy.pick == g.pick)
        {
            g.Say("座位有人了，换一个编号。");
            return;
        }

        if(r==2 && land[g.w].Complete)land[g.w].trip=0;
        g.ready = true;
        if (!AtObjective(g))
            return;
        if (r == 2 && (!link.Exchanged || !link.RouteFits(g.i, g.pick)))
            g.Say(!link.Exchanged ? "自由乘坐。回站后用 QQ 互发检票线索。" : "轨道接错了。再次确认回站重选。", 3);
        else if (r == 6 && g.pick != LinkPuzzle.Cabin)
            g.Say("这扇窗没有刻痕。再次确认回站重选。", 3);
        else if (r == 0 && g.pick != (act == 0 ? g.i : 1 - g.i))
            g.Say(act==Last ? "这回要换座。下马去找她刚才坐的那匹。" : "马号不对。下马看看票根上的号码。", 3);
    }

    void ReturnToPlatform(Guest g)
    {
        g.ready = g.first = g.lockIn = false;
        Platform(g,g.ride);
        g.elapsed=0;
        sync = 0;
    }

    void UpdateChoice(Guest g, bool swap, bool confirm)
    {
        int r = g.ride;
        if (swap)
        {
            if (r == 1)
            {
                g.style = (g.style + 1) % 3;
                g.ready = false;
                photoTimer = -1;
            }
            else if (!g.ready && (r == 0 || r == 6 || r == 2))
                g.pick = (g.pick + 1) % (r == 6 ? CabinCount : r == 0 ? PonyCount : 3);
            else if (g.ready && r!=2)
                g.first = !g.first;
        }

        if (!confirm)
            return;
        if(r==SwingId){Leave(g);return;}
        if(r==2 && g.ready && !land[g.w].Docked){g.Say("停稳后可重新选线。");return;}
        if(g.localBoarding && g.ready && r==0){Leave(g);return;}
        if (g.ready && (r == 0 || r == 2 || r == 6))
            ReturnToPlatform(g);
        else
            ConfirmRide(g);
    }
}
