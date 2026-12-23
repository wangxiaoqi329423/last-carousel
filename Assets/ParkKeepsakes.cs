using UnityEngine;
using Starfall;
using static Starfall.Chapters;
using static UnityEngine.Mathf;

public partial class Park
{
    int leaf;
    bool turning;
    static readonly string[] keepsakes={
        "两张连号票","站台上的星星","玻璃上的鱼","撕开的检修单","橘子汽水瓶盖",
        "照相馆取件单","压在底下的旧照","摩天轮上的铅笔画","袖口的锈印"
    };
    static readonly string[] notes={
        "一号掉漆，二号怕黑。\n说好了，就坐一圈。",
        "她说，站在星星底下等我。\n我脚底下也有一颗，缺的是同一个角。",
        "她从小就这么画。每次提醒她，她都说，\n「它乐意倒着游，你管得着吗？」",
        "检修单的两半拼起来，纸边严丝合缝。\n那只报时的钟到现在也没走。",
        "瓶盖上有颗星。第二只滚过来，\n凹进去的地方也一模一样。",
        "那条鱼总算拼齐了。背面写着，\n「长大了，还来这儿拍一张。」",
        "蓝相册少了一页。沿着尺子撕的，\n还留了窄窄的一条白边。",
        "她从摩天轮上画了条小路。\n我没看完，就知道那扇门得往上提。",
        "左边的袖口多了一条红印。\n我在水龙头底下搓了好久。"
    };
    void Rule(Vector2 a,Vector2 b,float weight,int c)
    {
        var matrix=GUI.matrix;
        Vector2 d=b-a;
        GUIUtility.RotateAroundPivot(Atan2(d.y,d.x)*Rad2Deg,a);
        Fill(a.x,a.y-weight*.5f,d.magnitude,weight,c);
        GUI.matrix=matrix;
    }
    void Sketch(int id,float x,float y)
    {
        const int red=0x9b3933,pen=0x263852,pulp=0xf6e4ba,sepia=0xab7e56;
        void Line(float u,float v,float a,float b,float size=3,int c=pen)=>Rule(new Vector2(x+u,y+v),new Vector2(x+a,y+b),size,c);
        void Dot(float u,float v,float r,int c)=>Soft(x+u-r,y+v-r,2*r,2*r,c,r);
        if(id==6 && echo)
        {
            Fill(x-115,y-105,230,234,pulp);
            GUI.DrawTexture(new Rect(x-104,y-95,208,208),echo);
            return;
        }
        Soft(x-202,y-107,404,220,0x030818,5,.5f);
        Soft(x-206,y-112,412,220,pulp,5);
        for(int i=0;i<14;i++)
            Dot(-206+i*31.7f,-112,4,night);
        Text(x-179,y-99,365,38,id==3?"星梦游乐园    /    设备检修记录":id==5?"星梦照相馆    /    取件联":"星梦游乐园    /    STARFALL",16,pen);
        Fill(x-180,y-59,360,2,sepia);
        if(id==0 || id==8)
        {
            for(int n=0;n<2;n++)
            {
                float u=x-178+190*n;
                Text(u,y-39,166,30,"旋转木马     "+(n==0?"壹":"贰"),16,pen,true);
                Heading(u,y-11,166,65,n==0?"01":"02",52,n==0?red:pen,true);
                Text(u,y+57,166,25,"No. 0718"+(n==0?"51":"52"),14,pen,true);
            }
            for(int i=0;i<11;i++)Fill(x,y-47+13*i,2,7,sepia);
            if(id==8) Line(-81,52,76,12,4,red);
        }
        if(id==1)
        {
            for(int i=0;i<10;i++)
            {
                float a=i*PI/5,b=(i+1)*PI/5;
                float u=i%2==0?69:31,v=100-u;
                if(i==1||i==2)continue;
                Line(Sin(a)*u,21-Cos(a)*u,Sin(b)*v,21-Cos(b)*v,6,red);
            }
            Line(18,-4,38,32,3,sepia);
        }
        if(id==2||id==5)
        {
            for(int k=0;k<20;k++)
            {
                float a=k*PI/10,b=(k+1)*PI/10;
                Line(80*Cos(a),19+43*Sin(a),80*Cos(b),19+43*Sin(b));
            }
            Dot(-49,10,6,pen);
            Line(-78,18,-127,-25);Line(-127,-25,-124,60);Line(-124,60,-78,18);
            Line(-62,32,-47,35);
            if(id==5)
            {
                for(int j=0;j<11;j++)Line(11+j%2*9,-56+14*j,20-j%2*9,-42+14*j,2,sepia);
                Text(x+93,y-35,93,104,"樱桃粉\n两人份",18,red,true);
            }
        }
        if(id==3)
        {
            Heading(x-169,y-42,348,64,"19 : 42",42,red);
            Text(x-169,y+25,340,48,"巡游花车    /    供电电缆起火",20,pen);
            for(int j=0;j<11;j++)Line(39+j%2*12,-56+14*j,51-j%2*12,-42+14*j,2,sepia);
        }
        if(id==4)
        {
            for(int s=-1;s<=1;s+=2)
            {
                float a=s*75;
                for(int h=0;h<22;h++)if(h!=5)Dot(a+53*Sin(h*PI/11),22+53*Cos(h*PI/11),7,red);
                Dot(a,22,54,red);Dot(a,22,47,0xe8933d);Dot(a,22,40,red);
                Text(x+a-36,y-7,72,57,"橘",32,pulp,true);
            }
        }
        if(id==7)
        {
            Line(-135,32,37,32);Line(37,32,37,-8);Line(37,-8,102,-8);
            Line(102,-8,93,-17);Line(102,-8,93,1);
            Text(x-170,y-19,115,42,"兔子背后",17,pen,true);
            Text(x+86,y-31,108,42,"侧门",21,red,true);
            Text(x-21,y+38,190,41,"往上提一点",18,red,true);
        }
    }
    void AlbumInput()
    {
        float v=LocalInput.Movement(0).x+LocalInput.Movement(1).x;
        int step=Abs(v)>.62f&&!turning ? (v>0?1:-1):0;
        turning=Abs(v)>.42f;
        if(Input.GetMouseButtonDown(0))
        {
            if(Inside(788,522,90,65))step=-1;
            if(Inside(1160,522,90,65))step=1;
        }
        leaf=(leaf+step+act+1)%(act+1);
    }
    void Intermission()
    {
        Fill(0,0,1440,810,0x080f1f,.86f);
        Tint(shadeLeft,0,0,1040,810,night,.94f);
        if(ending>0)
        {
            Text(114,154,520,35,"星 梦 游 乐 园     /     1 9 : 4 3",20,amber);
            Heading(107,207,550,114,"最后一圈",73,milk);
            Text(114,352,594,122,"走出侧门，A 把左边的袖子往上挽了一折。\n还是比右边长。",24,milk);
            Text(114,525,574,64,"末班旋转木马       ·       完",21,amber);
            for(int i=0;i<2;i++)
            {
                var picture=i==0?echo:photo;
                if(!picture)continue;
                float x=687+i*309,y=190+i*66;
                var old=GUI.matrix;
                GUIUtility.RotateAroundPivot(i==0?-6:5,new Vector2(x+160,y+160));
                Fill(x,y,327,371,milk);
                GUI.DrawTexture(new Rect(x+12,y+12,303,303),picture);
                Text(x,y+315,327,51,i==0?"那年夏天":"十年后",20,night,true);
                GUI.matrix=old;
            }
        }
        else
        {
            Text(113,115,600,38,"暂 停    /    第 0"+(act+1)+" 章",19,amber);
            Heading(108,167,618,97,titles[act],55,milk);
            Text(114,278,579,83,goals[act],22,mint);
            Fill(115,389,498,1,amber,.54f);
            Text(114,412,588,128,Solo?SoloKeys:"A    WASD 移动    E 确认    F 离开    Q 切换\nB    方向键移动    回车确认    右 Shift 离开    右 Ctrl 切换\n手柄    左摇杆移动    右摇杆转向    A 确认    B 离开",18,milk);
            Text(114,521,549,42,"F10    探索提示    "+(cleanShot?"已隐藏":"已显示"),17,amber);
            Soft(114,574,320,61,amber,5);
            Text(114,574,320,61,"Esc   /   确认     继续游戏",20,night,true);
            Fill(688,118,1,517,milk,.22f);
            Text(764,111,514,43,"拾 物 册     /     0"+(leaf+1)+"    ·    0"+(act+1),18,amber,true);
            Sketch(leaf,1021,333);
            Text(811,477,428,64,keepsakes[leaf],25,mint,true);
            Text(802,544,440,80,notes[leaf],18,milk,true);
            if(act>0)
            {
                Text(786,522,90,65,"‹",40,amber,true);
                Text(1160,522,90,65,"›",40,amber,true);
                Text(805,647,438,36,"←   左右翻看   →",16,dimText,true);
            }
        }
        Fill(114,697,1211,1,milk,.26f);
        Text(114,711,160,52,"Q  /  X    返回选人",18,dimText);
        Text(284,711,160,52,"F  /  B    退出游戏",18,dimText);
    }
}
