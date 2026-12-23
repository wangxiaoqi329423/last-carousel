namespace Starfall
{
    // Facts shared by the two timelines. No references to prefabs, physics or UI.
    public sealed class LinkPuzzle
    {
        public const int Cabin = 5; // zero based
        public const float ChargeTime = 1.5f;
        public const float GateOne = 65, GateTwo = 70;
        public int Sent { get; private set; }
        public int Knocks { get; private set; }
        public float Charge { get; private set; }

        readonly int[] gates = new int[2];
        public bool Exchanged => Sent == 3;
        public bool Charged => Charge >= ChargeTime;
        public bool Answered => Knocks == 3;
        public bool AllGates => gates[0] == 2 && gates[1] == 2;

        public int OpenCount(int i) => gates[i];
        public float NextGate(int i) => gates[i] == 0 ? GateOne : gates[i] == 1 ? GateTwo : float.PositiveInfinity;
        public bool Waiting(int i, float z) => z >= NextGate(i) - 1.65f;
        public bool HasSent(int i) => (Sent & (1 << i)) != 0;
        public void Relay(int i) => Sent |= 1 << i;
        public bool RouteFits(int i, int pick) => pick == (i == 0 ? 1 : 2);
        public static int Level(int i) => i == 0 ? 8 : 5;
        public static bool CanBrake(int i, float height, bool buddyLocked) => (i == 1 || buddyLocked) && System.Math.Abs(height - Level(i)) <= 1.0f;
        public static bool MatchesPrint(int frame, int poseA, int poseB) => frame == 1 && poseA == 2 && poseB == 1;
        public void Power(bool parked, float dt)
        {
            if (!Charged)
                Charge = parked ? System.Math.Min(ChargeTime, Charge + dt) : 0;
        }

        public bool Illuminate(int recipient, float z)
        {
            if (!Waiting(recipient, z) || gates[recipient] == 2)
                return false;
            gates[recipient]++;
            return true;
        }

        public bool Tap(int player)
        {
            if (Answered || player != (Knocks < 2 ? 1 : 0))
                return false;
            Knocks++;
            return true;
        }

        public static string Clue(int chapter, int player)
        {
            bool a = player == 0;
            switch (chapter)
            {
                case 0:
                    return a ? "我这张是一号。你坐我后面" : "二号归我，你可别抢";
                case 1:
                    return a ? "我看见月亮了。你那边选月亮" : "帮你问了检票员，你坐画小鱼那趟";
                case 2:
                    return a ? "你那扇窗在 5 米，你先停" : "你的是 8 米。等我停好了你再停";
                case 3:
                    return a ? "我在左边给你送电。你盯着右边那格" : "我把车开到右边了，等你那头通电";
                case 4:
                    return a ? "我到门口了，帮我开一下灯" : "黑得什么都看不见了。你那儿能开灯吗？";
                case 5:
                    return a ? "樱桃粉的框，右边那个往里靠" : "我这半张画了两颗樱桃。左边那个得歪头";
                case 6:
                    return a ? "我这角有 4 颗实心星，旁边还有个加号" : "我数了两遍，就 2 颗空心星。加上你的呢？";
                case 7:
                    return a ? "你敲两下，我回一下。然后一起拉" : "我先敲两下。你可得回我啊";
                default:
                    return a ? "这回我坐二号。你在前面" : "说好了啊，一号归我，你坐二号";
            }
        }
    }
}
