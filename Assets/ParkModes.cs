using UnityEngine;
using Starfall;
using static UnityEngine.Mathf;
using static Starfall.ParkLayout;

public partial class Park
{
    int modeIndex, soloIndex = -1;
    bool selecting;
    bool Solo => soloIndex >= 0;

    const string SoloKeys = "WASD 移动   Shift 加速   鼠标 / 触控板转向     E 互动     F 离开     Q 切换\nR 打开 QQ     T 地图     G 相册     Esc 暂停";
    static readonly string[] options={"单人  A","单人  B","本地双人"};
    Font titleFace;
    float openingTime;
    bool titleActive, pickingChapter;
    int replay;
    Vector2 Pointer=>new Vector2(Input.mousePosition.x*1440/Screen.width,810-Input.mousePosition.y*810/Screen.height);
    bool Inside(float x,float y,float w,float h)=>new Rect(x,y,w,h).Contains(Pointer);
    void Heading(float x,float y,float w,float h,string value,int size,int color,bool center=false)
    {
        label.font=titleFace;
        label.fontStyle=FontStyle.Bold;
        Text(x,y,w,h,value,size,color,center);
        label.fontStyle=FontStyle.Normal;
        label.font=font;
    }
    void LobbyView()
    {
        if(!titleActive)replay=furthest;
        titleActive=true;
        openingTime+=Min(.05f,Time.unscaledDeltaTime);
        float t=openingTime;
        var cam=team[0].cam;
        team[1].cam.enabled=false;
        cam.rect=new Rect(0,0,1,1);
        cam.fieldOfView=44;
        var centre=land[1].carousel.position;
        cam.transform.position=centre+P(5.4f+.75f*Sin(t*.14f),-15.6f,2.05f+.16f*Cos(t*.13f));
        cam.transform.LookAt(centre+P(-4.5f,-1.9f,4.85f));
        land[1].carousel.localRotation=Quaternion.Euler(0,t*4.2f,0);
    }
    void ModeMenu()
    {
        var dusk=0x0b1121;
        Fill(0,0,1440,810,dusk,.12f);
        Tint(shadeLeft,0,0,986,810,dusk,.98f);
        Tint(shadeLeft,0,0,754,810,dusk,.67f);
        Tint(shadeDown,0,435,1440,375,dusk,.88f);
        Fill(0,0,1440,8,dusk);
        Fill(0,802,1440,8,dusk);
        Diamond(95,104,12,amber);
        Fill(111,103,51,2,amber);
        Text(181,84,462,40,"S T A R F A L L      /      星 梦 游 乐 园",16,amber);
        Heading(77,137,635,112,"末班旋转木马",84,0x21182b);
        Heading(75,133,635,112,"末班旋转木马",84,milk);
        Text(86,248,560,28,"T H E    L A S T    C A R O U S E L",18,amber);
        Text(87,318,551,46,"「你敲两下，我就知道是你。」",22,milk);
        for(int i=0;i<3;i++)
        {
            float x=88+i*168;
            bool active=i==modeIndex;
            bool hot=Inside(x,411,158,65);
            int ink=active?night:milk;
            Soft(x,411,158,65,active?milk:paper,5,active?1:hot?.99f:.8f);
            if(i<2) PortraitIcon(i,x+12,422,43);
            else {Diamond(x+27,443,14,mint);Diamond(x+42,443,14,rose);}
            Text(x+56,411,95,64,options[i],19,ink,true);
            if(active)Fill(x+5,473,148,3,i==0?mint:i==1?rose:amber);
        }
        string role=modeIndex==2?"左右分屏   /   共用键盘或接入两支手柄":modeIndex==0?"扮演 A   /   B 会和你一起行动":"扮演 B   /   A 会和你一起行动";
        Text(89,486,540,44,role,18,milk);
        bool start=Inside(88,558,494,64);
        Soft(88,558,494,64,start?milk:amber,5);
        Text(113,558,290,64,"从头入园",25,night);
        Text(396,558,164,64,"E  /  回车  /  A    ›",18,night,true);
        if(furthest>0)
        {
            Text(90,637,419,44,"Q  /  X     进入第 "+(replay+1)+" 章   ·   "+Starfall.Chapters.titles[replay],18,Inside(88,631,407,56)?amber:milk);
            Text(495,637,42,44,"↑",24,Inside(495,631,42,56)?amber:milk,true);
            Text(540,637,42,44,"↓",24,Inside(540,631,42,56)?amber:milk,true);
        }
        Text(89,730,660,40,furthest>0?"←  →   选择模式        ↑  ↓   已解锁章节        Esc   退出":"←  →   选择模式          Esc   退出",16,dimText);
        Text(1083,730,330,40,"含追逐、火灾回忆及惊吓情节",16,milk,true);
    }

    void ChooseMode()
    {
        LobbyView();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
            return;
        }

        float x = LocalInput.Movement(0).x + LocalInput.Movement(1).x;
        if (!selecting && Mathf.Abs(x) > .6f)
            modeIndex = (modeIndex + (x > 0 ? 1 : 2)) % 3;
        selecting = Mathf.Abs(x) > .45f;
        for (int i = 0; i < 3; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)) || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + i)))
                modeIndex = i;
        bool click=Input.GetMouseButtonDown(0);
        if(click)for(int i=0;i<3;i++)if(Inside(88+i*168,411,158,65))modeIndex=i;
        float vertical=LocalInput.Movement(0).y+LocalInput.Movement(1).y;
        if(furthest>0)
        {
            int step=!pickingChapter&&Abs(vertical)>.6f ? (vertical>0?-1:1) : 0;
            pickingChapter=Abs(vertical)>.45f;
            if(click && Inside(495,631,42,56))step=-1;
            if(click && Inside(540,631,42,56))step=1;
            replay=1+(replay-1+step+furthest)%furthest;
        }
        bool resume = furthest > 0 && (click && Inside(88,631,407,56) || team[0].Hit(2) || team[1].Hit(2));
        if (!resume && !(click && Inside(88,558,494,64)) && !team[0].Hit(0) && !team[1].Hit(0))
            return;
        SelectMode(modeIndex);
        BeginRun(resume ? replay : 0);
    }

    void SelectMode(int choice)
    {
        if(titleActive)
        {
            titleActive=false;
            land[1].carousel.localRotation=Quaternion.Euler(0,land[1].spin,0);
            team[0].cam.fieldOfView=52;
        }
        soloIndex = choice == 2 ? -1 : choice;
        foreach (Guest g in team)
        {
            g.automated = Solo && g.i != soloIndex;
            g.soloInput = Solo && !g.automated;
            g.cam.enabled = !g.automated;
            g.cam.rect = Solo ? new Rect(0, 0, 1, 1) : new Rect(g.i * .5f, 0, .5f, 1);
        }

        Physics.IgnoreCollision(team[0].cc, team[1].cc, Solo);
    }

    void ReadPage(int i)
    {
        if (Solo)
            Acknowledge(1 - i);
        Acknowledge(i);
    }
}
