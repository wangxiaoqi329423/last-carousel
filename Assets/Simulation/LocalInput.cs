using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
using static Starfall.ParkLayout;

namespace Starfall
{
    public static class LocalInput
    {
        static readonly int[] Buttons =
        {
            0,
            1,
            2,
            3,
            4,
            5,
            7
        };
        static readonly KeyCode[, ] Keys =
        {
            {
                KeyCode.E,
                KeyCode.F,
                KeyCode.Q,
                KeyCode.R,
                KeyCode.T,
                KeyCode.G,
                KeyCode.Tab
            },
            {
                KeyCode.Return,
                KeyCode.RightShift,
                KeyCode.RightControl,
                KeyCode.Backspace,
                KeyCode.Slash,
                KeyCode.Period,
                KeyCode.M
            }
        };
        public static bool Button(int player, int input, bool hold)
        {
            var pad = (KeyCode)((int)KeyCode.Joystick1Button0 + 20 * player + Buttons[input]);
            var key = Keys[player, input];
            return hold ? Input.GetKey(key) || Input.GetKey(pad) : Input.GetKeyDown(key) || Input.GetKeyDown(pad);
        }

        static int Axis(KeyCode a, KeyCode b) => (Input.GetKey(a) ? 1 : 0) - (Input.GetKey(b) ? 1 : 0);
        public static Vector2 Movement(int i)
        {
            var key = i == 0 ? new Vector2(Axis(KeyCode.D, KeyCode.A), Axis(KeyCode.W, KeyCode.S)) : new Vector2(Axis(KeyCode.RightArrow, KeyCode.LeftArrow), Axis(KeyCode.UpArrow, KeyCode.DownArrow));
            var pad = i == 0 ? new Vector2(Input.GetAxisRaw("Pad1-0"), -Input.GetAxisRaw("Pad1-1")) : new Vector2(Input.GetAxisRaw("Pad2-0"), -Input.GetAxisRaw("Pad2-1"));
            return Vector2.ClampMagnitude(key + pad, 1);
        }

        public static bool Jog(int i) => Input.GetKey(i == 0 ? KeyCode.LeftShift : KeyCode.RightAlt) || Input.GetKey(i == 0 ? KeyCode.Joystick1Button8 : KeyCode.Joystick2Button8);
        public static void Look(Guest g, float dt, bool pointer)
        {
            int id = g.InputIndex;
            float x = Input.GetAxisRaw(id == 0 ? "Pad1-3" : "Pad2-3") * 135 * dt;
            float y = Input.GetAxisRaw(id == 0 ? "Pad1-4" : "Pad2-4") * 95 * dt;
            if (id == 0 && pointer)
            {
                x += Clamp(Input.GetAxisRaw("Mouse X") * 2.15f, -48, 48);
                y -= Clamp(Input.GetAxisRaw("Mouse Y") * 1.62f, -26, 26);
                g.orbitRadius = Clamp(g.orbitRadius - Input.mouseScrollDelta.y * .23f, 1.65f, 5.3f);
            }

            if (id == 1)
                x += Axis(KeyCode.PageDown, KeyCode.PageUp) * 106 * dt;
            RotateView(g, x, y);
        }

        public static void RotateView(Guest g, float x, float y)
        {
            g.yaw = Repeat(g.yaw + x, 360);
            g.pitch = Clamp(g.pitch + y, -26, 53);
        }
    }
}
