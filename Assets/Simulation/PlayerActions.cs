using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    public static class PlayerActions
    {
        public const float SprintSpeed=4.40f, FollowSpeed=4.80f;

        public static void Walk(Guest g, float turn, float clock, float dt, bool previewRun = false)
        {
            g.yaw = Repeat(g.yaw + dt * turn, 360);
            V move = Quaternion.Euler(0, g.yaw, 0) * P(g.stick.x, g.stick.y);
            float pace = g.ride == 5 ? 4.65f : g.automated ? FollowSpeed : (previewRun || LocalInput.Jog(g.InputIndex)) ? SprintSpeed : 1.43f;
            g.locomotion = g.ride == 5 ? move * pace : V.MoveTowards(g.locomotion, move * pace, dt * (move.sqrMagnitude > .01f ? (pace>4 ? 14f : 12f) : 18f));
            g.cc.Move((g.locomotion - V.up * 6) * dt);
            if (g.locomotion.sqrMagnitude > .025f)
                g.body.rotation = Quaternion.RotateTowards(g.body.rotation, Quaternion.LookRotation(-g.locomotion), dt * 640);
            g.body.localPosition = V.zero;
            if (g.At.y < -2)
            {
                g.Warp(g.ride == 5 ? P(0, 58) : Spawn(g.i));
            }
        }

        public static void Chase(Guest g, Guest buddy, Transform hare, bool help, float dt)
        {
            if (help && buddy.ride == 5)
            {
                buddy.shot = 2.2f;
                g.Say("对面的走廊亮了！", 1);
            }

            g.shot -= dt;
            if (!g.lockIn && g.shot < 0)
                g.elapsed += dt;
            float z = 53 + g.elapsed * 2.48f;
            hare.localPosition = Corridor + P(g.At.x * .86f, z);
            hare.localEulerAngles = V.up * 180;
            if (g.At.z >= 76)
            {
                g.lockIn = true;
                g.Say("出口已亮  ·  按确认帮同伴开灯", .4f);
            }
            else if (z >= g.At.z - .55f)
            {
                g.elapsed = 0;
                g.Warp(P(0, 58));
                g.Say("被追上了，重回入口！");
            }
        }

        public static void Drive(Guest g, Transform car, Guest other, Transform otherCar, float dt)
        {
            var p = car.localPosition - sites[4];
            Vector2 drive=g.stick;
            if(g.first)
            {
                car.Rotate(0,g.stick.x*138*dt,0,Space.World);
                var heading=-car.forward;
                drive=new Vector2(heading.x,heading.z)*g.stick.y;
            }
            g.speed = Vector2.Lerp(g.speed,drive*5.5f,dt*4);
            p += P(g.speed.x, g.speed.y) * dt;
            if (otherCar && other.ride == 4)
            {
                var center=otherCar.localPosition-sites[4];
                var diff=p-center;
                const float diameter=2.095f;
                if(diff.sqrMagnitude<diameter*diameter)
                {
                    var normal=diff.sqrMagnitude<.00001f ? (g.i==0?V.left:V.right) : diff.normalized;
                    var axis=new Vector2(normal.x,normal.z);
                    float closing=Vector2.Dot(other.speed-g.speed,axis);
                    if(closing>0)
                    {
                        g.speed+=axis*(.85f*closing);
                        other.speed-=axis*(.85f*closing);
                    }
                    p=center+diameter*normal;
                    var clipped=P(Clamp(p.x,-DriveX,DriveX), Clamp(p.z,-DriveZ,DriveZ));
                    otherCar.localPosition+=clipped-p;
                    other.lockIn=(otherCar.localPosition-sites[4]-P(other.i==0 ? -3 : 3,1)).sqrMagnitude < .95f*.95f;
                    p=clipped;
                }
            }

            if (Abs(p.x) > DriveX)
                g.speed.x *= -.86f;
            if (Abs(p.z) > DriveZ)
                g.speed.y *= -.86f;
            car.localPosition = sites[4] + P(Clamp(p.x, -DriveX, DriveX), Clamp(p.z, -DriveZ, DriveZ));
            if (!g.first && g.speed.magnitude > .4f)
                car.rotation = Quaternion.Slerp(car.rotation, Quaternion.LookRotation(-P(g.speed.x, g.speed.y)), dt * 10);
            g.lockIn = (car.localPosition - sites[4] - P(g.i == 0 ? -3 : 3, 1)).sqrMagnitude < .95f * .95f;
        }

        public static bool Mini(Guest g, bool pressed, float clock, float dt)
        {
            if (g.shot > 0)
            {
                g.shot -= dt;
                return false;
            }

            g.ball += g.stick * dt * 1.3f;
            g.ball.x = Clamp(g.ball.x, -1, 1);
            g.ball.y = Clamp(g.ball.y, -1, 1);
            if (!pressed)
                return false;
            Vector2 aim = Goal(g, clock);
            bool hit = Vector2.Distance(g.ball, aim) < (g.ride == 9 ? .27f : .22f);
            g.tries++;
            g.shot = .58f;
            if (hit)
            {
                g.points++;
                g.score++;
            }

            g.Say(hit ? new[] { "抓到了兔子！", "套中瓶子！", "空心入篮！" }[g.ride - 9] : "差一点，再试一次", .64f);
            return hit;
        }

        public static Vector2 Goal(Guest g, float clock) => g.ride == 9 ? new Vector2(.65f * Sin(1 + g.tries * 4), .56f * Cos(g.tries * 2)) : g.ride == 10 ? new Vector2(.64f * Sin(clock * 1.7f), .28f) : new Vector2(.58f * Cos(clock * 2), .54f);
    }
}
