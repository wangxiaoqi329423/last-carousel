using UnityEngine;
using Starfall;
using static Starfall.ParkLayout;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Park
{
    // Adapter for the two callers of the same ride. No renderer or prefab lookup.
    Transform Bug(Guest g) => g.i == 1 ? land[g.w].buggy2 : land[g.w].buggy;
    static float Flat(V p) => new Vector2(p.x, p.z).magnitude;
    // Keep the walkable waiting area, view and dismount common to all rides.
    void Platform(Guest g,int id)
    {
        var center=id==2 ? Berth : Door(id);
        if(g.localBoarding && id!=2)center=g.departure;
        if(g.localBoarding && id==2)center=Berth+V.right*CoasterCourse.Stop(g.car);
        bool leaving=g.localBoarding && g.ride<0;
        if(leaving && (id>=3 && id<=6 || id==SwingId))center=Door(id)+V.right*(id==5?2.21f:2.94f);
        if(leaving && id==0)center=sites[0]+P(7.31f,g.i==0?-.41f:.41f);
        var facing=(id==2||id==7)?V.back:V.forward;
        float side=g.localBoarding && id!=2 ? 0 : (g.i==0?-1:1)*(g.localBoarding?.41f:.59f);
        V point=center+V.right*side;
        // The other guest may already be standing at the usual exit.
        for(int k=0;k<6;k++)
        {
            var candidate=center+V.right*(k%2==0?side:-side)-facing*(k/2*.79f);
            V bottom=Offset(g.w)+candidate+V.up*.37f;
            if(!Physics.CheckCapsule(bottom,bottom+V.up*1.05f,.346f,~0,QueryTriggerInteraction.Ignore))
            {
                point=candidate;
                break;
            }
        }
        g.body.gameObject.SetActive(true);
        g.first=false;
        g.cam.cullingMask|=1<<(12+g.i);
        g.yaw=facing.z>0?0:180;
        g.pitch=12;
        if(g.localBoarding && id!=2)
        {
            V inward=V.ProjectOnPlane(sites[id]-center,V.up);
            if(inward.sqrMagnitude>.01f){facing=inward.normalized;g.yaw=Atan2(facing.x,facing.z)*Rad2Deg;}
        }
        if(leaving && (id==0 || id>=3 && id<=6 || id==SwingId))
        {
            facing=id==0?V.right:V.back;
            g.yaw=id==0?90:180;
        }
        g.body.rotation=Quaternion.LookRotation(-facing);
        g.stick=Vector2.zero;
        g.Warp(point);
        g.cc.Move(V.down*.25f);
        g.near=-1;
        if(g.ride<0)g.localBoarding=false;
    }

    bool Reachable(Guest g,int id)
    {
        if(id==2)return Abs(g.At.x-Berth.x)<4.15f && Abs(g.At.z-Berth.z)<1.25f && Abs(g.At.y-Deck)<.26f;
        V d=Door(id)-g.At;
        d.y=0;
        if(d.sqrMagnitude>=2.26f*2.26f)return false;
        if(d.sqrMagnitude<.01f)return true;
        var start=g.cc.transform.position+V.up*.81f;
        if(!Physics.Raycast(start,d.normalized,out var hit,d.magnitude,~0,QueryTriggerInteraction.Ignore))return true;
        return hit.collider is CharacterController;
    }

    int Nearest(Guest g)
    {
        int n = 0;
        for (int j = 1; j < sites.Length; j++)
            if (Flat(g.At - Door(j)) < Flat(g.At - Door(n)))
                n = j;
        return n;
    }
}
