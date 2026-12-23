using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    public sealed class Guest
    {
        public int i, w, near = -1, ride = -1, pick, points, tries, score, panel, hat, style, reply;
        public Transform body, ears;
        public CharacterController cc;
        public Camera cam;
        public float beforeCoasterFov;
        public float pitch = 12f, cameraDistance = 3.55f;
        public float yaw, elapsed, toast, steer, shot;
        public string msg = "";
        public bool ready, lockIn, phone, map, album, first;
        public Vector2 stick, speed, ball;
        public V locomotion;
        public float orbitRadius = 3.5f;
        public V Home => Offset(w) + (ride == 5 ? Corridor : V.zero);
        public V At => cc.transform.position - Home;

        public bool pass, localBoarding;
        public int pony,terminal=-1,car=1;
        public V departure;
        public bool soloInput, automated;
        public int InputIndex => soloInput ? 0 : i;

        public bool Hit(int input, bool hold = false) => !automated && LocalInput.Button(InputIndex, input, hold);
        public void Say(string s, float time = 3)
        {
            msg = s;
            toast = time;
        }

        public void Warp(V p)
        {
            locomotion = V.zero;
            cc.enabled = false;
            cc.transform.position = Home + p + V.up * .12f;
            cc.enabled = true;
        }
    }
}
