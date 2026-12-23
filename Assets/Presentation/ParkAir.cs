using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

namespace Starfall
{
    // All light sprites and drifting motes share one mesh per era.
    public sealed class ParkAir : System.IDisposable
    {
        readonly Material material;
        readonly Mesh mesh;
        public ParkAir(Transform origin, bool ruins)
        {
            material = new Material(Resources.Load<Shader>("LanternGlass"));
            var vertices = new List<V>();
            var uv = new List<Vector2>();
            var properties = new List<Vector2>();
            var colors = new List<Color>();
            var indices = new List<int>();
            var rng = new System.Random(ruins ? 119 : 328);
            float Next() => (float)rng.NextDouble();
            void Glow(V center, float radius, Color tint, bool dust = false)
            {
                int offset = vertices.Count;
                float phase = Next() * 6.28f;
                for (int k = 0; k < 4; k++)
                {
                    vertices.Add(center);
                    uv.Add(new Vector2((k & 1) * 2 - 1, (k >> 1) * 2 - 1));
                    properties.Add(new Vector2(dust ? -radius : radius, phase));
                    colors.Add(tint);
                }

                indices.AddRange(new[] { offset, offset + 2, offset + 1, offset + 1, offset + 2, offset + 3 });
            }

            var lamp = new Color(1, .52f, .193f, ruins ? .31f : .48f);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 7; i++)
                {
                    float z = -32 + 5.65f * i, x = s * (6.3f + 3 * Exp(-Pow((z + 7) / 7, 2)));
                    if (i%2==0 && (!ruins || i % 3 == 1))
                        Glow(P(x, z, 3.27f), 1.58f, lamp);
                }

                for (int i = 0; i < 7; i++)
                    Glow(Corridor + P(3.28f * s, 54 + i * 4, 2.69f), 1.05f, lamp);
            }

            for (int k = 0; k < 48; k++)
            {
                float a = k * PI / 24;
                if (!ruins || k % 11 == 0)
                    Glow(P(6.13f * Sin(a), -7 + 6.13f * Cos(a), 5.29f), .73f, lamp);
            }

            for (int j = 0; j < 1950; j++)
            {
                float radius = .016f + .037f * Next();
                Color motes = ruins ? new Color(.67f, .74f, 1, .61f) : new Color(1, .78f, .375f, .78f);
                if (ruins && j % 7 == 0)
                    motes = new Color(1, .355f, .086f, .95f);
                Glow(P(Next() * 94 - 47, Next() * 68 - 35, Next() * 8), radius, motes, true);
            }

            mesh = new Mesh
            {
                name = "Lamp glass and motes"
            };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.SetUVs(1, properties);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices, 0);
            mesh.bounds = new Bounds(P(0, 72, 4), new V(125, 28, 250));
            var node = Obj(mesh.name, V.zero, origin);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = node.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        public void Dispose()
        {
            Object.Destroy(material);
            Object.Destroy(mesh);
        }
    }
}
