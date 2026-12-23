using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Starfall
{
    public static class ParkLayout
    {
        public static readonly V SwingShift = P(-30,6), ShipShift = P(17,29), CafeShift = P(27,3);
        public const float DriveX=7.28f,DriveZ=5.89f;
        public const float AxleHeight = 18.17f;
        public const float WestEast = 93, North = 98, South = -54;
        public const int SwingId=17;
        public const int PonyCount = 8;
        public const int CabinCount = 10;
        public const int WorldCount = 2;
        public static V P(float x, float z, float y = 0) => new V(x, y, z);
        public static readonly string[] names =
        {
            "旋转木马",
            "双人大头贴",
            "云霄飞车",
            "跳楼机",
            "碰碰车",
            "兔子鬼屋",
            "摩天轮",
            "疏散门",
            "发箍商店",
            "抓娃娃",
            "套圈",
            "投篮",
            "棉花糖",
            "售货机",
            "许愿池",
            "广播室",
            "导览牌",
            "旋转飞椅"
        };
        public static readonly V[] sites =
        {
            P(0, -7),
            P(-18, -17),
            P(-47, 43),
            P(43, 31),
            P(53, -6, .39f),
            P(2, 54),
            P(-32, 79),
            P(23, -36),
            P(-18, -26),
            P(-20, -8),
            P(-20, 1),
            P(-20, 10),
            P(18, -17),
            P(18, -26),
            P(20, 1),
            P(20, -8),
            P(20, 10),
            P(-49.47f,9)+SwingShift
        };
        public static readonly V Corridor = P(0, 260);
        public static V Spawn(int id) => P(id == 0 ? -1 : 1, -21.5f);
        public static V Offset(int w) => P(w * 380, 0);
        static readonly float[] approach =
        {
            -7.27f,
            -3.82f,
            14.45f,
            -5.14f,
            -9.87f,
            -9.2f,
            -8.1f,
            2.15f
        };
        public static V Door(int id) => P(sites[id].x, sites[id].z + (id < 8 ? approach[id] : id==SwingId ? -12f : -3.14f));
        public const float Deck=2.62f;
        public static V Berth => sites[2]+P(0,2.05f,Deck);
        public static readonly V[] Machines={P(4,-42),P(-4,-42)};
        public static readonly V Plaza=P(0,-46), Gate=P(0,-36), Swings=sites[SwingId], Ship=P(27,43.5f)+ShipShift;
        public static readonly V[] Service={P(-22,24),P(66,43),P(4,85),P(-68,-21)};
        public const float PonyFence=8.12f;
        public static V Stalls(V p)
        {
            int j=Clamp(RoundToInt((p.z+25)/7),0,4);
            return p+P(Sign(p.x)*6,-1+2*j);
        }
        public static bool Admission(int id) => id>=0 && id<=6 || id==SwingId;
        public static Transform Obj(string label, V position, Transform parent = null)
        {
            Transform node = new GameObject(label).transform;
            node.SetParent(parent, false);
            node.localPosition = position;
            return node;
        }

        public static V Bench(int side, int z) => P(7.04f * side, z + .69f);
        public static V Obstacle(int index) => P(index % 2 == 0 ? -1.72f : 1.72f, 62 + index * 5);
        public static V SeatOffset(int ride, int player)
        {
            if(ride==SwingId)return SkyChairs.RiderOrigin(player);
            if (ride == 0)
                return P(0, .196f, .675f);
            if (ride == 4)
                return P(0, .102f, -.165f);
            float side = player == 0 ? -1 : 1;
            if (ride == 6)
                return P(side * .342f, .096f, -.198f);
            return P(side * .335f, .102f, -.165f);
        }
    }
}
