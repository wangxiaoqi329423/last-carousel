using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    public static class PlayerView
    {
        public static void Update(Guest g, RideRig l, Transform buggy)
        {
            var cam = g.cam.transform;
            V at = g.cc.transform.position;
            Transform chair = null;
            int r = g.ride;
            if (g.beforeCoasterFov>0 && !(g.ready && r==2))
            {
                g.cam.fieldOfView=g.beforeCoasterFov;
                g.beforeCoasterFov=0;
            }
            if (g.ready)
            {
                if (r == 0)
                    chair = l.ponies[g.pick];
                if (r == 2)
                    chair = l.cars[g.car];
                if (r == SwingId)chair=l.flying.seats[g.pick];
                if (r == 3)
                    chair = l.tower;
                if (r == 6)
                    chair = l.cabins[g.pick];
            }

            if (r == 4)
                chair = buggy;
            if (chair)
            {
                V seat = chair.TransformPoint(SeatOffset(r, g.i));
                g.cc.enabled = false;
                g.cc.transform.position = seat;
                g.body.rotation = chair.rotation;
                g.body.localPosition = V.zero;
                V focus = seat + chair.up * 1.05f;
                if(r==2)g.first=false;
                if (g.first)
                {
                    g.body.gameObject.SetActive(true);
                    SetVisibility(g, false);
                    V eye = seat + chair.up * 1.515f - chair.forward * .075f;
                    if (r == 0)
                        eye -= chair.forward * .39f;
                    cam.SetPositionAndRotation(eye, Quaternion.LookRotation(-chair.forward,chair.up));
                    return;
                }

                g.body.gameObject.SetActive(true);
                SetVisibility(g, true);
                V pos;
                if (r == 0)
                {
                    V radial = V.ProjectOnPlane(seat - l.carousel.position, V.up).normalized;
                    pos = focus + radial * 3.46f + V.up * .75f - chair.forward * 1.38f;
                    focus -= chair.forward * .28f;
                }
                else if (r == 4)
                {
                    focus = l.center + sites[4];
                    pos = focus + P(0, -7.12f, 4.35f);
                }
                else if (r == 2)
                {
                    if(g.beforeCoasterFov==0)g.beforeCoasterFov=g.cam.fieldOfView;
                    g.cam.fieldOfView=SmoothStep(59,65,InverseLerp(3,18,CoasterCourse.Sample(l.metres).speed));
                    CoasterView.Follow(cam,l,g.car,seat);
                    return;
                }
                else if(r==SwingId)
                {
                    var radial=V.ProjectOnPlane(seat-l.flying.hub.position,V.up).normalized;
                    focus=chair.position+chair.up*.51f-chair.forward*.13f;
                    pos=focus+radial*2.73f+chair.forward*1.96f+V.up*.92f;
                    focus-=chair.forward*.48f;
                }
                else
                {
                    pos = focus + P(.87f, -3.85f, r == 6 ? .18f : .86f);
                    if (r == 6)
                        focus.y -= .15f;
                }

                cam.position = pos;
                cam.LookAt(focus, V.up);
                return;
            }

            Orbit(g, at, Time.deltaTime);
        }

        static void SetVisibility(Guest g, bool visible)
        {
            int layer = 1 << (12 + g.i);
            g.cam.cullingMask = visible ? g.cam.cullingMask | layer : g.cam.cullingMask & ~layer;
        }

        static readonly RaycastHit[] hits = new RaycastHit[32];
        public static void Orbit(Guest g, V feet, float dt)
        {
            V pivot = feet + V.up * 1.31f;
            var rotation = Quaternion.Euler(g.pitch, g.yaw, 0);
            V back = rotation * V.back;
            float reach = g.ride == 5 ? 2.85f : g.orbitRadius;
            int count = Physics.SphereCastNonAlloc(pivot, .18f, back, hits, reach, ~0, QueryTriggerInteraction.Ignore);
            for (int j = 0; j < count; j++)
            {
                var hit = hits[j];
                if (hit.collider is CharacterController)
                    continue;
                reach = Min(reach, Max(.16f, hit.distance - .04f));
            }

            // Retract immediately on contact. Recover smoothly without changing gaze.
            g.cameraDistance = Min(reach, MoveTowards(g.cameraDistance, reach, Max(dt, 0) * 5));
            g.cam.transform.SetPositionAndRotation(pivot + back * g.cameraDistance, rotation);
            // Only hide the local model for this camera. A split-screen
            // partner must keep seeing us even when we back into a wall.
            g.body.gameObject.SetActive(true);
            SetVisibility(g, g.cameraDistance > .46f);
        }
    }
}
