namespace Starfall
{
    public static partial class Chapters
    {
        public enum Cue { None, Call, Answer, CallAndAnswer }

        public readonly struct StoryLine
        {
            public readonly int speaker;
            public readonly string text;
            public readonly bool inChat;
            public readonly Cue cue;
            public StoryLine(int character, string words, bool message = false, Cue sound = Cue.None)
            {
                speaker = character;
                text = words;
                inChat = message;
                cue = sound;
            }
        }

        static StoryLine Narrate(string words, Cue cue = Cue.None) => new StoryLine(-1, words, false, cue);
        static StoryLine SayA(string words) => new StoryLine(0, words);
        static StoryLine SayB(string words) => new StoryLine(1, words);
        static StoryLine ChatA(string words) => new StoryLine(0, words, true);
        static StoryLine ChatB(string words) => new StoryLine(1, words, true);

        // This exchange predates the opening scene. The two friends talk in person at the carousel.
        public static readonly StoryLine[] beforeEntry =
        {
            ChatB("我到了。你人呢"),
            ChatA("侧门。穿白鞋那个"),
            ChatB("你自己低头看看，你那鞋还白吗"),
        };

        public static readonly StoryLine[][] scenes =
        {
            new[]
            {
                Narrate("从侧门钻进来时，B 说她一点也不怕。\n走到旋转木马跟前，A 左边的袖子已经比右边长了一截。"),
                SayB("怎么不走了？"),
                SayA("我在等我左边这条袖子。"),
                SayB("松了松了。哎？你手里拿的什么？"),
                SayA("售票窗底下捡的。两张，连号。"),
                SayB("都关了十年了，票还比咱俩的学生证新。"),
                SayB("二号归我。一号掉红漆，你看我这一手。"),
                Narrate("B 在栏杆上敲了两下。A 低头看着票，拿钥匙回了一下。", Cue.CallAndAnswer),
                SayB("哎，你还记得啊。"),
                SayA("你坐我后面那三年，哪回借橡皮不是这么敲的？"),
                SayB("那今天借我点胆子呗。陪我坐一圈。"),
            },
            new[]
            {
                Narrate("木马转回原处。A 回头说了句「下去吧」。\n二号马还在一上一下地晃。上面没人。兜里的手机震了一下。"),
                ChatB("你在哪儿？我怎么到正门口了"),
                ChatA("站着别动。我给你打电话"),
                ChatB("打不了。相机也打不开，就剩个 QQ 能用"),
                ChatA("我这边也只能开 QQ。好友里只剩你了"),
                ChatB("等下，门口怎么这么多人？"),
                ChatA("我这儿一个人都没有。你抬头，能看见过山车吗？"),
                ChatB("看见了，站台顶上有颗星星。缺了个角"),
                ChatA("对。你到星星底下等我"),
            },
            new[]
            {
                Narrate("过山车进站了。值班室的玻璃上积着厚厚一层灰。\nA 看着那层灰一点点被抹开，先是个圈，再添一只眼睛。是条鱼。"),
                ChatA("尾巴又画到眼睛这头了"),
                ChatB("你看得见我？"),
                ChatA("看不见。就那条鱼。你看看值班室里那本挂历，哪年的？"),
                ChatB("旧挂历吧，比今年早了十年"),
                ChatA("你刚买的票上印的是哪天？"),
                ChatB("……十年前的今天"),
                ChatB("你去跳楼机那儿，站到亮处。我升上去找你"),
            },
            new[]
            {
                Narrate("两扇检修窗，各夹着半张纸。B 把她那半张逐行打进了 QQ。\n拼到最后一行，A 用指甲把折进去的纸角捋开了。"),
                ChatB("你是不是看串行了？花车刚从我底下过去，那只兔子还冲我招手呢"),
                ChatA("你那边几点了？"),
                ChatB("七点四十二"),
                ChatB("等会儿。我排队的时候就四十二了"),
                ChatA("图上画的电闸在碰碰车场。咱们去把电断了"),
                ChatB("那还等什么，跑啊"),
            },
            new[]
            {
                Narrate("碰碰车场的灯灭了。隔了几秒，B 那边又响起了花车巡游的开场曲。\n卖汽水的大叔跟着唱，唱到第三个字，又跑调了。"),
                ChatB("卖汽水的大叔摔了一箱橘子汽水。我还接住一瓶"),
                ChatA("没划着手吧？"),
                ChatB("他又摔了一回。连滚到我脚边的那只瓶盖都一样"),
                ChatB("可我手里这瓶还冰着呢"),
                ChatA("别跟着花车走了。从鬼屋穿过去，兔子背后有扇小门"),
                ChatB("你怎么知道？你不是说你小时候没来过吗"),
                Narrate("A 打了个「没」字，又删掉了。"),
            },
            new[]
            {
                Narrate("从鬼屋出来，A 每走一步，左脚底就响一下。\n粘在鞋底的是半张取件单。她刮开泥，鱼眼睛旁边果然长着条尾巴。"),
                ChatA("我捡着半条鱼"),
                ChatB("巧了。我刚摸了摸兜，另半条在我这儿"),
                ChatB("我还纳闷呢，谁画了个光屁股"),
                ChatA("你翻过来看看。背面写的什么？"),
                ChatB("长大了，还来这儿拍一张"),
                ChatB("走吧。这回你可别趁我眨眼的时候按"),
            },
            new[]
            {
                Narrate("取件口响了两声。新照片底下压着一张旧的，上面是两个戴兔耳朵的小姑娘。\n背面有行铅笔字。「走散了就去坐摩天轮。到最上头，谁都找得着。」"),
                ChatB("这兔耳朵勒得我头疼。我一摘，你就抢去戴了"),
                ChatA("我家那本蓝相册里，原来有这张"),
                ChatB("那你干吗一直跟我说你没来过"),
                ChatA("后来每次翻到这一页，我妈就去厨房洗碗"),
                ChatA("有一天我趁她洗碗，把那页撕了"),
                ChatA("还垫了把尺子，怕撕歪了让我妈看出来"),
            },
            new[]
            {
                Narrate("摩天轮升到最高处。鬼屋后面露出一条窄巷，尽头有扇铁门。\nB 刚在手机上打了个「你」字，A 的消息先到了。"),
                ChatA("那扇门得往上提一点，光拉打不开"),
                ChatB("我还没说是哪扇门呢"),
                Narrate("好一会儿，两边都没再打字。"),
                ChatB("我下去试试。你去门那头"),
                ChatB("我敲给你听。你听见了，记得回我一下"),
            },
            new[]
            {
                Narrate("铁门擦着地，开了一道缝。门那头空荡荡的。\nA 把手从门把上拿下来，才发觉自己一直隔着袖子握着它。"),
                ChatB("回得真快呀"),
                ChatA("你敲到第二下，我手就抬起来了"),
                ChatB("再陪我坐一圈木马吧。我要一号"),
                ChatA("不怕蹭一裤子红了？"),
                ChatB("坐二号，转一圈就看一圈你的后脑勺"),
                ChatB("这回换你看我的"),
            },
        };

        public static readonly string[] closingTitles = { "门缝", "第二行", "换座位" };
        public static readonly StoryLine[][] closing =
        {
            new[]
            {
                Narrate("木马绕过镜墙。镜子里，两个小姑娘挤在一扇铁门前。\n十年前的夏天，巡游的花车烧了起来。"),
                SayA("我一直跟人说，那天烟大，什么都看不清。"),
                SayA("其实连你手指甲上贴的那颗星，我都看得清。"),
                SayA("门把手烫。我把手缩进袖子里，往上提。"),
                SayA("门只开了一条缝。你拽着我，我钻不过去。"),
                SayB("嗯。"),
                SayA("我把你的手指一根一根掰开了。"),
                SayA("我一个人跑了出去。"),
            },
            new[]
            {
                SayB("我在里头敲了两下。"),
                SayA("我听见了。"),
                SayA("有个阿姨问我，跟你一块儿来的那个小姑娘呢？"),
                SayA("我指了指卖汽水的摊子。我说，我俩在那儿就走散了。"),
                Narrate("那张晚报，A 叠了又叠。纸快断了，摊开来，折痕正横在火灾遇难者名单的第二行。\n那里印着 B 的名字。"),
                SayB("怪不得。"),
                SayB("我也以为我跑出来了。可每回走到大门口，广播里就又报七点四十二。"),
            },
            new[]
            {
                SayA("对不起。"),
                SayB("我那天可生你的气了。"),
                SayB("我那时候想，等明天到了学校，我就去找老师换座位。"),
                SayB("连坐哪儿都挑好了。靠窗，倒数第三排。"),
                SayA("那儿西晒。"),
                SayB("我知道。"),
                SayB("可我一扭头，还是能看见你。"),
                Narrate("天快亮了。木马慢慢停下，一号木马上已经没人了。\n栏杆上，轻轻响了两下。", Cue.Call),
                Narrate("A 从兜里摸出钥匙，回了一下。", Cue.Answer),
                Narrate("手机屏幕亮了。B 那边的钟，往前走了一分钟。\n19:43。"),
            },
        };
    }
}
