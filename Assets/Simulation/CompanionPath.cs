using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Starfall
{
    // Remember the path walked by the human. Stay beside them on clear paths
    // and steer to the furthest reachable sample when an obstacle intervenes.
    public sealed class CompanionPath
    {
        readonly V[] samples = new V[128];
        readonly RaycastHit[] hits = new RaycastHit[24];
        int head, count;
        V heading;
        float side, blocked;
        public void Reset()
        {
            count = 0;
            blocked = 0;
        }

        bool Clear(V from, V to)
        {
            V d = to - from;
            if (d.sqrMagnitude < .002f)
                return true;
            int n = Physics.SphereCastNonAlloc(from + V.up * .6f, .33f, d.normalized, hits, d.magnitude, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (!(hits[i].collider is CharacterController))
                    return false;
            return true;
        }

        public void Follow(Guest leader, Guest bot, float time, float dt)
        {
            var at = leader.cc.transform.position;
            var foot = bot.cc.transform.position;
            at.y = foot.y;
            if (count == 0 || (samples[head] - at).sqrMagnitude > 16)
            {
                heading = -leader.body.forward;
                samples[head] = at;
                count = 1;
                side = bot.i == 0 ? -1 : 1;
            }

            if ((samples[head] - at).sqrMagnitude > .32f * .32f)
            {
                head = (head + 1) % samples.Length;
                samples[head] = at;
                count = Min(count + 1, samples.Length);
            }

            V velocity = leader.locomotion;
            if (velocity.sqrMagnitude > .09f)
            {
                var facing = velocity.normalized;
                if (V.Dot(heading, facing) < -.4f)
                {
                    side = -side;
                    heading = facing;
                }

                heading = V.Slerp(heading, facing, 1 - Exp(-dt * 6));
            }

            V shoulder = V.Cross(V.up, heading).normalized;
            V target = at + shoulder * side * 1.06f - heading * .47f;
            bool open = leader.ride < 0 && Clear(at, target) && Clear(foot, target);
            if (!open)
            {
                target = foot;
                for (int n = 0; n < count; n++)
                {
                    V p = samples[(head - n + samples.Length) % samples.Length];
                    if ((p - at).sqrMagnitude < 1.22f)
                        continue;
                    if (Clear(foot, p))
                    {
                        target = p;
                        break;
                    }
                }

                if (target == foot && Clear(foot, at))
                    target = V.MoveTowards(at, foot, 1.17f);
            }

            V separation = foot - at;
            V aim = target - foot;
            aim.y = 0;
            float distance = aim.magnitude;
            V move = aim.normalized * Min(PlayerActions.FollowSpeed, Max(0, distance - .05f) * 4.6f);
            if (open && distance < 1.6f)
                move += velocity * .83f;
            if (separation.sqrMagnitude < .79f)
                move += separation.normalized * 4.6f * (.91f - separation.magnitude);
            bot.stick = Vector2.ClampMagnitude(new Vector2(move.x, move.z) / PlayerActions.FollowSpeed, 1);
            bot.yaw = 0;
            PlayerActions.Walk(bot, 0, time, dt);
            blocked = separation.sqrMagnitude > 36 && (foot - bot.cc.transform.position).sqrMagnitude < dt * dt * .04f ? blocked + dt : 0;
            if (blocked > 2.2f && count > 6)
            {
                V safe = samples[(head + samples.Length - 5) % samples.Length];
                bot.Warp(safe - bot.Home - V.up * .12f);
                Reset();
            }
        }
    }
}
