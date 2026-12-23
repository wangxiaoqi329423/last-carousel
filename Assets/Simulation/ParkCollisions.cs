using UnityEngine;

namespace Starfall
{
    // A stationary surface is either present in both rendering and physics,
    // or absent from both. Refreshing a model also replaces its collision.
    public static class ParkCollisions
    {
        public static void Fit(Transform mount)
        {
            foreach(var part in mount.GetComponentsInChildren<MeshFilter>(true))
            {
                if(!part.sharedMesh || part.name=="Canopy spindle" || part.name=="Pendulum" ||
                   part.name.Contains("~Rotor") || part.name=="Landscape~Grass@" ||
                   part.name.StartsWith("Landscape@rusty_metal_")) continue;
                var renderer=part.GetComponent<MeshRenderer>();
                if(!renderer || !renderer.enabled)continue;
                var solid=part.gameObject.AddComponent<MeshCollider>();
                solid.sharedMesh=part.sharedMesh;
            }
        }
    }
}
