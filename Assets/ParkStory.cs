using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;
using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Park
{
    float StageDuration => act==1 ? CoasterCourse.Duration : Duration(act);
    bool Riding(int id,int world)
    {
        foreach(var g in team)
            if(g.ride==id && g.ready && (g.w==world || g.w==1 && id!=2 && id!=0 && id!=SwingId))
                return true;
        return false;
    }
    void TickRides(float dt)
    {
        var gate=land[1].entryBarrier;
        if(gate && gate.gameObject.activeSelf==team[1].pass)gate.gameObject.SetActive(!team[1].pass);
        views.AnimateScenery(clock);
        for (int j = 0; j < land[1].visitors.Length; j++)
        {
            var bunny = land[1].visitors[j];
            float t = clock * .64f + j * 2.1f;
            bunny.localPosition = P(-12 + j * 4.6f + 1.6f * Sin(t), 11.12f + .6f * Cos(t), .062f * Abs(Sin(t * 5)));
            bunny.rotation = act >= 3 ? Quaternion.LookRotation(bunny.position - team[1].cc.transform.position) : Quaternion.Euler(0, -70 * Cos(t), 0);
        }

        for (int i = 1; i >= 0; i--)
        {
            var l = land[i];
            bool turn = Riding(0, i), roll = Riding(2, i), rise = Riding(3, i), circle = Riding(6, i);
            // Give the second guest time to mount the neighbouring pony.
            if(turn && team[0].w==team[1].w)
            {
                var lead=team[0].ride==0 && team[0].ready ? team[0] : team[1];
                var friend=team[1-lead.i];
                if(lead.localBoarding && lead.elapsed<3.5f && friend.ride!=0 &&
                    Flat(friend.At-sites[0])<16)turn=false;
            }
            // Keep the car level while a second player on this platform is
            // choosing a route. Guests in the other era use their own train.
            if(roll && l.Docked && team[0].w==team[1].w &&
                team[0].ride==2 && team[1].ride==2 && team[0].ready!=team[1].ready)
                roll=false;
            bool fly=Riding(SwingId,i);
            if(fly && team[0].w==team[1].w)
            {
                var lead=team[0].ride==SwingId?team[0]:team[1];
                var friend=team[1-lead.i];
                if(lead.elapsed<2.6f && friend.ride!=SwingId && Flat(friend.At-Door(SwingId))<8)fly=false;
            }
            l.flying.Step(dt,fly);
            bool locked=false;
            foreach(var guest in team)
                if(guest.w==i && guest.ride==3 && guest.lockIn)locked=true;
            bool driverA=team[0].ride==4 && team[0].w==i;
            bool driverB=team[1].ride==4 && team[1].w==i;
            l.buggy.gameObject.SetActive(driverA || !driverB);
            l.buggy2.gameObject.SetActive(driverB || !driverA);
            l.Tick(dt, turn, roll, rise, circle, locked, LinkPuzzle.Level(i), act == 2);
        }
    }

    void Progress(float dt)
    {
        var a = team[0];
        var b = team[1];
        if (reading || ending > 0)
            return;
        if (act == 3)
        {
            bool previous = link.Charged;
            link.Power(a.ride == 4 && a.lockIn && a.speed.sqrMagnitude < .45f, dt);
            if (!previous && link.Charged)
            {
                sound.PlayOneShot(chime);
                Send(1, "亮了亮了！你先别动，我把车倒进去");
            }
        }

        bool both = a.ready && b.ready;
        if (a.ride == 1 && b.ride == 1 && both)
        {
            if (a.phone || a.album || a.map || b.phone || b.album || b.map)
                return;
            if (photoTimer < 0)
                photoTimer = 3;
            photoTimer -= dt;
            if (photoTimer <= 0)
            {
                Shoot(false);
                photoTimer = -1;
                flash = .36f;
                a.ready = b.ready = false;
                if (act == 5 && LinkPuzzle.MatchesPrint(frame, a.style, b.style))
                {
                    Shoot(true);
                    oldPhoto = true;
                    Leave(a);
                    Leave(b);
                    Advance(6);
                    return;
                }

                if (act == 5)
                {
                    a.Say("相片已保存。相框或姿势没有对上，关掉相册再试。", 5);
                    b.Say("看两人取件条的提示，左边是 A，右边是 B。", 5);
                }

                a.album = b.album = true;
            }
        }

        Participant State(Guest g)
        {
            float height = g.ride == 6 ? land[g.w].cabins[g.pick].position.y : 0;
            bool holding = act == 7 && !g.phone && !g.album && !g.map && (g.automated ? link.Answered : (checking && testHold) || g.Hit(0, true));
            return new Participant(g.ride, g.pick, g.ready, g.lockIn && (g.ride != 4 || g.speed.sqrMagnitude < .45f), holding, height);
        }

        bool ok = Satisfied(act, State(a), State(b), link);
        float length = StageDuration;
        sync = !ok ? 0 : act==1 ? Min(land[a.w].trip,land[b.w].trip) : sync+dt;
        if (sync >= length && (act!=1 || land[a.w].Complete && land[b.w].Complete))
        {
            Leave(a);
            Leave(b);
            sync = 0;
            flash = .45f;
            if (act == 8)
            {
                ending = 1;
                score.Stop();
                lastPage = 0;
                ShowPage();
                return;
            }

            Advance(act + 1);
        }
    }

    void View(Guest g)
    {
        PlayerView.Update(g, land[g.w], Bug(g));
        if (!checking)
        {
            var rig = g.body.GetComponentInChildren<StudentRig>(true);
            if (!rig)
                return;
            var friend = team[1 - g.i];
            // Measure stride speed on the same time step as controller travel.
            float dt=Min(.05f,Time.deltaTime);
            rig.LookToward(friend.cc.transform.position, !split && g.ride < 0 && (friend.At - g.At).sqrMagnitude < 9, dt);
            rig.Pose(dt, !g.cc.enabled, g.ride == 0, g.ride==SwingId);
        }
    }

    void Shoot(bool young)
    {
        var pic = PhotoStudio.Capture(views, team, frame, young, frame == 3);
        if (young)
        {
            if (echo)
                Destroy(echo);
            echo = pic;
        }
        else
        {
            if (photo)
                Destroy(photo);
            photo = pic;
        }

        if(SkipCaptures)return;
        try
        {
            Directory.CreateDirectory(albumPath);
            File.WriteAllBytes(Path.Combine(albumPath, (young ? "Memory_" : "Photo_") + System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png"), pic.EncodeToPNG());
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning(ex.Message);
            foreach (var g in team)
                g.Say("保存失败，仍可在本局回看");
        }

        sound.PlayOneShot(note);
    }
}
