using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using static Starfall.Chapters;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Park
{
    // Use the live transform for moving rides. Fixed attractions use the
    // nearest edge of the public frontage rather than the map's label centre.
    void Scan(Guest g)
    {
        g.terminal=g.near=-1;
        V p=g.At;
        float best=float.MaxValue;
        if(g.w==1 && !g.pass)
        {
            for(int j=0;j<Machines.Length;j++)
                if(Flat(p-Machines[j])<1.92f){g.terminal=j;return;}
            return;
        }
        var l=land[g.w];
        float ring=Flat(p-sites[0]);
        if(ring<PonyFence-.21f && ring>5.95f)
        for(int j=0;j<l.ponies.Length;j++)
        {
            float d=Flat(g.cc.transform.position-l.ponies[j].position);
            if(d<=3.88f && d<best){best=d; g.pony=j; g.near=0;}
        }
        var local=p-sites[2];
        if(Abs(p.y-Deck)<.23f && Abs(local.x)<4.18f && local.z>=1 && local.z<2.88f)
        {
            g.car=Clamp(RoundToInt(1.5f-local.x/CoasterCourse.Pitch),0,CoasterCourse.Count-1);
            g.near=2;
            return;
        }
        for(int j=1;j<sites.Length;j++)
        {
            if(j==2)continue;
            var d=p-sites[j];
            float x=Abs(d.x);
            float range;
            if(j>=3 && j<=6 || j==SwingId)
            {
                if(x>1.35f || Abs(p.z-Door(j).z)>.91f)continue;
                range=Flat(p-Door(j));
            }
            else
            {
                float width=j==7?1.9f:2.5f;
                float front=j==7?.25f:j==1?-2.78f:-2.23f;
                if(j==7 ? d.z<0 : d.z>front+.74f)continue;
                range=new Vector2(Max(0,x-width),d.z-front).magnitude;
            }
            if(range<best && range<2.37f){best=range;g.near=j;}
        }
    }

    int ClosestMachine(Guest g)
    {
        int closest=0;
        for(int j=1;j<Machines.Length;j++)
            if(Flat(g.At-Machines[j])<Flat(g.At-Machines[closest]))closest=j;
        return closest;
    }

    void Buy(Guest g)
    {
        if(g.w!=1 || g.pass || g.terminal<0 || Flat(g.At-Machines[g.terminal])>1.93f)return;
        g.pass=true;
        land[1].entryBarrier.gameObject.SetActive(false);
        g.terminal=-1;
        sound.PlayOneShot(chime);
        g.Say("闸机已开  ·  凭通票可重复游玩全园项目",3);
    }

    void Board(Guest g)
    {
        Scan(g);
        int id=g.near;
        if(id<0 || g.ride>=0)return;
        if(g.w==1 && !g.pass && Admission(id))
        {
            g.Say("请先到售票机购买通票，跟随右上角箭头",3);
            return;
        }
        if(id==SwingId && !land[g.w].flying.Open)
        {
            g.Say("飞椅运行中，请等停稳再上座。");
            return;
        }
        if(id==2 && (Flat(land[g.w].cars[g.car].position-g.cc.transform.position)>3.3f || !land[g.w].Docked))
        {
            g.Say("列车已出站，等下一班靠站。");
            return;
        }
        var other=team[1-g.i];
        if(id==0 && other.w==g.w && other.ride==0 && other.ready && other.pick==g.pony)
        {
            g.Say("这匹马已有人，沿围栏换一匹吧。");
            return;
        }
        Enter(g,id,true);
        if(id==0)
        {
            g.pick=g.pony;
            ConfirmRide(g);
        }
    }

    string ApproachHint(Guest g,string use)
    {
        if(g.terminal>=0)return use+"  购买一日通票   ·   园内项目免另购票";
        if(g.w==1 && !g.pass)return "在正门外的售票机购买一日通票";
        if(g.near>=0)
        {
            if(g.w==1 && !g.pass && Admission(g.near))return "需通票   ·   按箭头前往售票机";
            if(g.near==0)return use+"  骑上 "+(g.pony+1)+" 号木马"+(target[act]==0?"     /    票根 "+((act==0?g.i:1-g.i)+1)+" 号":"");
            if(g.near==SwingId)return land[g.w].flying.Open?use+"  乘坐旋转飞椅":"飞椅运行中，等待停稳";
            if(g.near==2)return !land[g.w].Docked?"等待列车回站":use+"  登上第 "+(g.car+1)+" 节车厢   ·   选择线路";
            return use+"  互动";
        }
        if(Flat(g.At-Swings)<18)return "从飞椅南侧排队通道进入候乘区";
        if(Flat(g.At-sites[0])<13)return "从南侧排队入口进入，沿内圈走近木马";
        if(Flat(g.At-sites[2])<15)return g.At.y>2.4f?"沿站台走近车厢":"从轨道北面的斜坡登上站台";
        return (Solo?"WASD 移动   ·   ":"")+"靠近设施按 "+use+" 互动";
    }
}
