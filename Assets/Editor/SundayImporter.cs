using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;
using System.IO;

[ScriptedImporter(8, "sunday")]
public sealed class SundayImporter : ScriptedImporter
{
    static Vector3 ReadVector(BinaryReader r) => new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());

    public override void OnImportAsset(AssetImportContext ctx)
    {
        using(var r=new BinaryReader(File.OpenRead(ctx.assetPath)))
        {
            if(r.ReadUInt32()!=0x31594453) throw new InvalidDataException("Expected SDY1");
            int count=r.ReadInt32(),size=r.ReadInt32();
            if(count<=0 || size<=0 || size%3!=0 || r.BaseStream.Length!=216L+98L*count+4L*size)
                throw new InvalidDataException("Sunday vertex/index stream length mismatch");
            var id=Path.GetFileNameWithoutExtension(ctx.assetPath);
            var m=new Mesh{name=id,indexFormat=IndexFormat.UInt32};
            var bind=new Matrix4x4[17];
            for(int j=0;j<bind.Length;j++) bind[j]=Matrix4x4.Translate(-ReadVector(r));
            var vertices=new Vector3[count];
            var normals=new Vector3[count];
            var colors=new Color32[count];
            var parts=new Vector2[count];
            var weights=new BoneWeight[count];
            var morph=new Vector3[4][];
            var indices=new int[size];
            for(int k=0;k<4;k++)morph[k]=new Vector3[count];
            for(int j=0;j<count;j++)
            {
                vertices[j]=ReadVector(r);
                normals[j]=ReadVector(r);
                colors[j]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                parts[j]=new Vector2(r.ReadByte(),r.ReadByte());
                weights[j]=new BoneWeight {
                    boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),boneIndex2=r.ReadByte(),boneIndex3=r.ReadByte(),
                    weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()
                };
                for(int k=0;k<4;k++)morph[k][j]=ReadVector(r);
            }
            for(int j=0;j<size;j++) indices[j]=r.ReadInt32();
            m.vertices=vertices;
            m.normals=normals;
            m.colors32=colors;
            m.uv2=parts;
            m.triangles=indices;
            m.bindposes=bind;
            m.boneWeights=weights;
            m.RecalculateBounds();
            string[] names={"Blink","Smile","Grip","SeatedPleats"};
            for(int k=0;k<4;k++)m.AddBlendShapeFrame(names[k],100,morph[k],null,null);
            ctx.AddObjectToAsset("Body",m);
            ctx.SetMainObject(m);
            ctx.AddObjectToAsset("Sprint",SundayStride.Make(m));
        }
    }
}
