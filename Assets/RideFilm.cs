using UnityEngine;
using System.Collections;
using System.IO;
using Starfall;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Park
{
    // Real-time review camera. Only active under -parkCheck -rideReview.
    IEnumerator FilmRides()
    {
        var l=land[1];var o=l.center;var p=o+sites[2];
        var cam=team[0].cam;
        var rect=cam.rect;var fov=cam.fieldOfView;var prev=RenderTexture.active;
        var surface=RenderTexture.GetTemporary(960,540,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,2);
        var image=new Texture2D(960,540,TextureFormat.RGB24,false);
        var folder=Path.Combine(albumPath,"Thrills");
        Directory.CreateDirectory(folder);
        int count=0;
        const float dt=1f/24;
        void Frame(V position,V target,float angle)
        {
            cam.rect=new Rect(0,0,1,1);
            cam.fieldOfView=angle;
            cam.transform.position=position;
            cam.transform.LookAt(target,V.up);
            cam.targetTexture=surface;cam.Render();
            RenderTexture.active=surface;
            image.ReadPixels(new Rect(0,0,960,540),0,0);
            image.Apply();
            File.WriteAllBytes(Path.Combine(folder,(count++).ToString("0000")+".jpg"),image.EncodeToJPG(94));
            RenderTexture.active=prev;
            cam.targetTexture=null;
        }
        void Tick()
        {
            TickRides(dt);
            foreach(var g in team)
            {
                g.elapsed+=dt;
                View(g);
                g.body.GetComponentInChildren<StudentRig>(true).Pose(dt,true,false,g.ride==SwingId);
            }
        }
        foreach(var g in team)
        {
            g.w=1;g.pass=true;g.Warp(Door(SwingId)+V.right*(g.i==0?-.57f:.57f));
            Board(g);
            Expect(g.ride==SwingId,"film boarding");
        }
        for(int k=0;k<216;k++)
        {
            Tick();
            if(k==0)yield return null;
            var rider=l.flying.seats[team[0].pick];
            var axis=V.ProjectOnPlane(rider.position-o-Swings,V.up).normalized;
            if(k<48)
                Frame(rider.TransformPoint(P(-2.32f,-.79f,.65f)),rider.position+rider.up*.39f,44);
            else if(k<125)
                Frame(o+Swings+P(-11+k*.056f,-22,6+k*.025f),o+Swings+V.up*7,51);
            else
                Frame(rider.position+axis*4.32f-rider.forward*3.52f+V.up*1.54f,rider.position+V.up*.49f,46);
            if(k%10==0)yield return null;
        }
        cam.fieldOfView=fov;
        foreach(var g in team)
        {
            Leave(g);
            g.Warp(Berth+V.right*CoasterCourse.Stop(g.i));
            Board(g);
            Expect(g.ride==2 && g.car==g.i,"film train");
            ConfirmRide(g);
            View(g);
            g.body.GetComponentInChildren<StudentRig>(true).Pose(.13f,true,false);
        }
        yield return null;
        for(int k=0;k<CeilToInt((CoasterCourse.Duration+2.65f)*24);k++)
        {
            float time=k*dt;
            if(time>=1.5f)Tick();
            else foreach(var g in team)View(g);
            // Record the live player's exact third-person camera.
            var view=cam.transform;
            Frame(view.position,view.position+view.forward,cam.fieldOfView);
            if(k%10==0)yield return null;
        }
        File.WriteAllText(Path.Combine(folder,"frames.txt"),count.ToString());
        cam.rect=rect;cam.fieldOfView=fov;cam.targetTexture=null;
        RenderTexture.ReleaseTemporary(surface);Destroy(image);
        foreach(var g in team){Leave(g);g.Warp(Spawn(g.i));g.first=false;View(g);}
        TickRides(0);
        Debug.Log("THRILL_FILM frames="+count);
    }
}
