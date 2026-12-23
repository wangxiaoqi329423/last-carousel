using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;
using static Starfall.PhotoStudio;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Park
{
    Font font;
    bool hasPad;
    GUIStyle label;
    const int milk = 0xfff1d3, mint = 0x88e0d2, rose = 0xff9897, night = 0x101725, amber = 0xffc573;
    void InitUI()
    {
        hasPad = System.Array.Exists(Input.GetJoystickNames(), name => !string.IsNullOrEmpty(name));
        titleFace=Font.CreateDynamicFontFromOSFont(new[]{"SimSun","Microsoft YaHei","Arial"},48);
        font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "Microsoft YaHei UI", "SimHei", "Arial" }, 24);
    }

    void Fill(float x, float y, float w, float h, int c, float alpha = 1)
    {
        Color col = RGB(c);
        col.a = alpha;
        GUI.color = col;
        GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Text(float x, float y, float w, float h, string s, int size = 19, int col = milk, bool mid = false)
    {
        label.fontSize = size;
        label.normal.textColor = RGB(col);
        label.alignment = mid ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        GUI.Label(new Rect(x, y, w, h), s, label);
    }

    // Cache both label sets instead of constructing arrays in every HUD pass.
    static readonly string[,] keyboard =
    {
        { "E","F","Q","R","T","G" },
        { "回车","右Shift","右Ctrl","退格","/", "." }
    };
    static readonly string[,] gamepad =
    {
        { "E/A","F/B","Q/X","R/Y","T/LB","G/RB" },
        { "回车/A","右Shift/B","右Ctrl/X","退格/Y","//LB","./RB" }
    };
    string Key(Guest g,int k) => (hasPad ? gamepad : keyboard)[g.InputIndex,k];

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
            return;
        DrawScreen();
    }

    void DrawScreen()
    {
        if (label == null)
            label = new GUIStyle(GUI.skin.label)
            {
                font = font,
                wordWrap = true,
                padding = new RectOffset()
            };
        GUI.matrix = Matrix4x4.Scale(new V(Screen.width / 1440f, Screen.height / 810f, 1));
        if (started && !Solo && !reading)
            Fill(718, 0, 4, 810, night);
        if (reading && !paused)
        {
            ChapterCard();
            return;
        }

        if (!started)
        {
            ModeMenu();
            return;
        }

        if (paused || ending > 0)
        {
            Intermission();
            return;
        }

        foreach (var g in team)
        {
            if (g.automated)
                continue;
            if(cleanShot && !g.phone && !g.map && !g.album && g.ride!=1 && (g.ride<9 || g.ride>11))
                continue;
            GUI.BeginGroup(new Rect(Solo ? 0 : g.i*720,0,Solo ? 1440 : 720,810));
            if(g.phone) Fill(0,0,Solo ? 1440 : 720,810,night,.47f);
            else if(!g.map && !g.album) ObjectiveHud(g);
            GUI.EndGroup();
            GUI.BeginGroup(new Rect(Solo ? 360 : g.i * 720, 0, 720, 810));
            if(g.phone) QQ(g);
            else Hud(g);
            GUI.EndGroup();
        }

        if (flash > 0)
            Fill(0, 0, 1440, 810, milk, Clamp01(flash * 2));
    }

    string Bearing(Guest g)
    {
        int id = target[act];
        bool buy=g.w==1 && !g.pass;
        V goal=buy ? Machines[ClosestMachine(g)] : id==2 && g.At.y>.25f ? Berth : Door(id);
        if(!buy && id==0)
        {
            V seat=land[g.w].ponies[act==0?g.i:1-g.i].position-land[g.w].center;
            goal=sites[0]+V.ProjectOnPlane(seat-sites[0],V.up).normalized*7.58f;
        }
        if(!buy && id==0 && Flat(g.At-sites[0])>PonyFence)
            goal=Abs(g.At.x)>1.2f?P(0,-20):Door(0);
        if(!buy && id>=3 && id<=6 && (Abs(g.At.x-goal.x)>1.28f || g.At.z<goal.z-7))
            goal+=V.back*(id==5?11:6);
        if(!buy && id==2 && g.At.y<.25f && g.At.z<sites[2].z+11)
        {
            // Approach from the north around the fenced track.
            float lane=g.At.x<sites[2].x?-65.7f:-29;
            if(g.At.z< -11 && g.At.x> -23)goal=P(-26,-14);
            else if(g.At.x< -32 && g.At.x> -62 && g.At.z< -7)goal=P(lane,-11);
            else if(g.At.z<sites[2].z+6)goal=P(lane,57);
        }
        if(!buy && g.At.z<-35)
        {
            float x=g.At.x<0?-1:1;
            goal=Abs(g.At.x)>1.69f && g.At.z> -41 ? P(x*2.9f,-43.5f)
                : Abs(g.At.x)>1.69f?P(x,-42.7f):Gate+P(x,2);
        }
        var delta=goal-g.At;
        float dist = Flat(delta);
        float ang = DeltaAngle(g.yaw, Atan2(delta.x, delta.z) * Rad2Deg);
        return (Abs(ang)<23 ? "↑ " : Abs(ang)>153 ? "↓ " : ang>0 ? "→ " : "← ")+CeilToInt(dist)+" m";
    }

    static readonly string[] shortGoals={
        "按票号坐上木马，转一圈","去过山车站台交换检票线索","去跳楼机，让 B 先停稳",
        "去碰碰车场，A 先蓄电","穿过鬼屋，轮流开灯","去大头贴机复拍旧照",
        "拼出舱号，坐摩天轮到最高处","到疏散门前敲暗号","交换木马座位，再坐一圈"
    };

    void ObjectiveHud(Guest g)
    {
        int r=g.ride;
        bool clue=AtObjective(g);
        string hint=clue ? Prompt(g).Replace("\n","   ·   ") :
            g.w==1 && !g.pass ? "在正门售票机购买一日通票" : shortGoals[act];
        string distance=r<0 ? Bearing(g) : "";
        float limit=(Solo ? 900 : 565)-(r<0 ? 86 : 0);
        var content=new GUIContent(hint);
        label.wordWrap=false;
        label.fontSize=20;
        while(label.fontSize>13 && label.CalcSize(content).x>limit) label.fontSize--;
        int size=label.fontSize;
        float w=Ceil(label.CalcSize(content).x)+6;
        float y=(r==1 || r>=9 && r<=11) ? 610 : 395;
        float width=w+(r<0 ? 86 : 0);
        int tint=g.i==0 ? mint : rose;
        Fill(0,y-25,width+42,50,night,.78f);
        Tint(shadeLeft,width+42,y-25,88,50,night,.78f);
        Diamond(29,y,15,tint);
        Diamond(29,y,11,night);
        Diamond(29,y,6,amber);
        Text(53,y-19,w,40,hint,size,0x050c19);
        Text(52,y-20,w,40,hint,size,0xfff8eb);
        if(r<0)Text(65+w,y-20,90,40,distance,18,amber);
        label.wordWrap=true;
        float progress=act==3 && !link.Charged ? link.Charge/LinkPuzzle.ChargeTime : sync/StageDuration;
        if(clue && progress>0) Fill(21,y+23,width*Clamp01(progress),3,amber);
    }

    void Hud(Guest g)
    {
        int accent = g.i == 0 ? mint : rose;
        int r = g.ride;
        string yes = Key(g, 0), back = Key(g, 1), swap = Key(g, 2);
        string msg = "";
        if (r < 0)
            msg = ApproachHint(g,yes);
        else if (r == 1)
        {
            msg = photoTimer > 0 ? "看镜头    " + CeilToInt(photoTimer) : g.ready ? "已准备，等同伴    " + swap + " 改姿势" : swap + " 换姿势   " + (team[1-g.i].ride==1 && team[1 - g.i].ready ? "相框已锁定" : "左右换相框") + "   " + yes + " 准备";
            int tint=frame==0?mint:frame==1?rose:frame==2?0xcbb8ff:amber;
            Soft(113,184,494,362,night,14,.96f);
            Text(124,198,472,46,"星梦照相馆    /    "+frames[frame],22,tint,true);
            Fill(158,251,404,2,tint,.65f);
            for(int j=0;j<2;j++)
            {
                var guest=team[j];
                float x=159+j*210;
                Soft(x,269,192,207,tint,5,guest.ride==1?.23f:.07f);
                if(guest.ride==1)
                {
                    var prior=GUI.matrix;
                    if(guest.style==2)GUIUtility.RotateAroundPivot(j==0?-11:11,new Vector2(x+96,349));
                    PortraitIcon(j,x+35+(guest.style==1?(j==0?19:-19):0),280,122);
                    GUI.matrix=prior;
                }
                else Text(x,286,192,110,"等待入镜",18,dimText,true);
                Text(x,410,192,56,(j==0?"A":"B")+(guest.ride==1?"   "+poses[guest.style]+(guest.ready?"   已就绪":""):""),18,milk,true);
            }
            for(int i=0;i<FrameCount;i++)Diamond(360+(i-(FrameCount-1)*.5f)*25,510,i==frame?11:6,i==frame?tint:dimText);
        }
        else if (r == 4)
            msg = (g.first ? "左右转向，上下进退  " : "移动驾驶  ") + swap + " 视角   ·   " + (g.lockIn ? g.speed.sqrMagnitude < .45f ? "已停稳" : "松开移动键或摇杆" : g.i == 0 ? "左侧车位" : "右侧车位");
        else if (r == 5)
            msg = yes + "  为对方开灯    ·    " + (g.shot > 0 ? "追逐暂停" : g.lockIn ? "已到出口" : "快跑！穿过三道障碍");
        else if (r == 7)
            msg = act == 7 ? link.Answered ? "两人同时按住 " + yes + "  3 秒" : yes + " 敲门" : "门背后有道闩，暂时拉不开";
        else if (r >= 9 && r <= 11)
        {
            MiniScreen(g);
            msg = "移动准星    /    " + yes + new[]
            {
                " 下爪",
                " 抛圈",
                " 投篮"
            }[r - 9] + "    命中 " + g.score + " / " + g.tries;
        }
        else if (!g.ready)
        {
            string choice = r == 3 ? "" : r == 2 ? "轨道 " + routes[g.pick] : (r == 0 ? "木马 " : "座舱 ") + (g.pick + 1) + " 号";
            msg = (r == 3 ? "" : swap + " 选择   " + choice + "     ") + yes + " 启动";
        }
        else if (r==SwingId)
            msg="飞椅 "+(g.pick+1)+" 号     "+swap+" 视角     "+yes+" 下车";
        else if (r==2)
        {
            var train=land[g.w];
            var profile=CoasterCourse.Sample(train.metres);
            string status=train.Complete?yes+" 重选":train.dwell>0?"停站  "+CeilToInt(train.dwell)+" 秒":CoasterCourse.Names[profile.section]+"   "+RoundToInt(profile.speed*3.6f)+" km/h";
            msg="第 "+(g.car+1)+" 节   "+routes[g.pick]+"    "+status;
        }
        else if (r == 3)
            msg = land[g.w].lift.ToString("0.0") + " 米   " + (g.lockIn ? "已锁定" : yes + " 刹停" + (act == 2 ? "" : "  8 米处"));
        else
            msg = ((g.pick + 1) + " 号") + "    " + swap + " 视角    " + yes + (r==0 && g.localBoarding?" 下马":" 重选");
        if (r >= 0)
            msg += "     " + back + " 离开";
        if(!g.map && !g.album)
        {
            if(r>=0 || g.near>=0 || g.terminal>=0 || msg.StartsWith("从") || msg.StartsWith("沿"))
            {
                label.fontSize=18;
                float w=Min(690,label.CalcSize(new GUIContent(msg)).x+42);
                Soft(360-w/2,696,w,48,night,10,.85f);
                Text(360-w/2,696,w,48,msg,18,amber,true);
            }
            if(linger>0 && chat.Count>0 && chat[chat.Count-1].sender!=g.i && g.toast<=0 && r!=1)
            {
                var latest=chat[chat.Count-1];
                Soft(95,624,530,60,night,17,.9f);
                PortraitIcon(latest.sender,106,633,42);
                Text(160,624,451,60,"QQ   "+latest.body,16,0xf3f8ff);
            }
        }
        if (g.toast > 0)
        {
            Fill(125, 628, 470, 43, night, .88f);
            Text(125, 628, 470, 43, g.msg, 16, milk, true);
        }

        Soft(89,763,542,43,night,18,.74f);
        Text(0, 759, 720, 50, Key(g, 3) + "  QQ       " + Key(g, 4) + "  地图       " + Key(g, 5) + "  相册       Esc  暂停", 16, accent, true);
        if (g.map || g.album)
        {
            Fill(33, 52, 654, 698, night, .985f);
            Text(66, 76, 585, 56, g.map ? "星梦游乐园   /   导览图" : "星梦照相馆   /   本次入园", 24, accent);
            if (g.map)
            {
                Map(g);
                Text(442,679,215,45,"第 "+(act+1)+" 章   ·   "+g.points+" 分",17,amber,true);
            }
            if (g.album)
            {
                if (photo)
                {
                    float size = oldPhoto ? 284 : 462;
                    GUI.DrawTexture(new Rect(oldPhoto ? 62 : 129, 378 - size / 2, size, size), photo);
                    if (oldPhoto)
                        GUI.DrawTexture(new Rect(373, 236, 284, 284), echo);
                    Text(70, 618, 580, 40, oldPhoto ? "同一个相框  /  两个夏天    ·    留意旧照下沿" : act == 5 ? "相片已保存。取件信息未匹配，关闭相册再试。" : "相片已冲印  ·  保存在本机相册", 18, amber, true);
                }
                else
                    Text(60, 300, 600, 100, "还没有照片，去旋转木马西南侧合拍吧。", 21, milk, true);
            }

            Text(65, 679, 580, 45, back + "  返回", 18, accent);
        }
    }

    // Keep the central row of stall labels legible while mapping the whole perimeter.
    static Vector2 MapPoint(V p)
    {
        float d=Abs(p.x);
        float x=Min(d,20)*5.65f+Max(0,d-20)*2.61f;
        float z=Clamp(p.z,-30,12)*3.57f+Max(0,p.z-12)*2.03f+Min(0,p.z+30)*2.97f;
        return new Vector2(360+Sign(p.x)*x,390-z);
    }

    void Map(Guest g)
    {
        // The diagram uses the same park coordinates as the entrances and the guests.
        void Path(V start,V end,float width=7)
        {
            Vector2 a=MapPoint(start),b=MapPoint(end);
            Fill(Min(a.x,b.x)-width/2,Min(a.y,b.y)-width/2,Abs(a.x-b.x)+width,Abs(a.y-b.y)+width,0x344553);
        }
        Fill(50,169,620,413,0x172d30);
        foreach(int s in new[]{-1,1})
        {
            Path(P(66*s,-27),P(66*s,87),9);
            Path(P(28*s,-27),P(28*s,58));
        }
        Path(P(-66,87),P(66,87),9);
        Path(P(-66,-27),P(66,-27),9);
        Path(P(-75,58),P(66,58),9);
        Path(P(-28,37),P(67,37));
        Path(P(-28,17),P(66,17));
        Path(P(-47,58),Door(2));
        Path(P(-32,58),Door(6));
        Path(P(43,17),Door(3));
        Path(P(53,-27),Door(4));
        Path(P(0,-48),P(0,37),11);
        Path(P(4,58),P(4,87));
        Path(P(0,37),P(0,46));
        Path(P(-80,1),P(-66,1));
        Path(P(43,58),P(43,63));
        foreach(int s in new[]{-1,1})
        {
            Path(P(13*s,-27),P(13*s,17),6);
            foreach(int row in new[]{-20,-11,-2,7})Path(P(28*s,row),P(13*s,row),4);
        }
        void Landmark(V position,string label)
        {
            var at=MapPoint(position);
            Text(at.x-40,at.y-11,80,22,label,13,0xb3cbce,true);
        }

        Landmark(Ship,"海盗船");
        Landmark(P(78,5),"餐饮区");
        Landmark(P(-45,-23),"花园");
        Landmark(P(38,-23),"花园");
        for (int j = 0; j < sites.Length; j++)
        {
            V p = Door(j);
            var marker=MapPoint(p);
            float x=marker.x,y=marker.y;
            if(j==7){Fill(x,y-1,66,2,0x90a19e);x+=74;y+=12;}
            Fill(x - 46, y - 14, 92, 28, target[act] == j ? amber : 0x334259);
            Text(x - 46, y - 14, 92, 28, names[j], 15, target[act] == j ? night : milk, true);
        }

        foreach(var kiosk in Service)
        {
            var u=MapPoint(kiosk);
            Text(u.x-28,u.y-10,56,20,"服务站",13,mint,true);
        }
        var gate=MapPoint(Gate);
        Text(gate.x-64,gate.y-9,54,20,"正门",14,mint,true);
        if(g.w==1 && !g.pass)
        {
            var m=MapPoint(Machines[ClosestMachine(g)]);
            Fill(m.x-29,m.y-11,58,22,0x177568);
            Text(m.x-29,m.y-11,58,22,"售票机",14,milk,true);
        }
        foreach (var t in team)
        {
            var marker=MapPoint(t.ride==5 ? Door(5) : t.At);
            float x=marker.x,y=marker.y;
            Fill(x - 6, y - 6, 13, 13, t.i == 0 ? mint : rose);
        }

        Text(65, 132, 585, 32, stamps == 7 ? "金星纪念相框已解锁，到大头贴机左右切换。" : "两人共享集章卡。三种摊位各命中一次，解锁金星相框。", 17, amber, true);
        for (int j = 0; j < 3; j++)
        {
            bool won = (stamps & (1 << j)) != 0;
            Fill(74 + j * 194, 592, 178, 33, won ? amber : paper);
            Text(74 + j * 194, 592, 178, 33, names[9 + j] + (won ? "  ·  已盖章" : "  ·  待挑战"), 16, won ? night : milk, true);
        }

        Text(65, 630, 580, 40, "北 ↑       青色 A     粉色 B     金色 主线区域", 17, amber, true);
    }

    void MiniScreen(Guest g)
    {
        Fill(114, 209, 492, 369, night, .97f);
        Text(120, 228, 480, 40, names[g.ride] + "    /    瞄准金色目标", 20, amber, true);
        var p = Goal(g);
        float x = 360 + p.x * 196, y = 414 - p.y * 130;
        Fill(x - 32, y - 29, 64, 58, amber);
        Text(x - 32, y - 29, 64, 58, new[] { "兔", "瓶", "篮" }[g.ride - 9], 23, night, true);
        x = 360 + g.ball.x * 196;
        y = 414 - g.ball.y * 130;
        Fill(x - 22, y - 2, 44, 4, mint);
        Fill(x - 2, y - 22, 4, 44, mint);
        if (g.ride == 9)
            Fill(x - 1, 266, 2, y - 266, mint);
    }
}
