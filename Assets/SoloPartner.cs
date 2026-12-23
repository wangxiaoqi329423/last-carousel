using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;
using V = UnityEngine.Vector3;

public partial class Park
{
    // Partner decisions feed the same ride, collision and puzzle rules as player two.
    int nextCorner;
    float knockDelay, lightCooldown;
    static readonly V[] corridor =
    {
        P(2.1f, 60.6f),
        P(2.1f, 63.1f),
        P(-2.1f, 64.25f),
        P(-2.1f, 68.1f),
        P(2.1f, 69.3f),
        P(2.1f, 73),
        P(0, 76.6f)
    };
    void TickPartner(float dt)
    {
        var player = team[soloIndex];
        var bot = team[1 - soloIndex];
        bot.album = bot.phone = bot.map = false;
        int ride = player.ride;
        if (bot.ride != ride)
            Leave(bot);
        if (ride < 0 || ride > 7 && (ride!=SwingId || split))
        {
            if (!split)
                FollowFriend(player, bot, dt);
            return;
        }

        if (bot.ride < 0)
        {
            bot.Warp(Door(ride) + V.right * (bot.i == 0 ? -.7f : .7f));
            companion.Reset();
            if(bot.w==1 && Admission(ride))bot.pass=true;
            if(ride==2)bot.car=player.car;
            Enter(bot, ride);
            nextCorner = 0;
            knockDelay = .65f;
            lightCooldown = 0;
            if (AtObjective(bot) && (act == 1 && !link.HasSent(bot.i) || act == 2 || act == 5 || act == 6))
                PostReply(bot);
        }

        bool objective = AtObjective(bot);
        switch (ride)
        {
            case SwingId:
                break;
            case 1:
                bot.style = objective ? (bot.i == 0 ? 2 : 1) : (player.style + 1) % 3;
                bot.ready = player.ready;
                break;
            case 4:
                ParkPartner(bot, dt);
                break;
            case 5:
                if (split)
                    RunCorridor(bot, player, dt);
                else
                    FollowFriend(player, bot, dt);
                break;
            case 7:
                if (objective && !link.Answered && bot.i == (link.Knocks < 2 ? 1 : 0))
                {
                    knockDelay -= dt;
                    if (knockDelay <= 0)
                    {
                        ConfirmRide(bot);
                        knockDelay = .65f;
                    }
                }

                break;
            default:
                if (!player.ready)
                {
                    if (bot.ready)
                        ReturnToPlatform(bot);
                    return;
                }

                if (!bot.ready)
                {
                    int count = ride == 0 ? PonyCount : ride == 6 ? CabinCount : 3;
                    bot.pick = (player.pick + 1) % count;
                    if (objective)
                    {
                        if (ride == 0)
                            bot.pick = act == Last ? 1 - bot.i : bot.i;
                        if (ride == 2)
                            bot.pick = bot.i + 1;
                        if (ride == 6)
                            bot.pick = LinkPuzzle.Cabin;
                    }

                    if (!split && player.pick == bot.pick)
                        bot.pick = (player.pick + 1) % count;
                    ConfirmRide(bot);
                }

                if (ride == 3 && objective && !bot.lockIn && LinkPuzzle.CanBrake(bot.i, land[bot.w].lift, team[1].lockIn))
                    ConfirmRide(bot);
                break;
        }
    }

    readonly CompanionPath companion = new CompanionPath();
    void FollowFriend(Guest player, Guest bot, float dt) => companion.Follow(player, bot, clock, dt);
    void ParkPartner(Guest bot, float dt)
    {
        V d = sites[4] + P(bot.i == 0 ? -3 : 3, 1) - Bug(bot).localPosition;
        bot.stick = Vector2.ClampMagnitude(new Vector2(d.x, d.z) * .55f, 1);
        Drive(bot, dt);
    }

    void SteerCorridor(Guest g, ref int corner, float dt)
    {
        if (g.At.z < 59)
            corner = 0;
        V d = corridor[corner] - g.At;
        d.y = 0;
        if (d.magnitude < .22f && corner < corridor.Length - 1)
            corner++;
        g.stick = Vector2.ClampMagnitude(new Vector2(d.x, d.z) * 4f, 1);
        PlayerActions.Walk(g, 0, clock, dt);
    }

    void RunCorridor(Guest bot, Guest player, float dt)
    {
        SteerCorridor(bot, ref nextCorner, dt);
        // Wait for the player's switch at each gate. Never unlock our own gate.
        if (act == 4 && link.Waiting(bot.i, bot.At.z))
            bot.shot = .3f;
        lightCooldown -= dt;
        bool help = act == 4 && (link.Waiting(player.i, player.At.z) || lightCooldown <= 0 && player.elapsed > 1.2f);
        if (help)
            lightCooldown = 4.5f;
        Chase(bot, dt, help);
    }
}
