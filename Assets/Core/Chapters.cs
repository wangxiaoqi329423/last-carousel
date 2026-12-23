namespace Starfall
{
    public static partial class Chapters
    {
        public const int Last = 8;
        public static readonly int[] target =
        {
            0,
            2,
            3,
            4,
            5,
            1,
            6,
            7,
            0
        };
        public static readonly string[] titles =
        {
            "就一圈",
            "缺了个角的星星",
            "鱼尾巴",
            "七点四十二",
            "橘子汽水",
            "半条鱼",
            "别眨眼",
            "隔着门",
            "这回我坐前面"
        };
        public static readonly string[] goals =
        {
            "木马  ·  找到两张旧票上的座位，转一整圈",
            "过山车  ·  用 QQ 交换检票信息，接通两条轨道",
            "跳楼机  ·  B 先停，A 再对准另一层检修口",
            "碰碰车  ·  A 蓄电，B 接力，两边同时停稳",
            "兔子鬼屋  ·  交替点亮对方的门，跑到出口",
            "大头贴  ·  用取件单上的相框与姿势复拍",
            "摩天轮  ·  拼出底片上的舱号，到最高处找出口",
            "疏散门  ·  隔着门敲出你们的暗号，再一起拉门",
            "木马  ·  把第一次的座位对调，再坐一圈"
        };
        public static float Duration(int chapter) => chapter == 0 || chapter == Last ? 8 : chapter == 7 ? 3 : chapter == 6 ? .35f : .85f;
        public readonly struct Participant
        {
            public readonly int Ride, Pick;
            public readonly bool Ready, Locked, Holding;
            public readonly float Height;
            public Participant(int ride, int pick, bool ready, bool locked, bool holding, float height)
            {
                Ride = ride;
                Pick = pick;
                Ready = ready;
                Locked = locked;
                Holding = holding;
                Height = height;
            }
        }

        public static bool Satisfied(int chapter, Participant a, Participant b, LinkPuzzle link)
        {
            if (a.Ride != target[chapter] || b.Ride != target[chapter])
                return false;
            bool ready = a.Ready && b.Ready;
            switch (chapter)
            {
                case 0:
                    return ready && a.Pick == 0 && b.Pick == 1;
                case Last:
                    return ready && a.Pick == 1 && b.Pick == 0;
                case 1:
                    return ready && link.Exchanged && link.RouteFits(0, a.Pick) && link.RouteFits(1, b.Pick);
                case 2:
                    return a.Locked && b.Locked;
                case 3:
                    return link.Charged && a.Locked && b.Locked;
                case 4:
                    return a.Locked && b.Locked && link.AllGates;
                case 6:
                    return ready && a.Pick == LinkPuzzle.Cabin && b.Pick == LinkPuzzle.Cabin && a.Height > 26.7f && b.Height > 26.7f;
                case 7:
                    return link.Answered && a.Holding && b.Holding;
                default:
                    return false;
            }
        }
    }
}
