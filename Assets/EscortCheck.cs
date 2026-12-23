using System.Collections;
using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

public partial class Park
{
    IEnumerator ReviewEscort()
    {
        var leader = team[0];
        var buddy = team[1];
        var path = new CompanionPath();
        SelectMode(0);
        foreach (var g in team)
        {
            g.Warp(Spawn(g.i));
            g.body.rotation = Quaternion.Euler(0, 180, 0);
            g.yaw = 0;
        }

        Physics.SyncTransforms();
        float gap = 0, maxStep = 0;
        foreach (var stop in new[]
        {
            P(-1, -20.5f),
            P(4.8f, -20.5f),
            P(4.8f, -23),
            P(-1, -23)
        }

        )
        {
            const float dt = 1f / 48;
            for (int f = 0; f < 250; f++)
            {
                V d = stop - leader.At;
                d.y = 0;
                if (d.magnitude < .21f)
                    break;
                leader.stick = new Vector2(d.x, d.z).normalized;
                var last = buddy.At;
                PlayerActions.Walk(leader, 0, f * dt, dt);
                path.Follow(leader, buddy, f * dt, dt);
                maxStep = Mathf.Max(maxStep, (buddy.At - last).magnitude);
                gap = Mathf.Max(gap, (leader.At - buddy.At).magnitude);
                foreach (var g in team)
                {
                    var rig = g.body.GetComponentInChildren<StudentRig>();
                    rig.LookToward(team[1 - g.i].cc.transform.position, true, dt);
                    rig.Pose(dt, false, false);
                }

                if (f == 92 && stop.x < 0 && stop.z > -20)
                {
                    yield return null;
                    View(leader);
                    RenderReview("together", leader.cam.transform.position, leader.cam.transform.position + leader.cam.transform.forward, 52);
                }
            }

            Expect(Flat(stop - leader.At) < .27f, "escort route blocked");
        }

        Expect(gap < 3.3f && maxStep < .23f, "escort jump or separation");
        Debug.Log("ART_ESCORT gap " + gap + " max step " + maxStep);
        SelectMode(2);
        leader.Warp(P(0, North-.77f));
        leader.yaw = 180;
        leader.pitch = 0;
        Physics.SyncTransforms();
        View(leader);
        Expect(leader.cameraDistance < .6f && leader.body.gameObject.activeSelf && (buddy.cam.cullingMask & (1 << 12)) != 0, "wall visibility");
        foreach (var g in team)
        {
            g.yaw = 0;
            g.pitch = 12;
            g.cameraDistance = 3.5f;
            g.body.rotation = Quaternion.Euler(0, 180, 0);
            g.Warp(Spawn(g.i));
            View(g);
        }
    }
}
