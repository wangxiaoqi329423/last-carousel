using UnityEngine;
using Starfall;
using static Starfall.Chapters;
using static UnityEngine.Mathf;

public partial class Park
{
    readonly struct ChatLine
    {
        public readonly int sender, chapter;
        public readonly string body;
        public ChatLine(int who,int act,string words) { sender=who; chapter=act; body=words; }
    }

    readonly int[] historyOffset=new int[2];
    readonly float[] scrollAt=new float[2];

    void LogChapter(int chapter)
    {
        var lines=chapter==0 ? beforeEntry : scenes[chapter];
        foreach(var line in lines)
            if(line.inChat) AppendChat(line.speaker,line.text,chapter);
    }

    void AppendChat(int who,string message,int chapter)
    {
        chat.Add(new ChatLine(who,chapter,message));
        for(int i=0;i<2;i++)
            if(historyOffset[i]>0) historyOffset[i]++;
    }

    void ScrollChat(Guest g)
    {
        int i=g.i;
        float wheel=Solo ? Input.mouseScrollDelta.y : 0;
        float axis=wheel!=0 ? wheel : g.stick.y;
        if(Abs(axis)<.5f){scrollAt[i]=0;return;}
        if(Time.unscaledTime<scrollAt[i] && wheel==0)return;
        scrollAt[i]=Time.unscaledTime+.21f;
        historyOffset[i]=Clamp(historyOffset[i]+(axis>0 ? 1 : -1),0,Max(0,chat.Count-1));
    }

    void PortraitIcon(int who,float x,float y,float size)
    {
        GUI.DrawTexture(new Rect(x,y,size,size),avatars[who]);
    }

    Vector2 BubbleSize(string body)
    {
        label.fontSize=20;
        var content=new GUIContent(body);
        float w=Min(310,Ceil(label.CalcSize(content).x)+3);
        return new Vector2(w+32,Max(49,Ceil(label.CalcHeight(content,w))+22));
    }

    void Bubble(Guest g,ChatLine line,float y,Vector2 size)
    {
        bool me=g.i==line.sender;
        int color=me ? 0x1388f7 : 0xffffff;
        float x=me ? 555-size.x : 165;
        PortraitIcon(line.sender,me ? 568 : 103,y,49);
        Soft(x,y+2,size.x,size.y,0x9caec9,15,.14f);
        Diamond(me ? 554 : 166,y+20,10,color);
        Soft(x,y,size.x,size.y,color,15);
        Text(x+16,y+1,size.x-32,size.y-2,line.body,20,me ? 0xffffff : 0x172331);
    }

    void QQ(Guest g)
    {
        const int blue=0x087bf1, slate=0x58687d, ink=0x122134;
        int other=1-g.i;
        Soft(76,25,568,768,night,39,.52f);
        Soft(80,18,560,768,0x212938,36);
        Soft(86,24,548,756,0xf0f4fa,31);
        Soft(86,24,548,104,0xffffff,31);
        Fill(86,90,548,38,0xffffff);
        Fill(86,127,548,1,0xdce3ed);
        Text(109,47,76,54,"‹  QQ",20,blue);
        PortraitIcon(other,192,49,54);
        Text(260,43,100,36,other==0 ? "A" : "B",24,ink);
        Soft(262,90,9,9,0x19c790,5);
        Text(279,78,260,31,"仅此会话可用",16,slate);
        Text(538,44,87,31,"无服务",15,slate,true);
        for(int n=0;n<3;n++)Soft(567+12*n,88,5,5,slate,3);

        int offset=historyOffset[g.i];
        int last=chat.Count-1-offset, first=last;
        float available=offset==0 ? 474 : 436;
        float total=0;
        for(int j=last;j>=0;j--)
        {
            float height=BubbleSize(chat[j].body).y+17;
            if(j<last && chat[j].chapter!=chat[j+1].chapter)height+=38;
            if(total+height>available)break;
            first=j;
            total+=height;
        }
        float y=135;
        for(int j=first;j<=last && j>=0;j++)
        {
            var item=chat[j];
            if(j==first || chat[j-1].chapter!=item.chapter)
            {
                Text(104,y,512,32,"第 "+(item.chapter+1)+" 章   ·   "+titles[item.chapter],16,slate,true);
                y+=38;
            }
            Vector2 size=BubbleSize(item.body);
            Bubble(g,item,y,size);
            y+=size.y+17;
        }
        if(offset>0)
        {
            Soft(246,608,228,33,0xffffff,17);
            Text(246,608,228,33,"下方还有 "+offset+" 条消息  ↓",16,blue,true);
        }
        Soft(86,650,548,130,0xffffff,31);
        Fill(86,650,548,62,0xffffff);
        Fill(86,650,548,1,0xdce3ed);
        Soft(102,665,400,64,0xf0f3f8,15);
        Text(118,665,369,64,Reply(g),18,ink);
        Soft(512,665,105,64,blue,15);
        Text(512,665,105,64,Key(g,0)+" 发送",17,0xffffff,true);
        string scroll=g.InputIndex==0 ? "W/S" : "↑↓";
        if(hasPad)scroll+="/摇杆";
        Text(95,732,530,38,Key(g,2)+" 换一句 "+(g.reply+1)+"/3     "+scroll+" 翻看     "+Key(g,1)+" 返回",16,slate,true);
    }
}
