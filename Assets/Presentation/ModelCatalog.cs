using System;
using UnityEngine;

namespace Starfall
{
    // Explicit values keep serialized overrides valid if the list is rearranged.
    public enum ModelKey
    {
        PlayerA = 1,
        PlayerB = 2,
        Headband = 3,
        Carousel = 10,
        Pony = 11,
        PhotoBooth = 12,
        CoasterCar = 13,
        LiftCar = 14,
        BumperCar = 15,
        Manor = 16,
        Cabin = 17,
        Pursuer = 18,
        Visitor = 19,
        Track = 20,
        Tower = 21,
        Arena = 22,
        WheelSupports = 23,
        WheelRim = 24,
        ExitGate = 25,
        Stall = 30,
        RabbitCap = 31,
        Plush = 32,
        Rings = 33,
        Hoops = 34,
        Sugar = 35,
        Cola = 36,
        Wish = 37,
        Radio = 38,
        Post = 39,
        Lantern = 40,
        Planter = 41,
        Bench = 42,
        Fence = 43,
        Landscape = 50,
        Corridor = 51,
        Markers = 52,
        Swings = 53,
        Ship = 54,
        Cafe = 55,
        Fountain = 56
    }

    public enum Appearance
    {
        Shared,
        Ruins,
        Festival
    }

    [Serializable]
    public sealed class ModelOverride
    {
        public ModelKey key = ModelKey.PlayerA;
        public Appearance appearance;
        public GameObject prefab;
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale = Vector3.one;
        [Tooltip("玩家专用。相对脚底的头饰位置，单位为米。")]
        public Vector3 headband = Vector3.up * 1.84f;
    }

    [CreateAssetMenu(menuName = "Starfall/Model Catalog")]
    public sealed class ModelCatalog : ScriptableObject
    {
        public const string ResourceName = "ParkModels";
        public ModelOverride[] entries = Array.Empty<ModelOverride>();
        public ModelOverride Resolve(ModelKey key, Appearance era)
        {
            ModelOverride shared = null;
            foreach (var entry in entries)
            {
                if (entry == null || entry.key != key || !entry.prefab)
                    continue;
                if (entry.appearance == era)
                    return entry;
                if (entry.appearance == Appearance.Shared)
                    shared = entry;
            }

            return shared;
        }

        // Check before Instantiate. A prefab's Awake must not change game state or spawn colliders.
        public static string InvalidReason(ModelOverride entry)
        {
            if (entry == null || !entry.prefab)
                return "未指定模型";
            if (entry.scale.x <= 0 || entry.scale.y <= 0 || entry.scale.z <= 0)
                return "缩放应大于零";
            if (!entry.prefab.GetComponentInChildren<Renderer>(true))
                return "没有可见的渲染组件";
            foreach (var component in entry.prefab.GetComponentsInChildren<Component>(true))
            {
                if (component is Transform || component is MeshFilter || component is Renderer || component is Animator || component is LODGroup)
                    continue;
                return "请使用纯美术预制体，移除 " + (component ? component.GetType().Name : "丢失的脚本");
            }

            return null;
        }
    }
}
