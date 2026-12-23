using UnityEngine;
using System.Collections;
using static Starfall.Chapters;
using static Starfall.PhotoStudio;
using static UnityEngine.Mathf;

public partial class Park
{
    StoryLine[] dialogue;
    int lineIndex;
    float spokenAt;
    Coroutine deskSignal;
    AudioClip keyTap;

    void PrepareDialogue()
    {
        lineIndex=0;
        dialogue=ending>0 ? closing[lastPage] : scenes[act];
        StoryView();
    }

    // Only the desk signal and the reply should sound like knocking.
    IEnumerator PlaySignal(Cue cue)
    {
        if(cue!=Cue.Answer)
        {
            sound.PlayOneShot(knock,.82f);
            yield return new WaitForSecondsRealtime(.23f);
            sound.PlayOneShot(knock,.82f);
            if(cue==Cue.Call)yield break;
            yield return new WaitForSecondsRealtime(.49f);
        }
        sound.PlayOneShot(keyTap,.73f);
    }

    // One backdrop during dialogue. Keep each player's own framing for exploration.
    void StoryView()
    {
        spokenAt=Time.unscaledTime;
        if(deskSignal!=null)
        {
            StopCoroutine(deskSignal);
            deskSignal=null;
        }
        if(reading && !checking && dialogue[lineIndex].cue!=Cue.None)
            deskSignal=StartCoroutine(PlaySignal(dialogue[lineIndex].cue));
        int focus=reading ? Max(0,dialogue[lineIndex].speaker) : 0;
        foreach(var g in team)
        {
            g.cam.enabled=Solo ? !g.automated : !reading || g.i==focus;
            g.cam.rect=Solo || reading ? new Rect(0,0,1,1) : new Rect(.5f*g.i,0,.5f,1);
        }
    }

    void Tint(Texture tex,float x,float y,float w,float h,int ink,float alpha)
    {
        Color c=RGB(ink);
        c.a=alpha;
        GUI.color=c;
        GUI.DrawTexture(new Rect(x,y,w,h),tex);
        GUI.color=Color.white;
    }

    void Soft(float x,float y,float w,float h,int ink,float radius,float alpha=1)
    {
        Color c=RGB(ink);
        c.a=alpha;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0f,radius);
    }

    void Diamond(float x,float y,float side,int ink)
    {
        float radius=side*.7071f;
        Tint(diamondMark,x-radius,y-radius,radius*2,radius*2,ink,1);
    }

    void ChapterCard()
    {
        var line=dialogue[lineIndex];
        int who=line.speaker;
        bool final=ending>0;
        int tint=who<0 ? amber : who==0 ? mint : rose;
        string title=final ? closingTitles[lastPage] : titles[act];
        float left=who<0 ? 140 : 495;
        const int ink=0x080e1b;
        Fill(0,0,1440,810,ink,.32f);
        Tint(shadeDown,0,274,1440,536,ink,.99f);
        float appear=SmoothStep(0,1,(Time.unscaledTime-spokenAt)/.24f);
        if(who<0 && lineIndex==0 && !final)
        {
            var old=GUI.matrix;
            GUIUtility.RotateAroundPivot(-4,new Vector2(1046,258));
            Sketch(act,1046,258+14*(1-appear));
            GUI.matrix=old;
        }
        if(who>=0)
        {
            Tint(shadeLeft,0,0,625,810,ink,.52f);
            Tint(portraits[who],-88,43,630,945,ink,.52f);
            GUI.DrawTexture(new Rect(-81,39,630,945),portraits[who]);
        }
        Tint(shadeDown,0,558,1440,252,ink,1);
        Fill(left,578,1325-left,1,tint,.49f);
        Fill(left,577,88,3,tint);
        Diamond(left-12,578,9,tint);
        Diamond(1331,578,5,tint);
        Text(left,512,184,58,who<0 ? "旁白" : who==0 ? "A" : "B",36,tint);
        if(line.inChat)
        {
            Soft(left+60,527,126,31,tint,6,.14f);
            Text(left+60,527,126,31,"QQ  ·  消息",15,tint,true);
        }
        string chapter=(final ? "终  章" : "第 0"+(act+1)+" 章")+"     /     "+title;
        Text(977,527,404,41,chapter,18,0xe1d5bf,true);
        Text(left,596+5*(1-appear),1326-left,105,line.text,26,0xfff8eb);
        for(int n=0;n<dialogue.Length;n++)
            Diamond(left+6+n*22,749,n==lineIndex?9:5,n<=lineIndex?tint:0x525768);
        bool reply=line.cue==Cue.Call;
        string Next(int i) => reply ? (i==0 ? "回敲一下" : "听一听") : "继续";
        if(Solo)
            Text(1070,725,270,46,Key(team[soloIndex],0)+"    "+Next(soloIndex)+"    ›",20,tint,true);
        else
            for(int i=0;i<2;i++)
            {
                bool ready=(pageReady & (1<<i))!=0;
                int accent=i==0?mint:rose;
                float x=852+i*250;
                Soft(x,727,223,43,accent,7,ready?.24f:.08f);
                Text(x,727,223,43,(i==0?"A     ":"B     ")+(ready?"已读，等待同伴":Key(team[i],0)+"  "+Next(i)),18,accent,true);
            }
    }
}
