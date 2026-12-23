using UnityEngine;
using static Starfall.ParkLayout;
using V = UnityEngine.Vector3;

namespace Starfall
{
    // Disabling a relay disables both its visible beams and their colliders.
    public sealed class RelayLights : System.IDisposable
    {
        readonly GameObject[] curtains = new GameObject[2], knocks = new GameObject[3];
        readonly GameObject pulse;
        readonly Renderer[] pads = new Renderer[2];
        readonly Material red, mint, gold;
        readonly Transform root;
        public RelayLights(Transform origin)
        {
            root = Obj("Relay indicators", V.zero, origin);
            var shader = Resources.Load<Shader>("Signal");
            Material Lamp(Color color) => new Material(shader)
            {
                color = color
            };
            red = Lamp(new Color(1, .245f, .29f));
            mint = Lamp(new Color(.26f, .96f, .854f));
            gold = Lamp(new Color(1, .706f, .29f));
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var cube = tmp.GetComponent<MeshFilter>().sharedMesh;
            tmp.SetActive(false);
            Object.Destroy(tmp);
            Renderer Strip(Transform parent, V p, V size, Material mat)
            {
                var bar = Obj("Signal", p, parent);
                bar.localScale = size;
                bar.gameObject.AddComponent<MeshFilter>().sharedMesh = cube;
                var renderer = bar.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = mat;
                return renderer;
            }

            for (int j = 0; j < 2; j++)
            {
                var curtain = Obj("Latch " + j, Corridor + P(0, j == 0 ? LinkPuzzle.GateOne : LinkPuzzle.GateTwo), root);
                curtains[j] = curtain.gameObject;
                for (int k = 0; k < 6; k++)
                    RelayDoors.Bind(Strip(curtain,V.up*(.27f+k*.43f),new V(7.8f,.048f,.063f),red));
                pads[j] = Strip(root, sites[4] + P(j == 0 ? -3 : 3, 1, .093f), new V(1.68f, .038f, 1.68f), red);
            }

            var trail = Obj("Guide lights", Corridor, root);
            pulse = trail.gameObject;
            foreach (int s in new[]
            {
                -1,
                1
            }

            )
                Strip(trail, P(s * 3.73f, 66, .65f), new V(.067f, .09f, 31), mint);
            for (int j = 0; j < 3; j++)
                knocks[j] = Strip(root, sites[7] + P(j * .58f - .58f, -.276f, 2.78f), new V(.32f, .32f, .08f), gold).gameObject;
        }

        public void Apply(int open, bool driving, bool power, int side, bool helping, int taps)
        {
            for (int j = 0; j < 2; j++)
            {
                curtains[j].SetActive(j >= open);
                pads[j].gameObject.SetActive(driving);
                if (driving)
                    pads[j].sharedMaterial = (j == 0) == (side < 0) ? (power ? mint : j == 0 ? gold : red) : red;
            }

            for (int j = 0; j < 3; j++)
                knocks[j].SetActive(taps > j);
            pulse.SetActive(helping);
        }

        public void Dispose()
        {
            Object.Destroy(red);
            Object.Destroy(mint);
            Object.Destroy(gold);
        }
    }
}
