using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using static Starfall.PhotoStudio;
using static UnityEngine.Mathf;

public partial class Park
{
    readonly Texture2D[] portraits = new Texture2D[2], avatars = new Texture2D[2];
    Texture2D shadeDown, shadeLeft, diamondMark;

    static Texture2D FadeTexture(bool horizontal)
    {
        var tex = new Texture2D(horizontal ? 128 : 1, horizontal ? 1 : 128, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for(int i=0;i<128;i++)
            tex.SetPixel(horizontal ? i : 0, horizontal ? 0 : i, new Color(1,1,1,1-SmoothStep(0,1,i/127f)));
        tex.Apply(false,true);
        return tex;
    }

    // Render the same character prefabs as the photo booth, once per game.
    void PreparePortraits()
    {
        // A texture keeps pivots local to each split-screen group at any DPI.
        diamondMark=new Texture2D(64,64,TextureFormat.RGBA32,true);
        diamondMark.wrapMode=TextureWrapMode.Clamp;
        for(int y=0;y<64;y++)
        for(int x=0;x<64;x++)
            diamondMark.SetPixel(x,y,new Color(1,1,1,Clamp01(32-Abs(x-31.5f)-Abs(y-31.5f))));
        diamondMark.Apply(true,true);
        shadeDown = FadeTexture(false);
        shadeLeft = FadeTexture(true);
        var stage = Obj("Dialogue studio", P(470,0));
        var lens = Obj("Portrait camera", P(0,-4,1.16f),stage).gameObject.AddComponent<Camera>();
        lens.enabled = false;
        lens.clearFlags = CameraClearFlags.SolidColor;
        lens.backgroundColor = Color.clear;
        lens.orthographic = true;
        lens.orthographicSize = .61f;
        lens.farClipPlane = 6;
        lens.cullingMask = 1 << 30;
        var previous = RenderTexture.active;
        const int w=600,h=900;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
        lens.targetTexture=rt;
        lens.aspect=(float)w/h;
        try
        {
            for(int i=0;i<2;i++)
            {
                var actor=Obj("Portrait",Vector3.zero,stage);
                actor.localRotation=Quaternion.Euler(0,i==0 ? -16 : -9,0);
                views.AttachPlayer(actor,i,false,true);
                foreach(var t in actor.GetComponentsInChildren<Transform>(true)) t.gameObject.layer=30;
                lens.Render();
                RenderTexture.active=rt;
                var pic=portraits[i]=new Texture2D(w,h,TextureFormat.RGBA32,false);
                pic.ReadPixels(new Rect(0,0,w,h),0,0);
                var pixels=pic.GetPixels32();
                var icon=avatars[i]=new Texture2D(256,256,TextureFormat.RGBA32,true);
                var face=new Color32[256*256];
                for(int y=0;y<256;y++)
                for(int x=0;x<256;x++)
                {
                    int u=w/2+(x-128)*5/4, v=Clamp(687+(y-128)*5/4,0,h-1);
                    Color32 color=pixels[v*w+u];
                    if(color.a<128)color=RGB(i==0 ? 0x95d9dc : 0xffbfbc);
                    color.a=(byte)(255*Clamp01(127.8f-Vector2.Distance(new Vector2(x,y),new Vector2(127.5f,127.5f))));
                    face[y*256+x]=color;
                }
                icon.SetPixels32(face);
                icon.Apply(true,true);
                pic.Apply(false,true);
                actor.gameObject.SetActive(false);
            }
        }
        finally
        {
            lens.targetTexture=null;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(rt);
            stage.gameObject.SetActive(false);
            Destroy(stage.gameObject);
        }
    }

    void DisposePortraits()
    {
        foreach(var tex in portraits) if(tex)Destroy(tex);
        foreach(var tex in avatars) if(tex)Destroy(tex);
        if(diamondMark)Destroy(diamondMark);
        if(shadeDown)Destroy(shadeDown);
        if(shadeLeft)Destroy(shadeLeft);
    }
}
