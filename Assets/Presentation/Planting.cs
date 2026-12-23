using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

namespace Starfall
{
    // Geometry is grouped by garden so distant beds can be culled together.
    public sealed class Planting : System.IDisposable
    {
        readonly Material material;
        readonly List<Mesh> meshes = new List<Mesh>();
        public Planting(Transform origin, bool ruins)
        {
            material = new Material(Resources.Load<Shader>("Silhouette"));
            material.EnableKeyword("BOTANIC");
            var v = new List<V>();
            var colors = new List<Color32>();
            var faces = new List<int>();
            var rng = new System.Random(812);
            float Rand() => (float)rng.NextDouble();
            V Rad(float a) => new V(Cos(a), 0, Sin(a));
            Color Ink(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            void Point(V pos, Color shade, float wind)
            {
                v.Add(pos);
                shade.a = wind;
                colors.Add(shade);
            }

            void Tri(int a, int b, int c)
            {
                faces.Add(a);
                faces.Add(b);
                faces.Add(c);
            }

            void Flush(string label)
            {
                var m = new Mesh
                {
                    name = label,
                    indexFormat = UnityEngine.Rendering.IndexFormat.UInt32
                };
                m.SetVertices(v);
                m.SetColors(colors);
                m.SetTriangles(faces, 0);
                m.RecalculateNormals();
                m.UploadMeshData(true);
                meshes.Add(m);
                var t = Obj(label, V.zero, origin);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = m;
                var renderer = t.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                v.Clear();
                colors.Clear();
                faces.Clear();
            }

            // A folded blade with a lighter vein and a weighted root.
            void Leaf(V root, V tip, V width, V arch, Color shade, float sway = 1)
            {
                int n = v.Count;
                V center = V.Lerp(root, tip, .54f) + arch;
                Point(root, shade * .45f, 0);
                Point(center + width, shade * .84f, .55f * sway);
                Point(center + V.up * (width.magnitude * .48f), shade * 1.08f, .55f * sway);
                Point(center - width, shade * .69f, .55f * sway);
                Point(tip, shade * 1.21f, sway);
                Tri(n, n + 1, n + 2);
                Tri(n + 1, n + 4, n + 2);
                Tri(n + 2, n + 4, n + 3);
                Tri(n, n + 2, n + 3);
            }

            void Daisy(V at, float size, Color petal)
            {
                var axis = Rad(Rand() * 6.28f);
                V along = V.Cross(axis, V.up) + V.up * .57f;
                for (int k = 0; k < 6; k++)
                {
                    float a = k * PI / 3;
                    V d = (axis * Cos(a) + along * Sin(a)) * size;
                    V w = (along * Cos(a) - axis * Sin(a)) * size * .28f;
                    int j = v.Count;
                    Point(at, petal * .53f, 1);
                    Point(at + d * .68f + w, petal, 1);
                    Point(at + d + V.up * size * .13f, petal * 1.21f, 1);
                    Point(at + d * .68f - w, petal, 1);
                    Tri(j, j + 1, j + 2);
                    Tri(j, j + 2, j + 3);
                }

                int n = v.Count;
                for (int k = 0; k < 4; k++)
                    Point(at + Rad(k * PI * .5f) * size * .29f + V.up * size * .13f, Ink(0xffcc44), 1);
                Tri(n, n + 1, n + 2);
                Tri(n, n + 2, n + 3);
            }

            var palette = new[]
            {
                Ink(0xff5261),
                Ink(0xffc449),
                Ink(0xfff8e5),
                Ink(0xef8b9a)
            };
            void Inset(V originPoint, float radius)
            {
                int center = v.Count;
                Point(originPoint, Ink(0x322325), 0);
                const int count = 32;
                for (int k = 0; k < count; k++)
                {
                    V d = Rad(2 * PI * k / count);
                    Point(originPoint + d * radius, Ink(0x5e3828), 0);
                    Point(originPoint + d * radius + V.up * .045f, Ink(0xc39459), 0);
                    Point(originPoint + d * (radius + .064f) + V.up * .045f, Ink(0xf9dd95), 0);
                    Point(originPoint + d * (radius + .08f) - V.up * .023f, Ink(0x443531), 0);
                }

                for (int k = 0; k < count; k++)
                {
                    int a = center + 1 + 4 * k, b = center + 1 + 4 * ((k + 1) % count);
                    Tri(center, b, a);
                    for (int h = 0; h < 3; h++)
                    {
                        Tri(a + h, b + h, b + h + 1);
                        Tri(a + h, b + h + 1, a + h + 1);
                    }
                }
            }

            void Clump(V at, float size, bool flowers)
            {
                var herb = ruins ? Color.Lerp(Ink(0x816043), Ink(0xd4b479), Rand()) : Color.Lerp(Ink(0x197464), Ink(0xa7c648), Rand());
                float phase = Rand() * 6.28f;
                for (int k = 0; k < 12; k++)
                {
                    V d = Rad(k * 2.4f + phase);
                    float scale = size * (.52f + Rand() * .62f);
                    V end = at + (d * (.76f - k * .042f) + V.up * (.19f + k * .055f)) * scale;
                    Leaf(at, end, V.Cross(d, V.up) * scale * (ruins ? .044f : .121f), V.up * scale * .182f, herb);
                }

                if (!flowers || ruins)
                    return;
                Color petal = palette[rng.Next(palette.Length)];
                for (int k = 0; k < 3; k++)
                {
                    V end = at + (Rad(k * 2.09f + phase) * .305f + V.up * (.67f + .38f * Rand())) * size;
                    Leaf(at, end, new V(.006f, 0, .005f), V.zero, herb);
                    Daisy(end, size * (.16f + Rand() * .085f), petal);
                }
            }

            void Drift(V center, int count, float spread, float scale)
            {
                for (int k = 0; k < count; k++)
                {
                    V at = center + Rad(Rand() * 6.283f) * Sqrt(Rand()) * spread;
                    if (ruins && k % 3 != 0)
                    {
                        V d = Rad(Rand() * 6.28f);
                        Leaf(at, at + d * .16f, V.Cross(d, V.up) * .045f, V.up * .009f, Ink(k % 2 == 0 ? 0x96552d : 0xd59746), 0);
                    }
                    else
                        Clump(at, scale * (.52f + .69f * Rand()), k % 2 == 0);
                }
            }

            for (int s = -1; s <= 1; s += 2)
            {
                for (int j = 0; j <= 6; j++)
                {
                    float z = -32 + j * 5.65f;
                    float x = s * (6.3f + 3 * Exp(-Pow((z + 7) / 7, 2)));
                    V planter = P(x, z - .94f, .005f);
                    if (!ruins)
                        Inset(planter, .82f);
                    Drift(planter, 24, .79f, .5f);
                    if (ruins)
                        Drift(P(x + s * .85f, z + 1.85f, .005f), 12, .75f, .23f);
                    else
                        Drift(P(x, z - .94f, .48f), 15, .39f, .51f);
                }

                Flush("Lamplit walk " + s);
                for (int j = 0; j < 12; j++)
                {
                    if (j % 3 == 0)
                        continue;
                    V axis = Rad(j * PI / 6);
                    V bed = P(34 * s, -23.5f, .639f) + axis * 8.88f;
                    for (int k = 0; k < 44; k++)
                    {
                        V at = bed + axis * ((Rand() - .5f) * 2.61f) + V.Cross(axis, V.up) * ((Rand() - .5f) * 3.78f);
                        Clump(at, .4f + Rand() * .47f, k % 3 != 0);
                    }

                    if (ruins)
                        Drift(bed - axis * 1.68f - .635f * V.up, 15, .75f, .36f);
                }

                Flush("Constellation border " + s);
            }

            for (int j = 0; j < 32; j++)
            {
                if (j % 8 < 2 || j % 8 == 7)
                    continue;
                Drift(P(0, -7, .008f) + Rad(j * PI / 16) * 8.57f, 15, .38f, .33f);
            }

            Flush("Roundabout border");
            // Paint foliage in small groups over the branches shared with the collision model.
            void Crown(V p,float size,Color hue)
            {
                const int count=9;
                float phase=Rand()*6.28f;
                int start=v.Count;
                Point(p+V.up*.85f*size,hue*1.32f,.22f);
                for(int j=0;j<count;j++)
                {
                    var dir=Rad(j*2*PI/count+phase);
                    Point(p+dir*(.676f*size)+V.up*size*(.509f+Rand()*.214f),hue*(.98f+.21f*Rand()),.48f);
                    Point(p+dir*size*(.91f+.16f*Rand())+V.up*Rand()*.17f*size,hue*.88f,.41f);
                    Point(p+dir*.67f*size-V.up*size*(.362f+.169f*Rand()),hue*.38f,.18f);
                }
                int bottom=v.Count;
                Point(p-V.up*size*.53f,hue*.31f,0);
                for(int j=0;j<count;j++)
                {
                    int a=start+1+3*j,b=start+1+3*((j+1)%count);
                    Tri(start,b,a);Tri(bottom,a+2,b+2);
                    for(int k=0;k<2;k++)
                    {
                        Tri(a+k,b+k,b+k+1);
                        Tri(a+k,b+k+1,a+k+1);
                    }
                    V dir=Rad(j*2*PI/count+phase);

                    for(int tier=0;tier<3;tier++)
                    {
                        float level=tier*.395f-.38f+.196f*Rand();
                        var spray=p+dir*(tier==2?.51f:tier==0?.58f:.82f)*size+V.up*level*size;
                        var side=V.Cross(dir,V.up);
                        var tint=Color.Lerp(hue,Ink(0xffd382),.058f*tier)*(.525f+tier*.247f+.291f*Rand());
                        for(int k=-3;k<=3;k++)
                        {
                            V tip=spray+(dir*(.3f+.205f*Rand())+V.up*(.248f*Rand()+.1f*tier-.105f)+side*k*.126f)*size;
                            var startLeaf=spray+side*(.079f*k*size);
                            Leaf(startLeaf,tip,(side+(.63f*Rand()-.29f)*V.up)*size*(.047f+.061f*Rand()),V.up*size*.067f,tint*(.81f+Rand()*.39f));
                        }
                    }
                }
            }
            for(int i=0;i<GardenPlan.Trees.Length;i++)
            {
                V p=GardenPlan.Trees[i];
                var hue=ruins?Ink(0x695262):Color.Lerp(Ink(0x277966),Ink(0x9ba943),Rand());
                if(!ruins && i%7==0)hue=Ink(0xd4784d);
                if(!ruins && i%6==3)hue=Ink(0x558c70);
                for(int j=0;j<6;j++)
                {
                    V b=GardenPlan.Bough(i,j);
                    if(ruins && (i+j)%3!=0)continue;
                    float width=ruins?.785f:1.257f;
                    Crown(p+b,width,hue*(.73f+j*.064f));
                    if(!ruins && (i+j)%2==0)
                        Crown(p+b+P(-b.z*.24f,b.x*.24f,-.448f),width*.587f,hue*.691f);
                    if(!ruins)Crown(p+b+P(b.x*.17f,b.z*.14f,.67f),width*.609f,hue*1.09f);
                    Crown(p+b+P(-b.z*.47f,b.x*.47f,.42f),.75f*width,hue);
                }
                Drift(p+V.up*.018f,23,1.52f,.64f);
                // Short meadow grasses and individual fallen leaves near each tree.
                for(int k=0;k<140;k++)
                {
                    float a=Rand()*6.283f;
                    V at=p+Rad(a)*(.41f+Rand()*2.24f)+V.up*.009f;
                    if(k%4==0 || ruins && k%2==0)
                    {
                        V dir=Rad(Rand()*6.28f);
                        Leaf(at,at+dir*(.081f+.12f*Rand()),V.Cross(dir,V.up)*.044f,V.up*.026f,Ink(k%3==0?0xffbc5a:0xad563b),0);
                        continue;
                    }
                    for(int m=-1;m<=1;m++)
                    {
                        var dir=Rad(a+m*1.92f);
                        Leaf(at,at+dir*.054f+V.up*(.061f+.149f*Rand()),V.Cross(dir,V.up)*.021f,V.up*.044f,Ink(ruins?0x886547:k%3==1?0x73964b:0x52784a));
                    }
                }
                if(i+1<GardenPlan.Trees.Length && (GardenPlan.Trees[i+1]-GardenPlan.Trees[i]).sqrMagnitude>225)
                    Flush("Grove "+i);
            }
            Flush("East grove");
            foreach(V court in GardenPlan.Seats)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    var tint=ruins?Ink(0x806352):Ink(0x479065);
                    for(int j=-4;j<=4;j++)
                    {
                        V point=court+P(j*.674f,side*.967f,1.497f);
                        Crown(point,.59f,tint*(.84f+.25f*Rand()));
                        for(int k=0;k<3;k++)
                            Clump(point+P(.248f*(k-1),side*.417f,.104f),.546f,k%2==0);
                        Clump(court+P(j*.674f,side*1.631f,.558f),.45f,true);
                    }
                }
                Flush("Conservatory beds");
            }

        }

        public void Dispose()
        {
            foreach (var mesh in meshes)
                Object.Destroy(mesh);
            Object.Destroy(material);
        }
    }
}
