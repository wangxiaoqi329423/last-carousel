using UnityEngine;

namespace Starfall
{
    public static class RelayDoors
    {
        // Each visible beam carries its own contact surface and switches off with it.
        public static void Bind(Renderer beam)
        {
            beam.gameObject.AddComponent<BoxCollider>();
        }
    }
}
