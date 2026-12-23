using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using Starfall;
using Object = UnityEngine.Object;

public static class SundayReview
{
    const string Folder="Assets/Sunday";
    const string Review="建模审阅/周末双人";
    static readonly bool FitReview=Application.isBatchMode && System.Environment.GetCommandLineArgs().Contains("-fitReview");
    static string ImageFolder => FitReview ? "QA/FigureFit/Unity" : Review;
    static void Check(bool value,string message)
    {
        if(!value)throw new System.InvalidOperationException(message);
    }

    // Batch entry point. Publish only after the two sampled strides pass.
    public static void BuildReviewed()
    {
        if(!Application.isBatchMode || SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)
            throw new System.InvalidOperationException("Use batch mode with a graphics device.");
        Generate();
        ParkBuild.Run();
    }

    [MenuItem("Starfall/周末角色/生成预制体和预览")]
    public static void Generate()
    {
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets","Sunday");
        Directory.CreateDirectory(Review);
        if(FitReview)Directory.CreateDirectory(ImageFolder);
        var shader=Resources.Load<Shader>("Sunday/Weekend");
        Check(shader && !ShaderUtil.ShaderHasError(shader),"Sunday shader failed");
        var mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Sunday.mat");
        if(!mat)
        {
            mat=new Material(shader){name="Sunday"};
            AssetDatabase.CreateAsset(mat,Folder+"/Sunday.mat");
        }
        var root=new GameObject("Sunday review");
        try
        {
            var rigs=new StudentRig[2];
            for(int i=0;i<2;i++)
            {
                string label=i==0?"PlayerA":"PlayerB";
                var all=Resources.LoadAll<Mesh>("Sunday/"+label);
                Debug.Log("SUNDAY_IMPORT "+string.Join(", ",all.Select(m=>m.name)));
                var source=all.Single(m=>!m.name.StartsWith("Run_"));
                var run=all.Single(m=>m.name.StartsWith("Run_"));
                Check(source.name==label && run.name=="Run_"+label,"Mesh name mismatch: "+source.name);
                Check(source.vertexCount>50000 && source.blendShapeCount==4 && source.bindposes.Length==17 && run.blendShapeCount==20, "Skin or pose count");
                Check(source.boneWeights.All(w=>Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)<.001f),"Weights");
                var go=new GameObject(label);
                go.transform.SetParent(root.transform,false);
                var rig=go.AddComponent<StudentRig>();
                rig.Bind(source,mat,run);
                var skin=go.GetComponent<SkinnedMeshRenderer>();
                var copy=Object.Instantiate(go,root.transform,false);
                copy.name=label;
                Object.DestroyImmediate(copy.GetComponent<StudentRig>());
                var loop=copy.GetComponentInChildren<VertexLoop>(true);
                // Only the 17-joint art prefab is persisted. The game's controller
                // constructs its own transient runtime renderer directly from the mesh.
                Object.DestroyImmediate(loop.gameObject);
                var saved=PrefabUtility.SaveAsPrefabAsset(copy,Folder+"/"+label+".prefab");
                Check(saved && saved.GetComponent<SkinnedMeshRenderer>().bones.All(t=>t),"Invalid prefab");
                Object.DestroyImmediate(copy);
                go.transform.localPosition=Vector3.right*(i==0?-.31f:.31f);
                rigs[i]=rig;
                Debug.Log($"SUNDAY_SKIN {label} vertices={source.vertexCount} triangles={source.triangles.Length/3} bones={skin.bones.Length} poses={source.blendShapeCount} run={run.blendShapeCount}");
            }
            AssetDatabase.SaveAssets();
            if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                foreach(Transform t in root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=30;
                var cam=new GameObject("Review camera").AddComponent<Camera>();
                cam.transform.SetParent(root.transform);
                cam.clearFlags=CameraClearFlags.SolidColor;
                cam.backgroundColor=new Color(.934f,.918f,.91f);
                cam.cullingMask=1<<30;
                cam.orthographic=true;
                cam.nearClipPlane=.02f;
                cam.farClipPlane=10;
                cam.allowHDR=false;
                Snapshot(cam,"05 Unity",1200,1600,.838f,1.798f,.06f);
                // One straight-on silhouette per photo, with a slightly elevated lens.
                for(int i=0;i<2;i++)
                {
                    var actor=rigs[i].transform;
                    Vector3 save=actor.localPosition;
                    actor.localPosition=Vector3.zero;
                    rigs[1-i].gameObject.SetActive(false);
                    cam.orthographic=false;
                    float h=i==0?1.806f:1.825f;
                    cam.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(h/8.05f);
                    Snapshot(cam,i==0?"14 A":"15 B",i==0?970:880,i==0?3244:3398,.829f,h,.088f);
                    cam.orthographic=true;
                    rigs[1-i].gameObject.SetActive(true);
                    actor.localPosition=save;
                }
                Snapshot(cam,"06 Unity Portrait",1520,870,1.401f,.635f,0);
                if(FitReview)FitPortraits(cam,rigs);
                foreach(var r in rigs)
                {
                    r.Blink(1);r.Smile(1);
                    if(FitReview)CheckExpressions(r.GetComponent<SkinnedMeshRenderer>());
                    var test=new Mesh();
                    r.GetComponent<SkinnedMeshRenderer>().BakeMesh(test);
                    Check(test.bounds.size.y>1.6f && test.bounds.size.y<1.7f,"Unexpected posed height");
                    Object.DestroyImmediate(test);
                }
                Snapshot(cam,"07 Blink",1080,552,1.449f,.562f,0);
                foreach(var r in rigs)
                {
                    r.Blink(0);r.Smile(0);
                    // Let the initial placement settle before recording an idle stance.
                    for(int step=0;step<48;step++)r.Pose(1f/60,false,false);
                    Check(!r.GetComponentInChildren<VertexLoop>(true).Active,"Idle still in sprint");
                }
                Snapshot(cam,"16 Idle",1200,1600,.838f,1.798f,.06f);
                foreach(var r in rigs)
                {
                    for(int j=0;j<65;j++)
                    {
                        r.transform.localPosition+=Vector3.back*(1.43f/60);
                        r.Pose(1f/60,false,false);
                    }
                }
                Snapshot(cam,"08 Walk",860,1100,.815f,1.8f,.06f);
                foreach(var r in rigs)
                {
                    for(int j=0;j<10;j++)
                    {
                        r.transform.localPosition+=Vector3.back*(3.55f/60);
                        r.Pose(1f/60,false,false);
                    }
                    Check(r.GetComponentInChildren<VertexLoop>(true).Active,"Sprint absent");
                }
                Snapshot(cam,"09 Run",860,1100,.815f,1.8f,.06f);
                foreach(var r in rigs)r.Pose(.1f,true,false);
                Snapshot(cam,"10 Seat",860,1060,.961f,1.61f,.14f);
                if(Application.isBatchMode)ReviewRun(cam,rigs);
                Check(!ShaderUtil.ShaderHasError(shader),"Sunday shader rendering failed");
            }
            if(Application.isBatchMode)
            {
                string package=Path.GetFullPath(Path.Combine(Review,"SundayDuo.unitypackage"));
                AssetDatabase.ExportPackage(new[]{
                    "Assets/Resources/Sunday/PlayerA.sunday", "Assets/Resources/Sunday/PlayerB.sunday",
                    "Assets/Resources/Sunday/Weekend.shader", "Assets/Editor/SundayImporter.cs",
                    "Assets/Editor/SundayStride.cs", Folder+"/PlayerA.prefab", Folder+"/PlayerB.prefab",
                    Folder+"/Sunday.mat"
                },package,ExportPackageOptions.Default);
                Debug.Log("SUNDAY_PACKAGE "+package);
            }
            Debug.Log("SUNDAY_REVIEW_OK graphics="+SystemInfo.graphicsDeviceType);
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    static void FitPortraits(Camera cam,StudentRig[] rigs)
    {
        // Keep both heads at the same scale and turn each actor around her own axis.
        var positions=rigs.Select(r=>r.transform.localPosition).ToArray();
        var rotations=rigs.Select(r=>r.transform.localRotation).ToArray();
        try
        {
            for(int i=0;i<rigs.Length;i++)
                rigs[i].transform.localPosition=Vector3.right*(i==0?-.235f:.235f);
            Snapshot(cam,"17 Front",2304,1152,1.451f,.48f,0);
            for(int i=0;i<rigs.Length;i++)
                rigs[i].transform.localRotation=Quaternion.Euler(0,i==0?-43f:43f,0);
            Snapshot(cam,"18 ThreeQuarter",2304,1152,1.451f,.48f,0);
        }
        finally
        {
            for(int i=0;i<rigs.Length;i++)
            {
                rigs[i].transform.localPosition=positions[i];
                rigs[i].transform.localRotation=rotations[i];
            }
        }
    }

    static void CheckExpressions(SkinnedMeshRenderer skin)
    {
        var mesh=skin.sharedMesh;
        var delta=new Vector3[mesh.vertexCount];
        foreach(string name in new[]{"Blink","Smile"})
        {
            int index=mesh.GetBlendShapeIndex(name);
            Check(index>=0 && Mathf.Approximately(skin.GetBlendShapeWeight(index),100f),mesh.name+" missing "+name);
            mesh.GetBlendShapeFrameVertices(index,0,delta,null,null);
            float peak=0;
            foreach(var v in delta)
            {
                float distance=v.sqrMagnitude;
                Check(!float.IsNaN(distance) && !float.IsInfinity(distance),"Invalid expression vertex");
                peak=Mathf.Max(peak,distance);
            }
            Check(peak>0,mesh.name+" empty "+name);
            Debug.Log($"SUNDAY_EXPRESSION {mesh.name} {name} maxDisplacement={Mathf.Sqrt(peak):F5}");
        }
    }

    // Recover an ankle from the actual rigid sole vertices, independently of
    // the animation code. The markers are valid between interpolated frames.
    sealed class Measure
    {
        readonly Vector3[] rest;
        readonly Vector2[] tags;
        readonly int[,] markers=new int[2,3];
        readonly Vector3[] offset=new Vector3[2];
        public int wrong,checkedPairs,contacts;
        public float xy,xx,yy,lowest=10;
        readonly float[] spread=new float[60];
        public Measure(Mesh mesh)
        {
            rest=mesh.vertices;
            tags=mesh.uv2;
            for(int side=0;side<2;side++)
            {
                Vector3 joint=mesh.bindposes[6+side*3].inverse.MultiplyPoint3x4(Vector3.zero);
                for(int k=0;k<3;k++)
                {
                    Vector3 target=joint+new Vector3(0,k==2?-.010f:-.075f,k==1?-.14f:0);
                    float best=100f;
                    for(int j=0;j<rest.Length;j++)
                    {
                        if(rest[j].x*joint.x<=0 || rest[j].y>.089f)continue;
                        float distance=(rest[j]-target).sqrMagnitude;
                        if(distance<best){best=distance;markers[side,k]=j;}
                    }
                }
                var p=rest[markers[side,0]];
                offset[side]=Quaternion.Inverse(Basis(rest,side))*(joint-p);
            }
        }
        Quaternion Basis(Vector3[] v,int side)
        {
            var p=v[markers[side,0]];
            return Quaternion.LookRotation(v[markers[side,1]]-p,v[markers[side,2]]-p);
        }
        Vector3 Ankle(Vector3[] v,int side)=>v[markers[side,0]]+Basis(v,side)*offset[side];
        public string Read(Vector3[] v,int frame,string name)
        {
            float[] hand={0,0},min={10,10};
            int[] count={0,0};
            for(int j=0;j<v.Length;j++)
            {
                int k=(int)tags[j].y-7;
                if(k>=0 && k<=1 && rest[j].y<.80f){hand[k]+=v[j].z;count[k]++;}
                if(rest[j].y<.13f){
                    int side=rest[j].x<0?0:1;
                    min[side]=Mathf.Min(min[side],v[j].y);
                }
            }
            float dh=hand[0]/count[0]-hand[1]/count[1];
            float df=Ankle(v,0).z-Ankle(v,1).z;
            spread[frame]=df;
            xx+=dh*dh;xy+=dh*df;yy+=df*df;
            lowest=Mathf.Min(lowest,Mathf.Min(min[0],min[1]));
            if(Mathf.Min(min[0],min[1])<.002f)contacts++;
            if(Mathf.Abs(df)>.035f && Mathf.Abs(dh)>.018f)
            {
                checkedPairs++;
                if(dh*df>=0)wrong++;
            }
            return System.FormattableString.Invariant($"{name},{frame},{dh:F5},{df:F5},{min[0]:F5},{min[1]:F5}");
        }
        public void Verify(string name)
        {
            float r=xy/Mathf.Sqrt(xx*yy);
            Debug.Log($"SUNDAY_GAIT {name} correlation={r:F4} sameSide={wrong}/{checkedPairs} grounded={contacts}/60 minY={lowest:F5}");
            float peak=0;
            for(int i=0;i<spread.Length;i++)
                peak=Mathf.Max(peak,Mathf.Abs(spread[i]-spread[(i+1)%spread.Length]));
            Debug.Log($"SUNDAY_CONTINUITY {name} maxChange={peak:F5}");
            Check(peak<.095f && checkedPairs>=52 && wrong==0 && r<-.96f && contacts>=16 && lowest>-.003f,"Uneven run: "+name);
        }
    }

    static void ReviewRun(Camera cam,StudentRig[] rigs)
    {
        string dir=Path.GetFullPath("QA/SundayStride");
        Directory.CreateDirectory(dir);
        var loops=rigs.Select(r=>r.GetComponentInChildren<VertexLoop>(true)).ToArray();
        var metrics=rigs.Select(r=>new Measure(r.GetComponent<SkinnedMeshRenderer>().sharedMesh)).ToArray();
        var log=new System.Collections.Generic.List<string>{"model,frame,handDiffZ_m,ankleDiffZ_m,sole1_m,sole2_m"};
        for(int j=0;j<2;j++)
        {
            rigs[j].GetComponent<SkinnedMeshRenderer>().enabled=false;
            rigs[j].transform.localPosition=Vector3.right*(j==0?-.525f:.58f);
            rigs[j].transform.localRotation=Quaternion.Euler(0,73,0);
        }
        for(int i=0;i<60;i++)
        {
            for(int j=0;j<2;j++)
            {
                loops[j].Display(Mathf.Repeat(i/60f+.5f*j,1),true);
                var v=loops[j].GetComponent<MeshFilter>().sharedMesh.vertices;
                log.Add(metrics[j].Read(v,i,rigs[j].name));
            }
            if(!FitReview)Snapshot(cam,Path.Combine(dir,"frame"+i.ToString("000")),1280,900,.812f,1.786f,.025f);
        }
        File.WriteAllLines(Path.Combine(dir,"measurements.csv"),log);
        for(int i=0;i<2;i++)metrics[i].Verify(rigs[i].name);
    }

    static void Snapshot(Camera cam,string name,int w,int h,float center,float height,float pitch)
    {
        // The editor does not advance a frame between these poses.
        var skins=cam.transform.parent.GetComponentsInChildren<SkinnedMeshRenderer>().Where(s=>s.enabled).ToArray();
        var baked=new Mesh[skins.Length];
        var snapshots=new GameObject[skins.Length];
        for(int i=0;i<skins.Length;i++)
        {
            var skin=skins[i];
            var image=snapshots[i]=new GameObject("Baked pose");
            image.layer=30;
            image.transform.SetParent(skin.transform,false);
            var mesh=baked[i]=new Mesh();
            skin.BakeMesh(mesh);
            image.AddComponent<MeshFilter>().sharedMesh=mesh;
            image.AddComponent<MeshRenderer>().sharedMaterial=skin.sharedMaterial;
            skin.enabled=false;
        }
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var before=RenderTexture.active;
        var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
        try
        {
            float z=cam.transform.parent.GetChild(0).localPosition.z;
            cam.transform.position=new Vector3(0,center+pitch*4,z-4);
            cam.transform.LookAt(new Vector3(0,center,z));
            cam.orthographicSize=height/2;
            cam.targetTexture=rt;
            if(FitReview)cam.aspect=(float)w/h;
            cam.Render();
            RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,w,h),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(ImageFolder,name+".png"),tex.EncodeToPNG());
        }
        finally
        {
            cam.targetTexture=null;
            RenderTexture.active=before;
            Object.DestroyImmediate(tex);
            RenderTexture.ReleaseTemporary(rt);
            for(int i=0;i<skins.Length;i++)
            {
                skins[i].enabled=true;
                Object.DestroyImmediate(snapshots[i]);
                Object.DestroyImmediate(baked[i]);
            }
        }
    }
}
