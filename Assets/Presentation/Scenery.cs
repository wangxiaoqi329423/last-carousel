using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    // Authored and procedural structures use the rendered surfaces for contact.
    public sealed partial class Scenery
    {
        readonly ModelPresenter views;
        readonly Appearance era;
        readonly RideRig l;
        readonly List<CombineInstance> batch = new List<CombineInstance>();
        readonly Dictionary<int, Mesh> blocks = new Dictionary<int, Mesh>();
        const int teal = 0x238f98, gold = 0xf5ae50, ink = 0x202039, bulb = 0xfff694, red = 0xc33d50, ivory = 0xffe8c0;
        public Scenery(ModelPresenter views, RideRig rig, int world)
        {
            this.views = views;
            l = rig;
            era = world == 0 ? Appearance.Ruins : Appearance.Festival;
            Build(world);
        }

        Transform Prop(ModelKey key, V position)
        {
            var pivot = Obj(key.ToString(), position, l.origin);
            views.Attach(pivot, key, era);
            return pivot;
        }

        Transform Bake(ModelKey key, V origin, Transform parent, bool local = false)
        {
            var mesh = new Mesh
            {
                name = key.ToString(),
                indexFormat = UnityEngine.Rendering.IndexFormat.UInt32
            };
            views.Own(mesh);
            var anchor = Obj(key.ToString(), origin, parent);
            // Most legacy batches were authored in world coordinates. Rebase once onto a local pivot.
            if (!local)
            {
                var inverse = anchor.worldToLocalMatrix;
                for (int j = 0; j < batch.Count; j++)
                {
                    var instance = batch[j];
                    instance.transform = inverse * instance.transform;
                    batch[j] = instance;
                }
            }

            mesh.CombineMeshes(batch.ToArray());
            batch.Clear();
            if(key==ModelKey.Track)
            {
                var tint=mesh.colors32;
                for(int k=0;k<tint.Length;k++)tint[k].a=0;
                mesh.colors32=tint;
            }
            views.Attach(anchor, key, era, mesh);
            return anchor;
        }

        Mesh Block(int c)
        {
            if (!blocks.ContainsKey(c))
            {
                var m = Object.Instantiate(views.Cube);
                views.Own(m);
                var a = new Color32[m.vertexCount];
                for (int i = 0; i < a.Length; i++)
                    a[i] = new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 0);
                m.colors32 = a;
                blocks[c] = m;
            }

            return blocks[c];
        }

        void Tile(V p, V d, int c, Quaternion q = default)
        {
            batch.Add(new CombineInstance { mesh = Block(c), transform = Matrix4x4.TRS(p, q == default ? Quaternion.identity : q, d) });
        }

        void Beam(V a, V b, float r, int c) => Tile((a + b) / 2, new V(r, r, V.Distance(a, b)), c, Quaternion.LookRotation(b - a));
        void FitChairs()
        {
            void Fit(Transform frame,Mesh mesh)
            {
                frame.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                frame.gameObject.AddComponent<MeshRenderer>().sharedMaterial=views.Structural;
            }
            var fly=l.flying;
            Fit(fly.hub,views.SkyMesh(-1));
            // The inner sleeve slides into the existing stationary column.
            for(int k=0;k<12;k++)
            {
                var tilt=Quaternion.Euler(0,k*30,0);
                var plate=Obj("Hydraulic sleeve",V.up*8.37f+tilt*V.forward*.91f,fly.hub);
                plate.localRotation=tilt;
                plate.localScale=new V(.51f,3.25f,.106f);
                Fit(plate,Block(k%2==0?teal:walnut));
                var band=Obj("Collar",V.up*8.88f+tilt*V.forward*.997f,fly.hub);
                band.localRotation=tilt;
                band.localScale=new V(.54f,.19f,.129f);
                Fit(band,Block(gold));
            }
            for(int j=0;j<SkyChairs.Count;j++)
            {
                var sling=fly.hang[j];
                var frame=Obj("Sling",V.zero,fly.seats[j]);
                frame.localRotation=Quaternion.Euler(0,180,0);
                Fit(frame,views.SkyMesh(j%2));
                var step=Obj("Footboard",P(0,.472f,-.247f),frame);
                step.localScale=new V(.74f,.05f,.204f);
                Fit(step,Block(walnut));
                var bar=Obj("Lap bar",P(0,.317f,.40f),frame);
                bar.localScale=new V(.87f,.068f,.074f);
                Fit(bar,Block(gold));
                var pad=Obj("Restraint",P(0,.317f,.40f),frame);
                pad.localScale=new V(.51f,.103f,.115f);
                Fit(pad,Block(ink));
                for(int side=-1;side<=1;side+=2)
                {
                    float cable=SkyChairs.Drop-.835f;
                    var cord=Obj("Chain",P(side*.405f,0,-.5f*cable),sling);
                    cord.localScale=new V(.037f,cable+.015f,.037f);
                    cord.localRotation=Quaternion.Euler(0,0,.25f*side);
                    Fit(cord,Block(ink));
                }
            }
        }
        void Build(int w)
        {
            V o = l.center;
            var area = l.origin;
            Transform landscape=null;
            foreach (var key in new[]
            {
                ModelKey.Landscape,
                ModelKey.Fountain,
                ModelKey.Swings,
                ModelKey.Ship,
                ModelKey.Cafe,
                ModelKey.Stall
            }

            )
            {
                var prop=Prop(key, key==ModelKey.Swings ? SwingShift : key==ModelKey.Ship ? ShipShift : key==ModelKey.Cafe ? CafeShift : V.zero);
                if(key==ModelKey.Landscape)landscape=prop;
            }
            var booth=Prop(ModelKey.PhotoBooth, sites[1]);
            FitChairs();
            BuildTrack();
            var towerAnchor=Prop(ModelKey.Tower, sites[3]);
            Prop(ModelKey.Arena, P(sites[4].x, sites[4].z));
            var manor=Prop(ModelKey.Manor, sites[5]);
            Prop(ModelKey.WheelSupports, sites[6]);
            views.Attach(l.carousel, ModelKey.Carousel, era);
            foreach (var pony in l.ponies)
                views.Attach(pony, ModelKey.Pony, era);
            foreach(var car in l.cars)views.Attach(car, ModelKey.CoasterCar, era);
            foreach(var link in l.drawbars)
            {
                link.gameObject.AddComponent<MeshFilter>().sharedMesh=Block(ink);
                link.gameObject.AddComponent<MeshRenderer>().sharedMaterial=views.Structural;
            }
            views.Attach(l.tower, ModelKey.LiftCar, era);
            views.Attach(l.buggy, ModelKey.BumperCar, era);
            views.Attach(l.buggy2, ModelKey.BumperCar, era);
            views.Attach(l.wheel, ModelKey.WheelRim, era);
            foreach (var cabin in l.cabins)
                views.Attach(cabin, ModelKey.Cabin, era);
            Grounds(o,w);
            FestivalDetail(o,landscape,manor);
            KeepsakeDetails(booth);
            LiftHardware(towerAnchor);
            AxleHardware();
            CabinDetails();
            ChairFittings();
            ExitArch(o + sites[7]);
            Bake(ModelKey.ExitGate, sites[7], area);
            V entry = o + Corridor + P(0, 58);
            views.Attach(l.ghost, ModelKey.Pursuer, era);
            Gallery(entry, w);
            Bake(ModelKey.Corridor, entry - o, area);
        }
    }
}
