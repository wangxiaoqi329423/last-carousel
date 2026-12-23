using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    public static class PhotoStudio
    {
        public static Color32 RGB(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
        // Dedicated photo camera: the frame and both players' poses become a real PNG.
        public static Texture2D Capture(ModelPresenter views, Guest[] team, int frame, bool young, bool souvenir = false)
        {
            var stage = Obj("Photo set", P(460, 0));
            var lens = Obj("Lens", P(0, -4, 1.37f), stage).gameObject.AddComponent<Camera>();
            lens.enabled = false;
            lens.clearFlags = CameraClearFlags.SolidColor;
            Color32 bg = young ? RGB(0xc79471) : RGB(new[] { 0x4d9ba6, 0xdf737f, 0x635a93, 0x172e50 }[frame]);
            lens.backgroundColor = bg;
            lens.orthographic = true;
            lens.orthographicSize = .68f;
            lens.aspect = 1;
            for (int i = 0; i < 2; i++)
            {
                var g = team[i];
                int sign = i == 0 ? -1 : 1;
                // Pivot near the face so leaning does not push the head out of the frame.
                float tilt = sign * (g.style == 0 ? 0 : g.style == 1 ? 6 : -8);
                float center = (g.style == 1 ? .246f : .286f) * sign;
                float compensation = (young ? .97f : 1.26f) * Sin(tilt * Deg2Rad);
                var actor = Obj("Photo actor", P(center + compensation, 0, young ? .36f : 0), stage);
                actor.localRotation = Quaternion.Euler(0, sign * 10, tilt);
                if (young)
                    actor.localScale = V.one * .77f;
                views.AttachPlayer(actor, i, g.hat > 0 || young, true);
            }

            var rt = RenderTexture.GetTemporary(576, 576, 24);
            var prev = RenderTexture.active;
            lens.targetTexture = rt;
            lens.Render();
            RenderTexture.active = rt;
            var pic = new Texture2D(576, 576, TextureFormat.RGB24, false);
            pic.ReadPixels(new Rect(0, 0, 576, 576), 0, 0);
            RenderTexture.active = prev;
            lens.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            stage.gameObject.SetActive(false);
            Object.Destroy(stage.gameObject);
            var px = pic.GetPixels32();
            for (int y = 0; y < 576; y++)
                for (int x = 0; x < 576; x++)
                {
                    int n = y * 576 + x;
                    if (young)
                    {
                        float t = ((Color)px[n]).grayscale;
                        px[n] = new Color(t * 1.12f, t * .92f, t * .72f);
                    }

                    if (x < 16 || x >= 560 || y < 55 || y >= 560)
                        px[n] = RGB(0xfff0cd);
                    if (!young && !souvenir && y > 16 && y < 37 && x >= 42 && x < 537 && x % 44 < 16)
                        px[n] = bg;
                    if (x > 24 && x < 552 && y > 63 && y < 550 && ((x == 25 || x == 550) || (y == 64 || y == 548)))
                        px[n] = RGB(0xfff0cd);
                }

            if (young)
            {
                var ink = RGB(0x723f2c);
                for (int i = 0; i < 4; i++)
                    PrintStar(px, 123 + 51 * i, 28, 20, ink, false);
                for (int i = 0; i < 2; i++)
                    PrintStar(px, 399 + 51 * i, 28, 20, ink, true);
                for (int j = -12; j <= 12; j++)
                    for (int k = -2; k <= 2; k++)
                    {
                        px[(28 + j) * 576 + 336 + k] = ink;
                        px[(28 + k) * 576 + 336 + j] = ink;
                    }
            }
            else if (souvenir)
            {
                for (int j = 0; j < 3; j++)
                    PrintStar(px, 233 + j * 55, 28, 20, RGB(0xbc7722), false);
                for (int k = 0; k < 4; k++)
                    PrintStar(px, k % 2 == 0 ? 31 : 545, k < 2 ? 64 : 544, 23, RGB(0xffde7e), false);
            }

            pic.SetPixels32(px);
            pic.Apply();
            return pic;
        }

        static void PrintStar(Color32[] pixels, int x, int y, int radius, Color32 ink, bool hollow)
        {
            for (int v = -radius; v <= radius; v++)
                for (int u = -radius; u <= radius; u++)
                {
                    float a = Mathf.Abs(Mathf.Repeat(Atan2(u, v) + PI / 5, 2 * PI / 5) - PI / 5);
                    float edge = radius / (Cos(a) + 1.37638f * Sin(a));
                    float r = Sqrt(u * u + v * v);
                    if (r <= edge && (!hollow || r >= edge * .64f))
                        pixels[(y + v) * 576 + x + u] = ink;
                }
        }
    }
}
