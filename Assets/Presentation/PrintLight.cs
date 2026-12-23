using UnityEngine;

namespace Starfall
{
    [RequireComponent(typeof(Camera))]
    public sealed class PrintLight : MonoBehaviour
    {
        Material ink;
        void Awake()
        {
            var shader = Resources.Load<Shader>("Ink");
            if (!shader || !shader.isSupported)
            {
                enabled = false;
                return;
            }

            ink = new Material(shader)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
        }

        public void UseColorEdges()
        {
            if (!ink) return;
            ink.EnableKeyword("COLOR_EDGES");
            GetComponent<Camera>().depthTextureMode &= ~DepthTextureMode.Depth;
        }

        void OnRenderImage(RenderTexture input, RenderTexture output)
        {
            Graphics.Blit(input, output, ink);
        }

        void OnDestroy()
        {
            if (ink)
                Destroy(ink);
        }
    }
}
