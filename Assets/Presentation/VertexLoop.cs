using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
namespace Starfall
{
    // The running surface is baked in model space. GPU interpolation updates
    // the actual vertex stream, including the outline, depth and shadow passes.
    public sealed class VertexLoop : MonoBehaviour
    {
        Mesh clip,live,transition;
        System.Collections.Generic.List<V> walk,walkNormals;
        MeshRenderer view;
        V[] a,b,na,nb,xyz,norm;
        int previous=-1;
        bool usingSprint;
        public bool Active=>view && view.enabled && usingSprint;
        public bool StreamsWalk=>body!=null;
        public void RefreshFace()
        {
            if(StreamsWalk && view.enabled && !usingSprint)Evaluate(0,0,walker,0);
        }
        public void Setup(Mesh source,Material material)
        {
            clip=source;
            gameObject.AddComponent<MeshFilter>().sharedMesh=clip;
            view=gameObject.AddComponent<MeshRenderer>();
            view.sharedMaterial=material;
            view.enabled=false;
        }
        ComputeShader player;
        ComputeBuffer frames,body;
        Transform[] joints;
        Matrix4x4[] bind,poses;
        // Match BodyPoint in StrideStream.compute. Store only immutable source
        // attributes, never a baked copy of the current pose.
        struct BodyPoint
        {
            public Vector4 position,normal;
            public int a,b,c,d;
            public Vector4 weights,blink,smile;
        }
        public void Connect(SkinnedMeshRenderer source,Transform[] bones)
        {
            walker=source;
            joints=bones;
        }
        SkinnedMeshRenderer walker;
        void PrepareHandoff()
        {
            var src=walker.sharedMesh;
            bind=src.bindposes;
            poses=new Matrix4x4[bind.Length];
            var points=new BodyPoint[src.vertexCount];
            var p=src.vertices;
            var n=src.normals;
            var w=src.boneWeights;
            src.GetBlendShapeFrameVertices(0,0,a,null,null);
            src.GetBlendShapeFrameVertices(1,0,na,null,null);
            for(int i=0;i<p.Length;i++)
            {
                var b=w[i];
                points[i]=new BodyPoint {
                    position=new Vector4(p[i].x,p[i].y,p[i].z,1),
                    normal=n[i],a=b.boneIndex0,b=b.boneIndex1,c=b.boneIndex2,d=b.boneIndex3,
                    weights=new Vector4(b.weight0,b.weight1,b.weight2,b.weight3),blink=a[i],smile=na[i]
                };
            }
            body=new ComputeBuffer(points.Length,96);
            body.SetData(points);
        }
        void SetWalkPose(int kernel)
        {
            var local=walker.transform.worldToLocalMatrix;
            for(int i=0;i<joints.Length;i++)poses[i]=local*joints[i].localToWorldMatrix*bind[i];
            // Keep joint transforms in constants. Updating a shared structured
            // buffer here can wait for the GPU to finish earlier frames.
            player.SetMatrixArray("Pose",poses);
            player.SetBuffer(kernel,"Body",body);
            player.SetVector("Expression",new Vector4(walker.GetBlendShapeWeight(0)*.01f,
                walker.GetBlendShapeWeight(1)*.01f,0,0));
        }
        GraphicsBuffer output;
        int sprintKernel, blendKernel;
        public Mesh Clip => clip;
        public bool Accelerated => output!=null;

        public void Prepare(bool software=false)
        {
            if(live)return;
            live=new Mesh{name="Stride stream",indexFormat=clip.indexFormat};
            live.vertexBufferTarget |= GraphicsBuffer.Target.Raw;
            live.vertices=clip.vertices;
            live.normals=clip.normals;
            live.colors32=clip.colors32;
            live.uv2=clip.uv2;
            live.triangles=clip.triangles;
            live.bounds=new Bounds(V.up*.84f,new V(1.65f,2.4f,2));
            GetComponent<MeshFilter>().sharedMesh=live;
            int size=live.vertexCount;
            a=new V[size];na=new V[size];
            if(!software && Application.isPlaying && SystemInfo.supportsComputeShaders && SystemInfo.graphicsShaderLevel>=50)
            {
                player=Resources.Load<ComputeShader>("StrideStream");
                if(player && player.HasKernel("Sprint") && player.HasKernel("Blend"))
                {
                    sprintKernel=player.FindKernel("Sprint");
                    blendKernel=player.FindKernel("Blend");
                    frames=new ComputeBuffer(2*size*clip.blendShapeCount,12);
                    for(int k=0;k<clip.blendShapeCount;k++)
                    {
                        clip.GetBlendShapeFrameVertices(k,0,a,na,null);
                        frames.SetData(a,0,2*k*size,size);
                        frames.SetData(na,0,(2*k+1)*size,size);
                    }
                    output=live.GetVertexBuffer(0);
                    if(walker && walker.sharedMesh.vertexCount==size && walker.sharedMesh.blendShapeCount>=2 && joints.Length==17 && walker.sharedMesh.bindposeCount==17)
                    {
                        PrepareHandoff();
                        // Prime both kernels before the first in-game acceleration.
                        Evaluate(0,0,walker,0);
                        Evaluate(0,0,null,1);
                    }
                    a=na=null;
                    return;
                }
            }
            live.MarkDynamic();
            b=new V[size];nb=new V[size];xyz=new V[size];norm=new V[size];
        }

        readonly int[] layout=new int[4];
        void Layout(ComputeShader shader,string property,Mesh mesh)
        {
            layout[0]=mesh.GetVertexBufferStride(0);
            layout[1]=mesh.GetVertexAttributeOffset(VertexAttribute.Position);
            layout[2]=mesh.GetVertexAttributeOffset(VertexAttribute.Normal);
            layout[3]=mesh.vertexCount;
            shader.SetInts(property,layout);
        }

        void Evaluate(int frame,float fraction,SkinnedMeshRenderer from,float mix)
        {
            bool blend=from && mix<1 && body!=null;
            int kernel=blend ? blendKernel : sprintKernel;
            if(blend)
            {
                SetWalkPose(kernel);
                player.SetFloat("Mix",mix);
            }
            Layout(player,"Layout",live);
            player.SetBuffer(kernel,"Output",output);
            player.SetBuffer(kernel,"Frames",frames);
            int count=clip.blendShapeCount;
            for(int k=0;k<4;k++)layout[k]=2*live.vertexCount*((frame+count+k-1)%count);
            player.SetInts("Samples",layout);
            player.SetFloat("Fraction",fraction);
            player.Dispatch(kernel,(live.vertexCount+127)/128,1,1);
        }

        public void Display(float phase,bool active,SkinnedMeshRenderer from=null,float mix=1)
        {
            usingSprint=active && mix>0;
            view.enabled=active;
            if(!active)return;
            if(!live)Prepare();
            int count=clip.blendShapeCount;
            float t=phase*count;
            // Use the same rounded sample for the frame and its fraction. Near
            // integer times Mono can otherwise mix a truncated extended-precision
            // index with the fraction of an already rounded float.
            int whole=Mathf.FloorToInt(t+.00001f);
            int frame=whole%count;
            float f=Mathf.Clamp01(t-whole);
            if(Accelerated)
            {
                Evaluate(frame,f,from,mix);
                return;
            }
            if(previous!=frame)
            {
                if(previous>=0 && frame==(previous+1)%count)
                {
                    var tmp=a;a=b;b=tmp;tmp=na;na=nb;nb=tmp;
                }
                else clip.GetBlendShapeFrameVertices(frame,0,a,na,null);
                clip.GetBlendShapeFrameVertices((frame+1)%count,0,b,nb,null);
                previous=frame;
            }
            for(int j=0;j<xyz.Length;j++)
            {
                xyz[j]=V.LerpUnclamped(a[j],b[j],f);
                norm[j]=V.LerpUnclamped(na[j],nb[j],f);
            }
            // The two meshes use identical vertex order. Bake the live walk pose
            // only during the short handoff. No second DrawCall or ghost limbs.
            if(from && mix<1 && from.sharedMesh.vertexCount==xyz.Length)
            {
                if(!transition)
                {
                    transition=new Mesh {name="Walk transition",indexFormat=live.indexFormat};
                    transition.MarkDynamic();
                    walk=new System.Collections.Generic.List<V>(xyz.Length);
                    walkNormals=new System.Collections.Generic.List<V>(xyz.Length);
                }
                from.BakeMesh(transition);
                transition.GetVertices(walk);
                transition.GetNormals(walkNormals);
                for(int j=0;j<xyz.Length;j++)
                {
                    xyz[j]=V.LerpUnclamped(walk[j],xyz[j],mix);
                    norm[j]=V.LerpUnclamped(walkNormals[j],norm[j],mix);
                }
            }
            live.SetVertices(xyz,0,xyz.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
            live.SetNormals(norm);
        }
        void OnDestroy()
        {
            output?.Dispose();
            frames?.Release();
            body?.Release();
            if(Application.isPlaying){if(live)Destroy(live);if(transition)Destroy(transition);}
            else {if(live)DestroyImmediate(live);if(transition)DestroyImmediate(transition);}
        }
    }
}
