using System.Collections.Generic;
using UnityEngine;
using static Starfall.ParkLayout;

namespace Starfall
{
    // Every replaceable child is owned by a binding. The anchor and all its other children survive Refresh.
    public sealed class ModelPresenter : System.IDisposable
    {
        sealed class Binding
        {
            public ModelKey key;
            public Appearance era;
            public Transform anchor, headband;
            public Mesh fallback;
            public GameObject view, trim;
            public bool custom;
        }

        readonly List<Binding> bindings = new List<Binding>();
        readonly HashSet<Mesh> generated = new HashSet<Mesh>();
        readonly Promenade artLibrary = new Promenade();
        readonly LegacyArt legacy = new LegacyArt();
        internal readonly Material Structural=new Material(Resources.Load<Shader>("Silhouette"));
        internal Mesh SkyMesh(int variant)=>artLibrary.SkyMesh(variant);
        internal Mesh Cube => legacy.cube;

        public void AnimateScenery(float time) => artLibrary.Animate(time);
        ModelCatalog catalog;
        public ModelPresenter(ModelCatalog catalog)
        {
            this.catalog = catalog;
        }

        internal void Own(Mesh mesh) => generated.Add(mesh);
        public void Attach(Transform anchor, ModelKey key, Appearance era, Mesh fallback = null)
        {
            var binding = new Binding
            {
                key = key,
                era = era,
                anchor = anchor,
                fallback = fallback
            };
            bindings.Add(binding);
            Draw(binding);
        }

        public Transform AttachPlayer(Transform pivot, int index, bool hat, bool temporary = false)
        {
            var ears = Obj("Headband socket", Vector3.zero, pivot);
            var actor = new Binding
            {
                key = index == 0 ? ModelKey.PlayerA : ModelKey.PlayerB,
                anchor = pivot,
                headband = ears
            };
            var accessory = new Binding
            {
                key = ModelKey.Headband,
                anchor = ears
            };
            if (!temporary)
            {
                bindings.Add(actor);
                bindings.Add(accessory);
            }

            Draw(actor);
            Draw(accessory);
            if (!temporary)
                SetLayer(pivot, 12 + index);
            ears.gameObject.SetActive(hat);
            return ears;
        }

        // Decorative skins share the lifetime of the imported model and hide on prefab swaps.
        internal void BindTrim(ModelKey key, Transform anchor, GameObject trim)
        {
            var binding=bindings.Find(b=>b.key==key && b.anchor==anchor);
            if(binding==null)throw new System.InvalidOperationException("Unbound trim "+key);
            binding.trim=trim;
            trim.SetActive(!binding.custom);
        }

        void Draw(Binding item)
        {
            Mount(item);
            switch(item.key)
            {
                case ModelKey.Landscape: case ModelKey.Stall: case ModelKey.PhotoBooth:
                case ModelKey.Fountain: case ModelKey.Manor: case ModelKey.Cafe:
                case ModelKey.Arena: case ModelKey.Ship: case ModelKey.Swings:
                case ModelKey.Track: case ModelKey.Tower: case ModelKey.WheelSupports:
                case ModelKey.ExitGate: case ModelKey.Carousel: case ModelKey.Corridor:
                    ParkCollisions.Fit(item.view.transform);
                    break;
            }
        }

        void Mount(Binding item)
        {
            if (item.view)
            {
                item.view.SetActive(false);
                Object.Destroy(item.view);
            }

            var entry = catalog ? catalog.Resolve(item.key, item.era) : null;
            if (entry != null)
            {
                var reason = ModelCatalog.InvalidReason(entry);
                if (reason != null)
                {
                    Debug.LogWarning(item.key + " 使用默认模型。 " + reason);
                    entry = null;
                }
            }

            item.custom=entry!=null;
            if(item.trim)item.trim.SetActive(!item.custom);
            if (item.headband)
                item.headband.localPosition = entry != null ? entry.headband : Vector3.up * (item.key == ModelKey.PlayerA ? 1.635f : 1.60f);
            // A separate alignment node preserves the authored prefab root transform and rig.
            var mount = Obj("View " + item.key, Vector3.zero, item.anchor);
            item.view = mount.gameObject;
            if (entry != null)
            {
                mount.localPosition = entry.position;
                mount.localRotation = Quaternion.Euler(entry.rotation);
                mount.localScale = entry.scale;
                var art = Object.Instantiate(entry.prefab, mount, false);
                foreach (var animator in art.GetComponentsInChildren<Animator>(true))
                    animator.applyRootMotion = false;
                art.SetActive(true);
                return;
            }

            if (item.key!=ModelKey.Track && artLibrary.Mount(mount, item.key, item.era))
                return;
            if (item.key==ModelKey.PlayerA || item.key==ModelKey.PlayerB)
                throw new System.InvalidOperationException("Missing Sunday mesh for " + item.key);
            item.view.AddComponent<MeshFilter>().sharedMesh = item.fallback ? item.fallback : legacy.Get(item.key);
            item.view.AddComponent<MeshRenderer>().sharedMaterial = item.key==ModelKey.Track ? Structural : legacy.MaterialFor(item.key);
        }

        static void SetLayer(Transform root, int layer)
        {
            root.gameObject.layer = layer;
            foreach (Transform child in root)
                SetLayer(child, layer);
        }

        public void Refresh(ModelCatalog source)
        {
            catalog = source;
            bindings.RemoveAll(b => !b.anchor);
            foreach (var binding in bindings)
            {
                Draw(binding);
                if (binding.anchor.gameObject.layer >= 12)
                    SetLayer(binding.view.transform, binding.anchor.gameObject.layer);
            }
        }

        public void Dispose()
        {
            bindings.Clear();
            foreach (var mesh in generated)
                Object.Destroy(mesh);
            artLibrary.Dispose();
            legacy.Dispose();
            Object.Destroy(Structural);
        }
    }
}
