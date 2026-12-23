using UnityEngine;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Starfall
{
    public sealed partial class Scenery
    {
        const int walnut = 0x503141, brass = 0xbb844d, cherry = 0x88283f, slate = 0x17172c;
        void ExitArch(V p)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                V col = p + V.right * 1.58f * i;
                Tile(col + V.up * 1.92f, new V(.37f, 3.84f, .63f), slate);
                foreach (float y in new[]
                {
                    .21f,
                    .52f,
                    2.8f,
                    3.31f,
                    3.77f
                }

                )
                {
                    Tile(col + V.up * y, new V(.55f, .127f, .783f), brass);
                    Tile(col + V.up * (y + .08f), new V(.48f, .046f, .71f), ivory);
                }

                Tile(col + V.up * 3.99f, V.one * .25f, bulb, Quaternion.Euler(0, 45, 45));
                for (int k = 0; k < 6; k++)
                {
                    float x = (.145f + .225f * k) * i;
                    float h = 2.94f - .19f * Abs(x);
                    Beam(p + P(x, 0), p + P(x, 0, h), .046f, ink);
                    Tile(p + P(x, 0, h), V.one * .122f, brass, Quaternion.Euler(0, 0, 45));
                }

                Beam(p + P(1.62f * i, 0, 3.64f), p + V.up * 4.27f, .19f, brass);
                Beam(p + P(1.62f * i, 0, 3.45f), p + V.up * 4.08f, .059f, ivory);
            }

            Tile(p + V.up * 3.38f, new V(3.52f, .27f, .61f), cherry);
            Tile(p + V.up * 4.02f, V.one * .382f, brass, Quaternion.Euler(0, 0, 45));
            Tile(p + V.up * 4.02f, new V(.204f, .204f, .42f), bulb, Quaternion.Euler(0, 0, 45));
            foreach (float h in new[]
            {
                .27f,
                .44f,
                2.39f,
                2.53f
            }

            )
                Tile(p + V.up * h, new V(3.03f, .077f, .09f), brass);
        }

        void Gallery(V start, int world)
        {
            int velvet = world == 0 ? 0x4e223c : 0x9a2d50;
            int pane = world == 0 ? 0x32425c : 0x35878a;
            Tile(start + P(0, 8, -.127f), new V(8, .24f, 32), slate);
            Tile(start + P(0, 8, 5.83f), new V(8, .23f, 32), 0x19152c);
            for (int x = -5; x < 5; x++)
                for (int j = -10; j < 30; j++)
                    Tile(start + P(.8f * x + .4f, .8f * j + .4f, -.018f), new V(.785f, .034f, .785f), ((x + j) & 1) == 0 ? 0x37384c : 0x706073);
            Tile(start + P(0, 8, .006f), new V(2.69f, .014f, 32), velvet);
            for (int side = -1; side <= 1; side += 2)
            {
                Tile(start + P(3.94f * side, 8, 2.9f), new V(.28f, 6, 32), walnut);
                foreach (float x in new[]
                {
                    1.21f,
                    1.29f
                }

                )
                    Tile(start + P(side * x, 8, .019f), new V(.026f, .01f, 32), brass);
                foreach (float y in new[]
                {
                    .19f,
                    1.14f,
                    1.27f,
                    3.8f,
                    4.02f,
                    5.3f
                }

                )
                    Tile(start + P(3.71f * side, 8, y), new V(.185f, .082f, 32), brass);
                for (int j = -2; j < 6; j++)
                {
                    V wall = start + P(3.67f * side, 4 * j);
                    Tile(wall + V.up * 2.31f, new V(.244f, 4.62f, .32f), ink);
                    Tile(wall + V.up * 2.31f, new V(.27f, 4.62f, .095f), brass);
                    foreach (float h in new[]
                    {
                        .29f,
                        1.24f,
                        3.74f,
                        4.06f
                    }

                    )
                        Tile(wall + V.up * h, new V(.378f, .13f, .452f), brass);
                    Beam(wall + V.up * 3.89f, wall + P(-.95f * side, 0, 4.91f), .21f, brass);
                    Beam(wall + P(-.95f * side, 0, 4.91f), start + P(0, 4 * j, 5.61f), .21f, walnut);
                    Tile(wall + P(0, 2, 2.57f), new V(.11f, 2.34f, 2.93f), pane);
                    for (int k = -2; k <= 2; k++)
                        Tile(wall + P(-.087f * side, 2 + k * .56f, 2.57f), new V(.077f, 2.4f, .049f), brass);
                    for (int q = -1; q <= 1; q += 2)
                        Beam(wall + P(-.091f * side, 2 + q * 1.45f, 2.72f), wall + P(-.091f * side, 2, 3.74f), .1f, brass);
                    Tile(wall + P(-.18f * side, 0, 2.68f), new V(.21f, .64f, .22f), bulb);
                    foreach (float h in new[]
                    {
                        2.31f,
                        3.05f
                    }

                    )
                        Tile(wall + P(-.18f * side, 0, h), new V(.374f, .093f, .394f), brass);
                }
            }

            for (int j = 0; j < 3; j++)
            {
                V p = start + Obstacle(j) - V.forward * 58;
                Tile(p + V.up * .69f, new V(4.7f, 1.38f, .55f), walnut);
                foreach (float y in new[]
                {
                    .12f,
                    .23f,
                    1.25f,
                    1.38f
                }

                )
                    Tile(p + V.up * y, new V(4.72f, .066f, .61f), brass);
                for (int k = -2; k <= 2; k++)
                {
                    V c = p + P(k * .89f, 0, .74f);
                    Tile(c, new V(.819f, .886f, .58f), velvet);
                    Tile(c, new V(.48f, .48f, .6f), brass, Quaternion.Euler(0, 0, 45));
                    Tile(c, new V(.394f, .394f, .617f), slate, Quaternion.Euler(0, 0, 45));
                    Tile(c, new V(.116f, .116f, .626f), bulb, Quaternion.Euler(0, 0, 45));
                }
            }

            for (int i = -1; i <= 1; i += 2)
            {
                Tile(start + P(0, 8 + 15.8f * i, 2.83f), new V(8, .1f + 5.7f, .29f), ink);
                for (int k = 0; k < 9; k++)
                    Tile(start + P((k - 4) * .38f, 8 + 15.59f * i, 1.83f), new V(.29f, 3.58f - Abs(k - 4) * .32f, .146f), k % 2 == 0 ? pane : brass);
            }

            Tile(start + P(0, 18, .034f), new V(7.8f, .024f, .22f), bulb);
        }
    }
}
