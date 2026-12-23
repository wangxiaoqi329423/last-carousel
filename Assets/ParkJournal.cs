using UnityEngine;
using Starfall;
using static Starfall.Chapters;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;

public partial class Park
{
    const int paper = 0x192238, dimText = 0xbac6d8;
    string Prompt(Guest g)
    {
        bool a = g.i == 0;
        var buddy = team[1 - g.i];
        string button = Key(g, 0);
        switch (act)
        {
            case 0:
                return a ? "票根 01   ·   坐一号木马" : "票根 02   ·   坐二号木马";
            case Last:
                return a ? "换座   ·   这次坐二号木马" : "换座   ·   这次坐一号木马";
            case 1:
                if (!link.HasSent(g.i))
                    return Key(g, 3) + " 打开 QQ，按 " + button + " 把检票线索发给同伴";
                if (!link.Exchanged)
                    return "线索发出去了，等她回信。";
                return (a ? "B   " : "A   ") + LinkPuzzle.Clue(act, buddy.i);
            case 2:
                if (g.lockIn)
                    return "已固定在 " + LinkPuzzle.Level(g.i) + " 米，等对方停稳。";
                if (Solo)
                    return (a ? "A 对准 8 米" : "B 对准 5 米") + (a && !buddy.lockIn ? "，先等 B 停稳" : "，到位时按 " + button);
                return a ? "告诉 B 先停在 5 米，等她停稳再刹车" : "告诉 A 停在 8 米，轮到你先刹车";
            case 3:
                if (!link.Charged)
                    return a ? "把车停在左边金格，松开移动键或摇杆蓄电" : "左侧供电后，右格会从红色变成青色。";
                return a ? "电流已送达，保持静止。" : "电已接通，停入右侧青色格后松开移动键或摇杆。";
            case 4:
                if (buddy.ride == 5 && link.Waiting(buddy.i, buddy.At.z))
                    return "同伴被挡住了！按 " + button + " 开她那边的门";
                if (link.Waiting(g.i, g.At.z))
                    return "停在光栅前，请同伴按确认替你打开。";
                return "已通过 " + link.OpenCount(g.i) + " / 2 道光栅    ·    亮灯能暂时拖住兔子";
            case 5:
            case 6:
                if (Solo)
                    return LinkPuzzle.Clue(act, g.i) + "\n" + (a ? "B   " : "A   ") + LinkPuzzle.Clue(act, buddy.i);
                return LinkPuzzle.Clue(act, g.i);
            case 7:
                if (link.Answered)
                    return "听见回应了。现在一起按住确认，别先松手。";
                return link.Knocks < 2 ? (a ? "听门那边的声音。" : "轻敲两下。") + "    已响 " + link.Knocks + " / 2 次" : a ? "听到了。按一次确认，回敲一下。" : "把手放在门上，等她回你。";
            default:
                return "";
        }
    }
}
