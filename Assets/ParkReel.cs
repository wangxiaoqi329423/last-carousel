using UnityEngine;
using Starfall;
using System.Collections;
using System.IO;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

public partial class Park
{
    IEnumerator ParkReel()
    {
        var festival = land[1].origin;
        var spindle = festival.GetComponentsInChildren<Transform>();
        Transform swing = System.Array.Find(spindle, t => t.name == "Canopy spindle");
        Transform vessel = System.Array.Find(spindle, t => t.name == "Pendulum");
        if (!swing || !vessel)
        {
            Expect(false, "missing park animation");
            yield break;
        }

        V swingCenter = swing.position, shipCenter = vessel.position;
        var cam = team[0].cam;
        var rect = cam.rect;
        var original = RenderTexture.active;
        var rt = RenderTexture.GetTemporary(960, 540, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 2);
        var frame = new Texture2D(960, 540, TextureFormat.RGB24, false);
        var folder = Path.Combine(albumPath, "Reel");
        Directory.CreateDirectory(folder);
        cam.rect = new Rect(0, 0, 1, 1);
        cam.targetTexture = rt;
        for (int f = 0; f < 288; f++)
        {
            float time = f / 24f;
            views.AnimateScenery(time);
            land[1].flying.Step(1f/24,f<192);
            V target, position;
            if (f < 96)
            {
                V origin = Offset(f < 48 ? 0 : 1);
                target = origin + P(0, -7, 4.23f);
                position = origin + P(-3.1f + time * 1.22f, -27 + time * .75f, 2.23f);
                cam.fieldOfView = 48;
            }
            else if (f < 192)
            {
                target = swingCenter + V.up * 7.4f;
                position = swingCenter + P(.15f + (time - 4) * .81f, -23.3f, 3.38f);
                cam.fieldOfView = 44;
            }
            else
            {
                target = shipCenter - V.up * 8.8f;
                position = Offset(1) + ShipShift + P(18.15f + (time - 8) * 1.05f, 22.45f, 6.4f);
                cam.fieldOfView = 52;
            }

            cam.transform.position = position;
            cam.transform.LookAt(target);
            cam.Render();
            RenderTexture.active = rt;
            frame.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            frame.Apply();
            File.WriteAllBytes(Path.Combine(folder, f.ToString("000") + ".jpg"), frame.EncodeToJPG(92));
            RenderTexture.active = original;
            if (f % 8 == 0)
                yield return null;
        }

        land[1].flying.Step(5,false);
        Expect((swing.position - swingCenter).sqrMagnitude < .001f && (vessel.position - shipCenter).sqrMagnitude < .001f, "pivot drift");
        cam.targetTexture = null;
        cam.fieldOfView = 52;
        cam.rect = rect;
        RenderTexture.ReleaseTemporary(rt);
        Destroy(frame);
        views.AnimateScenery(clock);
        View(team[0]);
        Debug.Log("ART_REEL_OK");
    }
}
