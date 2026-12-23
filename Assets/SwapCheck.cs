using System.Collections;
using Starfall;
using UnityEngine;
using static Starfall.ParkLayout;

public partial class Park
{
    IEnumerator CheckBindings()
    {
        var actor = team[0];
        var controller = actor.cc;
        var rider = land[0].ponies[0];
        var playerOrigin = controller.transform.position;
        var seat = rider.TransformPoint(SeatOffset(0, 0));
        var booth = land[0].origin.Find("PhotoBooth");
        var door = Door(1);
        var colliders = FindObjectsOfType<Collider>().Length;
        var original = Resources.Load<ModelCatalog>(ModelCatalog.ResourceName);
        var test = ScriptableObject.CreateInstance<ModelCatalog>();
        var prop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        prop.name = "QA replacement";
        prop.SetActive(false);
        var player = new ModelOverride
        {
            key = ModelKey.PlayerA,
            prefab = prop,
            position = Vector3.up,
            scale = Vector3.one * .45f,
            headband = Vector3.up * 1.62f
        };
        bool rejected = ModelCatalog.InvalidReason(player) != null;
        Destroy(prop.GetComponent<Collider>());
        yield return null;
        var pony = new ModelOverride
        {
            key = ModelKey.Pony,
            prefab = prop,
            rotation = Vector3.right * 30,
            scale = Vector3.one * 2
        };
        var photoBooth = new ModelOverride
        {
            key = ModelKey.PhotoBooth,
            appearance = Appearance.Ruins,
            prefab = prop,
            position = Vector3.up * 2,
            scale = Vector3.one * 3
        };
        test.entries = new[]
        {
            player,
            pony,
            photoBooth
        };
        views.Refresh(test);
        yield return null;
        bool HasSphere(Transform node) => node.GetComponentsInChildren<MeshFilter>(true).Length > 0 && System.Array.Exists(node.GetComponentsInChildren<MeshFilter>(true), m => m.sharedMesh == prop.GetComponent<MeshFilter>().sharedMesh);
        var portrait = Obj("Photo test", Vector3.right * 460);
        views.AttachPlayer(portrait, 0, true, true);
        bool ok = rejected && original && original.entries.Length >= System.Enum.GetNames(typeof(ModelKey)).Length && actor.cc == controller && controller.transform.position == playerOrigin && actor.ears.localPosition == player.headband && seat == rider.TransformPoint(SeatOffset(0, 0)) && Door(1) == door && booth.GetComponentInChildren<MeshCollider>().sharedMesh == prop.GetComponent<MeshFilter>().sharedMesh && HasSphere(actor.body) && !HasSphere(team[1].body) && HasSphere(portrait) && HasSphere(rider) && HasSphere(booth) && !HasSphere(land[1].origin.Find("PhotoBooth")) && act == 0 && !split;
        Destroy(portrait.gameObject);
        views.Refresh(original);
        yield return null;
        ok &= !HasSphere(actor.body) && !HasSphere(rider) && !HasSphere(booth) && actor.cc == controller && actor.cc.enabled && colliders == FindObjectsOfType<Collider>().Length;
        Destroy(test);
        Destroy(prop);
        if (!ok)
        {
            Debug.LogError("MODEL_SWAP_FAILED");
            Application.Quit(2);
            yield break;
        }

        Debug.Log("MODEL_SWAP_OK");
    }
}
