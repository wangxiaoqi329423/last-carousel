using System.Collections.Generic;
using System.IO;
using UnityEngine;
using V = UnityEngine.Vector3;

namespace Starfall
{
    // The packed prototype is just one source of display geometry.
    internal sealed class LegacyArt : System.IDisposable
    {
        readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        readonly Material weather, clean, sky;
        public readonly Mesh cube;
        public Mesh Get(ModelKey key)
        {
            switch (key)
            {
                case ModelKey.Headband:
                    return meshes["Ears"];
                case ModelKey.PhotoBooth:
                    return meshes["Photo"];
                case ModelKey.Carousel:
                    return meshes["Carnival"];
                case ModelKey.CoasterCar:
                case ModelKey.LiftCar:
                    return meshes["Car"];
                case ModelKey.BumperCar:
                    return meshes["Buggy"];
                case ModelKey.Pursuer:
                case ModelKey.Visitor:
                    return meshes["Hare"];
                default:
                    return meshes[key.ToString()];
            }
        }

        public Material MaterialFor(ModelKey key) => key == ModelKey.Headband ? clean : weather;
        public LegacyArt()
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube = tmp.GetComponent<MeshFilter>().sharedMesh;
            tmp.SetActive(false);
            Object.Destroy(tmp);
            weather = new Material(Resources.Load<Shader>("Park"));
            clean = new Material(weather);
            clean.SetFloat("_Clean", 1);
            sky = new Material(Resources.Load<Shader>("Twilight"));
            RenderSettings.skybox = sky;
            using (var r = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Starfall").bytes)))
            {
                while (r.BaseStream.Position < r.BaseStream.Length)
                {
                    string name = "";
                    byte b;
                    while ((b = r.ReadByte()) != 0)
                        name += (char)b;
                    int n = r.ReadInt32() * 3;
                    var vv = new V[n];
                    var normals = new V[n];
                    var cc = new Color32[n];
                    var tt = new int[n];
                    for (int j = 0; j < n;)
                    {
                        var color = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255);
                        for (int k = 0; k < 3; k++, j++)
                        {
                            vv[j] = new V(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                            normals[j] = new V(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                            cc[j] = color;
                            tt[j] = j;
                        }
                    }

                    Mesh m = new Mesh
                    {
                        name = name,
                        indexFormat = UnityEngine.Rendering.IndexFormat.UInt32,
                        vertices = vv,
                        normals = normals,
                        colors32 = cc,
                        triangles = tt
                    };
                    meshes[name] = m;
                }
            }
        }

        public void Dispose()
        {
            foreach (var mesh in meshes.Values)
                Object.Destroy(mesh);
            if (RenderSettings.skybox == sky)
                RenderSettings.skybox = null;
            Object.Destroy(weather);
            Object.Destroy(clean);
            Object.Destroy(sky);
        }
    }
}
