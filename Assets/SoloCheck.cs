using UnityEngine;
using System.Collections;
using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;

public partial class Park
{
    IEnumerator CaptureScreen(string filename)
    {
        if(SkipCaptures)yield break;
        yield return null;
        yield return new WaitForEndOfFrame();
        var screen = ScreenCapture.CaptureScreenshotAsTexture();
        if (!screen)
            yield break;
        // Minimized players may return a black frame. Keep the last valid capture.
        var png=screen.EncodeToPNG();
        if(png.Length>screen.width*screen.height/30)
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(albumPath, filename + ".png"), png);
        else Debug.Log("Skipped empty frame "+filename);
        Destroy(screen);
    }

    void ReadSoloChapter(int who)
    {
        int remaining=dialogue.Length-lineIndex;
        while(remaining-->0) ReadPage(who);
    }

    IEnumerator CheckSolo(int who)
    {
        ending = 0;
        oldPhoto = split = testHold = false;
        frame = 0;
        foreach (var g in team)
        {
            Leave(g);
            g.w = 0;
            g.Warp(Spawn(g.i));
        }

        SelectMode(who);
        BeginRun(0);
        var player = team[who];
        var bot = team[1 - who];
        Expect(player.cam.enabled && player.cam.rect.width == 1 && !bot.cam.enabled && player.InputIndex == 0 && bot.automated, "solo controls");
        const float dt = 1f / 30;
        for (int ch = 0; ch <= Last; ch++)
        {
            Expect(reading && act == ch, "solo card " + ch);
            ReadSoloChapter(who);
            Expect(!reading, "solo read");
            player.album = false;
            int ride = target[ch];
            int corner = 0;
            if (ch == 0)
            {
                yield return CaptureScreen("solo-spawn-" + who);
                player.stick = Vector2.up;
                for (int step = 0; step < 115; step++)
                {
                    PlayerActions.Walk(player, 0, clock, dt);
                    TickPartner(dt);
                }

                Expect(Nearest(player) == 0 && Flat(player.At - Door(0)) < 2.26f, "walk to carousel");
            }
            else
                player.Warp(Door(ride));
            Enter(player, ride);
            TickPartner(dt);
            if (ch == 0)
            {
                player.pick = 1 - who;
                UpdateChoice(player, false, true);
                TickPartner(dt);
                Expect(player.pick != bot.pick, "solo duplicate seats");
                UpdateChoice(player, false, true);
                TickPartner(dt);
                Expect(!bot.ready, "solo retry");
            }

            if (ch == 1)
            {
                View(player);
                yield return CaptureScreen("solo-station-" + who);
                Expect(link.HasSent(bot.i) && !link.Exchanged, "solo bypassed QQ");
                player.phone=true;
                PostReply(player);
                yield return CaptureScreen("qq-solo-"+who);
                player.phone=false;
            }

            if (ch == 5)
            {
                frame = 1;
                player.style = who == 0 ? 2 : 1;
            }

            int choice = ch == 0 ? who : ch == Last ? 1 - who : ch == 1 ? who + 1 : ch == 6 ? LinkPuzzle.Cabin : 0;
            for (int j = 0; j < 10 && player.pick != choice; j++)
                UpdateChoice(player, true, false);
            if (ride <= 3 || ride == 6)
                UpdateChoice(player, false, true);
            Physics.SyncTransforms();
            for (int n = 0; n < 1600 && !reading; n++)
            {
                clock += dt;
                if (ch == 2 && !player.lockIn && LinkPuzzle.CanBrake(who, land[player.w].lift, team[1].lockIn))
                    UpdateChoice(player, false, true);
                if (ch == 3)
                    ParkPartner(player, dt);
                if (ch == 4)
                {
                    SteerCorridor(player, ref corner, dt);
                    Chase(player, dt, link.Waiting(bot.i, bot.At.z));
                }

                if (ch == 7)
                {
                    if (!link.Answered && who == (link.Knocks < 2 ? 1 : 0) && n % 9 == 0)
                        UpdateChoice(player, false, true);
                    testHold = link.Answered;
                }

                TickPartner(dt);
                TickRides(dt);
                Progress(dt);
                RefreshSignals();
                foreach (var g in team)
                    View(g);
                if (ch == 4)
                    Physics.SyncTransforms();
            }

            if (!reading)
            {
                Expect(false, "SOLO_STUCK " + who + " chapter " + ch + " position " + player.At + " " + bot.At + " gate " + link.OpenCount(who) + " " + link.OpenCount(bot.i) + " ready " + player.ready + " " + bot.ready);
                yield break;
            }

            Debug.Log("SOLO_STEP " + who + " " + ch);
            yield return null;
        }

        for (int j = 0; j < closing.Length; j++)
            ReadSoloChapter(who);
        Expect(!reading && ending > 0, "solo ending");
        testHold = false;
        ending = 0;
        BeginRun(6);
        ReadSoloChapter(who);
        Expect(player.album && team[1].w == 1 && !reading, "solo resume");
    }
}
