using UnityEngine;
using System.Collections.Generic;
using static Starfall.ParkLayout;

namespace Starfall
{
    // One imported mesh per attraction and texture. A catalog override still wins.
    internal sealed class Promenade : System.IDisposable
    {
        const string Folder="Promenade/";
        Transform ship;
        readonly Dictionary<string,Mesh> clips=new Dictionary<string,Mesh>();
        public void Animate(float time)
        {
            // The source vessel is already inclined by -19 degrees.
            if(ship)ship.localRotation=Quaternion.Euler(0,0,19+27.5f*Mathf.Sin(.795f*time));
        }
        readonly Dictionary<string,List<Mesh>> groups=new Dictionary<string,List<Mesh>>();
        readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
        readonly Shader shader=Resources.Load<Shader>("Silhouette");
        public Promenade()
        {
            Load("Sunday/PlayerA", Appearance.Shared);
            Load("Sunday/PlayerB", Appearance.Shared);
            Load("Embers",Appearance.Ruins);
            Load("Solstice",Appearance.Festival);
            Load("FairTrim",Appearance.Festival);
            Load("AshTrim",Appearance.Ruins);
        }
        void Load(string path,Appearance era)
        {
            string resource=path.StartsWith("Sunday/") ? path : Folder+path;
            foreach(var mesh in Resources.LoadAll<Mesh>(resource))
            {
                if(mesh.name.StartsWith("Run_")){clips[mesh.name.Substring(4)]=mesh;continue;}
                string key=era+"/"+mesh.name.Split('@')[0].Split('~')[0];
                if(!groups.TryGetValue(key,out var parts))groups[key]=parts=new List<Mesh>();
                parts.Add(mesh);
            }
        }
        public Mesh SkyMesh(int variant)
        {
            string key=Appearance.Festival+"/"+(variant<0?"Swings":"Sling"+variant);
            return groups[key].Find(m=>variant>=0 || m.name.Contains("~Rotor@"));
        }
        public bool Mount(Transform parent,ModelKey key,Appearance era)
        {
            if(key==ModelKey.Swings)era=Appearance.Festival;
            if(!groups.TryGetValue(era+"/"+key,out var parts))return false;
            bool player=key==ModelKey.PlayerA || key==ModelKey.PlayerB;
            if(key==ModelKey.PlayerB)parent.localScale=Vector3.one*.979f;
            Transform axle=null;
            foreach(var part in parts)
            {
                string tex=player ? "Sunday" : part.name.Split('@')[1];
                bool rotor=part.name.Contains("~Rotor@");
                if(rotor && key==ModelKey.Swings)continue;
                if(rotor && !axle)axle=ship=Obj("Pendulum",P(27,44,17.36f),parent);
                var node=Obj(part.name,Vector3.zero,rotor?axle:parent);
                if(!materials.TryGetValue(tex,out var mat))
                {
                    mat=materials[tex]=new Material(player ? Resources.Load<Shader>("Sunday/Weekend") : shader){name="Starfall / "+tex};
                    if(tex.Length!=0 && !player)mat.mainTexture=Resources.Load<Texture2D>(Folder+tex);
                    if(tex.StartsWith("cobble"))
                    {
                        mat.EnableKeyword("PAVING");
                        mat.SetTexture("_Relief",Resources.Load<Texture2D>(Folder+"CobbleRelief"));
                    }
                }
                if(player)
                {
                    var rig=node.gameObject.AddComponent<StudentRig>();
                    rig.Bind(part,mat,clips[part.name]);
                }
                else
                {
                    node.gameObject.AddComponent<MeshFilter>().sharedMesh=part;
                    node.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
                }
            }
            return true;
        }
        public void Dispose()
        {
            foreach(var mat in materials.Values)Object.Destroy(mat);
        }
    }
}
