using System.IO;
using Starfall;
using System.Text;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

// Interleaved vertex streams from Art/Realism/game_export.py. Conversion only runs at import.
[ScriptedImporter(20, "starmesh")]
public sealed class PromenadeImporter : ScriptedImporter
{
    // The Blender ring has inward-facing seats. Rotate each shell around its
    // own centre while preserving the continuous steel support disk.
    static void FaceOutward(Mesh mesh)
    {
        var v = mesh.vertices;
        var normals = mesh.normals;
        var paint = mesh.colors32;
        var hub = new Vector3(0, 0, 2.53f);
        for (int i = 0; i < v.Length; i++)
        {
            var d = v[i] - hub;
            var col=paint[i];
            // The platform is stationary relative to the eight seats. Its upper
            // surface is above their floor, so height cannot identify it.
            if(col.r==36 && col.g==70 && col.b==86)continue;
            float step = Mathf.PI / 4;
            float a = Mathf.Round(Mathf.Atan2(d.x, -d.z) / step) * step;
            // On the inner edge, corners extend beyond the angular bisector.
            // Resolve the owner from the local dimensions of the source panels.
            float halfWidth=0,halfDepth=0,innerWidth=0;
            if(col.r==36 && col.g==147)
            {
                bool side=d.y>.56f || Mathf.Abs(d.y-.4f)<.002f;
                halfWidth=side?.83f:.855f;halfDepth=side?.64f:.675f;
                innerWidth=side?.69f:halfWidth;
            }
            else if(col.r==249 && col.g==182 && (Mathf.Abs(d.y-.418f)<.002f || Mathf.Abs(d.y-.482f)<.002f))
            {halfWidth=innerWidth=.865f;halfDepth=.705f;}
            if(halfWidth>0)
            {
                float closest=float.MaxValue;
                for(int k=0;k<8;k++)
                {
                    float t=k*step;
                    float x=Mathf.Abs(d.x*Mathf.Cos(t)+d.z*Mathf.Sin(t));
                    float depth=Mathf.Abs(d.x*Mathf.Sin(t)-d.z*Mathf.Cos(t)-2.53f);
                    float error=Mathf.Min(Mathf.Abs(x-halfWidth),Mathf.Abs(x-innerWidth))+Mathf.Abs(depth-halfDepth);
                    if(error<closest){closest=error;a=t;}
                }
            }
            var center = hub + new Vector3(Mathf.Sin(a), 0, -Mathf.Cos(a)) * 2.53f;
            v[i] = new Vector3(2 * center.x - v[i].x, v[i].y, 2 * center.z - v[i].z);
            normals[i] = new Vector3(-normals[i].x, normals[i].y, -normals[i].z);
        }

        mesh.vertices = v;
        mesh.normals = normals;
    }

    // Seats in the source share one shell, with the drop tower using eight
    // rotated copies. Leave the padded back and handrail in their original space.
    static void OpenSeats(Mesh mesh, bool lift, bool bumper, float scale)
    {
        var v=mesh.vertices;
        var c=mesh.colors32;
        var n=mesh.normals;
        var hub=new Vector3(0,0,2.53f);
        var tire=new bool[v.Length];
        for(int j=0;j<v.Length;j++)
        {
            var color=c[j];
            float y=v[j].y/scale;
            tire[j]=y<.352f && (color.r==58 || color.r==249 && color.g==182);
            if(color.r==231 && color.g==231 && color.b==231 && y>.49f && y<1.069f)
                c[j]=new Color32(127,36,54,0);
            if(color.r==200 && color.g==47 && (Mathf.Abs(y-.55f)<.003f || Mathf.Abs(y-.41f)<.003f))
            {
                var front=Vector3.back;
                var center=Vector3.zero;
                if(lift)
                {
                    var d=v[j]-hub;
                    float step=Mathf.PI/4;
                    float a=Mathf.Round(Mathf.Atan2(d.x,-d.z)/step)*step;
                    front=new Vector3(Mathf.Sin(a),0,-Mathf.Cos(a));
                    center=hub+2.53f*front;
                }
                float depth=Vector3.Dot(v[j]-center,front);
                if(depth>.3f*scale)v[j]-=front*(depth-.16f*scale);
                if(y<.45f)v[j].y=.131f*scale;
            }
            if(color.r==36 && color.g==147 && (Mathf.Abs(y-.43f)<.003f || Mathf.Abs(y-.4f)<.003f))
                v[j].y=.13f*scale;
            // The brass trim is a solid plate across the footwell too.
            if(!bumper && color.r==249 && color.g==182 && (Mathf.Abs(y-.418f)<.001f || Mathf.Abs(y-.482f)<.001f))
                v[j].y=(y>.45f ? .133f : .079f)*scale;
            // Sink only the horizontal caps of the bumper, retaining its rubber skirt.
            if(bumper && Mathf.Abs(n[j].y)>.99f && (Mathf.Abs(y-.35f)<.003f || Mathf.Abs(y-.64f)<.003f))
                v[j].y=y>.5f ? .13f : .115f;
        }
        mesh.vertices=v;
        mesh.colors32=c;
        if(lift || scale<1)
        {
            // Trim the prototype road wheels from the suspended cabins and tower ring.
            var keep=new System.Collections.Generic.List<int>();
            var triangles=mesh.triangles;
            for(int i=0;i<triangles.Length;i+=3)
            {
                int first=triangles[i];
                if(tire[first] && tire[triangles[i+1]] && tire[triangles[i+2]])continue;
                keep.Add(first);keep.Add(triangles[i+1]);keep.Add(triangles[i+2]);
            }
            mesh.SetTriangles(keep,0);
        }
        if(!bumper)AddNose(mesh,scale,lift);
    }

    // A narrow front fascia supports the lights without filling the footwell.
    static void AddNose(Mesh mesh,float scale,bool lift)
    {
        var v=new System.Collections.Generic.List<Vector3>(mesh.vertices);
        var n=new System.Collections.Generic.List<Vector3>(mesh.normals);
        var c=new System.Collections.Generic.List<Color32>(mesh.colors32);
        var uv=new System.Collections.Generic.List<Vector2>(mesh.uv);
        var tags=new System.Collections.Generic.List<Vector2>(mesh.uv2);
        var indices=new System.Collections.Generic.List<int>(mesh.triangles);
        for(int i=0;i<(lift?8:1);i++)
        {
            var rot=Quaternion.Euler(0,45*i,0);
            var hub=Vector3.forward*2.53f;
            void Face(Vector3 normal,Vector3 across,Vector3 up,bool trim=false)
            {
                int first=v.Count;
                for(int j=0;j<4;j++)
                {
                    var corner=normal+(j==0||j==3?-across:across)+(j<2?-up:up);
                    var p=new Vector3(.823f*corner.x,.326f+.204f*corner.y,-.619f+.048f*corner.z);
                    v.Add(hub+rot*(scale*p-hub));
                    n.Add(rot*normal);
                    c.Add(trim?new Color32(249,182,91,0):new Color32(36,147,143,0));
                    uv.Add(Vector2.zero);
                    tags.Add(new Vector2(trim ? .54f : .38f,0));
                }
                foreach(int j in new[]{0,1,2,0,2,3})indices.Add(first+j);
            }
            var x=Vector3.right; var y=Vector3.up; var z=Vector3.forward;
            Face(z,x,y); Face(-z,-x,y); Face(y,z,x,true); Face(-y,-z,x);
            Face(x,y,z); Face(-x,-y,z);
        }
        mesh.SetVertices(v);
        mesh.SetNormals(n);
        mesh.SetColors(c);
        mesh.SetUVs(0,uv);
        mesh.SetUVs(1,tags);
        mesh.SetTriangles(indices,0);
    }

    public override void OnImportAsset(AssetImportContext ctx)
    {
        using var stream = new BinaryReader(File.OpenRead(ctx.assetPath));
        int count = stream.ReadInt32();
        var root = new TextAsset("Starfall / " + count);
        ctx.AddObjectToAsset("manifest", root);
        ctx.SetMainObject(root);
        for (int i = 0; i < count; i++)
        {
            int size = stream.ReadInt32(), vertices = stream.ReadInt32(), elements = stream.ReadInt32();
            string id = Encoding.UTF8.GetString(stream.ReadBytes(size));
            var mesh = new Mesh
            {
                name = id
            };
            mesh.SetVertexBufferParams(vertices, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2));
            var data = stream.ReadBytes(44 * vertices);
            mesh.SetVertexBufferData(data, 0, 0, data.Length);
            mesh.SetIndexBufferParams(elements, IndexFormat.UInt32);
            var indices = new int[elements];
            System.Buffer.BlockCopy(stream.ReadBytes(elements * 4), 0, indices, 0, elements * 4);
            // The exported park uses the opposite winding after converting Z-up.
            // Match the visible outward side for physics on the same triangles.
            if(!id.StartsWith("Player"))
                for(int j=0;j<indices.Length;j+=3)
                {
                    int a=indices[j];indices[j]=indices[j+1];indices[j+1]=a;
                }
            mesh.SetIndexBufferData(indices, 0, 0, elements);
            mesh.subMeshCount = 1;
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, elements));
            if(id=="Swings~Rotor@")SkyChairImporter.Split(mesh,indices,ctx);
            if (id.StartsWith("LiftCar@"))
                FaceOutward(mesh);
            bool lift=id.StartsWith("LiftCar@"), bumper=id.StartsWith("BumperCar@"), cabin=id.StartsWith("Cabin@");
            if(lift || bumper || cabin || id.StartsWith("CoasterCar@"))
                OpenSeats(mesh,lift,bumper,cabin ? .94f : 1f);
            // Combined scenery exports use the original park coordinates. Shift whole
            // rows here so poles, stalls and their trim stay aligned in both eras.
            if(id.StartsWith("Stall@") || id.StartsWith("Landscape@") || id.StartsWith("WheelSupports@"))
            {
                var v=mesh.vertices;
                for(int j=0;j<v.Length;j++)
                {
                    if(id.StartsWith("Stall@"))
                    {
                        // The left accessories counter was exported 2.55 m south of its trim.
                        if(!ctx.assetPath.Contains("Trim") && v[j].x<0 && v[j].z<-21)v[j].z+=2.55f;
                        v[j]=ParkLayout.Stalls(v[j]);
                    }
                    else if(id.StartsWith("WheelSupports@"))
                        v[j].y += Mathf.Clamp01((v[j].y-1.5f)/9)*(ParkLayout.AxleHeight-17);
                    else if(id.Contains("cobblestone"))
                    {
                        v[j].x*=106f/84.5f;
                        v[j].z=v[j].z>0 ? 112 : -64;
                    }
                    else if(id.Contains("Gardendiffuse"))
                    {
                        // Existing distant tree belt follows the new site perimeter.
                        v[j].x*=1.58f;
                        v[j].z*=v[j].z>0 ? 1.61f : 1.56f;
                    }
                }
                if(id=="Landscape@")
                {
                    // The old transverse lamp row crossed the new shop counters.
                    // Keep all posts on the south verge of the cross-park walk.
                    if(!ctx.assetPath.Contains("Trim"))
                    for(int j=0;j<v.Length;j++)
                    {
                        if(Mathf.Abs(v[j].z-9.1f)>.43f || Mathf.Abs(v[j].x)>49 || v[j].y>3.96f)continue;
                        v[j].z+=4.15f;
                    }
                    var weeds=new System.Collections.Generic.List<int>();
                    var kept=new System.Collections.Generic.List<int>(indices.Length);
                    for(int j=0;j<indices.Length;j+=3)
                    {
                        var c=(v[indices[j]]+v[indices[j+1]]+v[indices[j+2]])/3;
                        float r=new Vector2(c.x,c.z+7).magnitude;
                        float x=Mathf.Abs(c.x);
                        int row=Mathf.RoundToInt((c.z+32)/5.65f);
                        float z=-32+row*5.65f;
                        float lamp=6.3f+3*Mathf.Exp(-Mathf.Pow((z+7)/7,2));
                        // Retire alternate pairs and their brackets, preserving adjacent beds.
                        if(row>0 && row<6 && row%2==1 && Mathf.Abs(c.z-z)<.36f &&
                            Mathf.Abs(x-lamp)<(ctx.assetPath.Contains("Trim")?1.46f:1.19f) &&
                            c.y<4.54f && (c.y>.61f || Mathf.Abs(x-lamp)<.33f && c.y>.025f))continue;
                        if(Mathf.Abs(c.z-13.25f)<.34f && c.y<4 &&
                           Mathf.Abs((x-3.8f)/4.2f-Mathf.Round((x-3.8f)/4.2f))<.245f &&
                           Mathf.RoundToInt((x-3.8f)/4.2f)%3!=0)continue;
                        // Retire old boundary segments, edge beds and the inner iron ring.
                        if(Mathf.Abs(c.x)>51 || c.z>39 || c.z< -38 ||
                           (Mathf.Abs(c.x)>20 && c.z< -35.25f) ||
                           (c.x< -31 && Mathf.Abs(c.z-13.25f)<.44f) ||
                           (r>6.58f && r<7.44f && c.y<1.93f) ||
                           (Mathf.Abs(c.x)>2 && Mathf.Abs(c.x)<5.9f && Mathf.Abs(c.z+36)<.46f && c.y<2.1f)) continue;
                        int color=indices[j]*44+24;
                        if(data[color]==48 && data[color+1]==36 && data[color+2]==34 && c.y<.68f)
                        {
                            weeds.Add(indices[j]);weeds.Add(indices[j+1]);weeds.Add(indices[j+2]);
                            continue;
                        }
                        kept.Add(indices[j]);kept.Add(indices[j+1]);kept.Add(indices[j+2]);
                    }
                    if(weeds.Count>0)
                    {
                        var grass=new Mesh{name="Landscape~Grass@"};
                        var ids=new System.Collections.Generic.Dictionary<int,int>();
                        var pos=new System.Collections.Generic.List<Vector3>();
                        var ns=new System.Collections.Generic.List<Vector3>();
                        var tint=new System.Collections.Generic.List<Color32>();
                        var normals=mesh.normals;
                        var colors=mesh.colors32;
                        for(int k=0;k<weeds.Count;k++)
                        {
                            int source=weeds[k];
                            if(!ids.TryGetValue(source,out int dest))
                            {
                                dest=pos.Count;
                                ids[source]=dest;
                                pos.Add(v[source]);ns.Add(normals[source]);tint.Add(colors[source]);
                            }
                            weeds[k]=dest;
                        }
                        grass.SetVertices(pos);grass.SetNormals(ns);grass.SetColors(tint);grass.SetTriangles(weeds,0);
                        ctx.AddObjectToAsset(grass.name,grass);
                    }
                    mesh.SetTriangles(kept,0);
                }
                mesh.vertices=v;
            }
            if(id.StartsWith("Fountain@"))
            {
                var v=mesh.vertices;
                for(int j=0;j<v.Length;j++){v[j].x+=Mathf.Sign(v[j].x)*5;v[j].z+=3;}
                mesh.vertices=v;
            }
            mesh.RecalculateBounds();
            if (id.StartsWith("Player"))
            {
                ctx.AddObjectToAsset("Run_"+id,RunSculpt.Make(mesh));
                StudentRig.Skin(mesh);
            }
            else
                mesh.UploadMeshData(false);
            ctx.AddObjectToAsset(id, mesh);
        }

        if (stream.BaseStream.Position != stream.BaseStream.Length)
            throw new InvalidDataException(ctx.assetPath);
    }
}
