using System;
using System.Linq;
using Starfall;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ModelCatalog))]
public sealed class ModelCatalogEditor : Editor
{
    const string AssetPath = "Assets/Resources/" + ModelCatalog.ResourceName + ".asset";
    static readonly ModelKey[] Keys = (ModelKey[])Enum.GetValues(typeof(ModelKey));
    static readonly string[] Labels =
    {
        "人物/A 齐刘海",
        "人物/B 侧马尾",
        "人物/兔耳发箍",
        "设施/旋转木马主体",
        "设施/单匹木马",
        "设施/大头贴机",
        "设施/过山车车厢",
        "设施/跳楼机座舱",
        "设施/碰碰车",
        "设施/鬼屋",
        "设施/摩天轮座舱",
        "设施/追逐者",
        "设施/游客",
        "结构/过山车轨道",
        "结构/升降塔",
        "结构/碰碰车场",
        "结构/摩天轮支架",
        "结构/摩天轮转盘",
        "结构/疏散门",
        "摊位/外壳",
        "摊位/兔耳商品",
        "摊位/玩偶",
        "摊位/套圈",
        "摊位/投篮",
        "摊位/棉花糖",
        "摊位/汽水",
        "摊位/许愿池",
        "摊位/广播",
        "摊位/导览牌",
        "园区/路灯",
        "园区/花盆",
        "园区/长椅",
        "园区/护栏",
        "园区/地面与背景",
        "园区/鬼屋走廊",
        "园区/互动标线",
        "园区/飞椅",
        "园区/海盗船",
        "园区/露台",
        "园区/喷泉"
    };
    int index, variant;
    public static ModelCatalog EnsureCatalog()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<ModelCatalog>(AssetPath);
        if (catalog)
        {
            var missing = Keys.Where(k => !catalog.entries.Any(e => e != null && e.key == k)).Select(k => new ModelOverride { key = k }).ToArray();
            if (missing.Length > 0)
            {
                catalog.entries = catalog.entries.Concat(missing).ToArray();
                EditorUtility.SetDirty(catalog);
            }

            return catalog;
        }

        catalog = CreateInstance<ModelCatalog>();
        catalog.entries = Keys.Select(key => new ModelOverride { key = key }).ToArray();
        AssetDatabase.CreateAsset(catalog, AssetPath);
        AssetDatabase.SaveAssets();
        return catalog;
    }

    [MenuItem("Starfall/模型替换")]
    static void Open() => Selection.activeObject = EnsureCatalog();
    public override void OnInspectorGUI()
    {
        var catalog = (ModelCatalog)target;
        EditorGUILayout.LabelField("星梦游乐园   /   模型替换", EditorStyles.boldLabel);
        index = EditorGUILayout.Popup("对象", index, Labels);
        var key = Keys[index];
        bool actor = key == ModelKey.PlayerA || key == ModelKey.PlayerB || key == ModelKey.Headband;
        if (actor)
            variant = 0;
        else
            variant = GUILayout.Toolbar(variant, new[] { "共用", "荒废", "营业" });
        var era = (Appearance)variant;
        int row = Array.FindIndex(catalog.entries, e => e.key == key && e.appearance == era);
        if (row < 0)
        {
            EditorGUILayout.HelpBox("当前沿用共用外观。可以单独配置这个时空。", MessageType.Info);
            if (GUILayout.Button("添加配置"))
            {
                Undo.RecordObject(catalog, "添加模型");
                Array.Resize(ref catalog.entries, catalog.entries.Length + 1);
                catalog.entries[catalog.entries.Length - 1] = new ModelOverride
                {
                    key = key,
                    appearance = era
                };
                EditorUtility.SetDirty(catalog);
            }
        }
        else
        {
            serializedObject.Update();
            var entry = serializedObject.FindProperty("entries").GetArrayElementAtIndex(row);
            void Field(string name, string label) => EditorGUILayout.PropertyField(entry.FindPropertyRelative(name), new GUIContent(label), true);
            Field("prefab", "美术预制体");
            Field("position", "位置偏移（米）");
            Field("rotation", "角度修正");
            Field("scale", "缩放倍率");
            if (key == ModelKey.PlayerA || key == ModelKey.PlayerB)
                Field("headband", "发箍位置（米）");
            serializedObject.ApplyModifiedProperties();
            var current = catalog.entries[row];
            if (current.prefab)
            {
                string issue = ModelCatalog.InvalidReason(current);
                if (issue != null)
                    EditorGUILayout.HelpBox(issue, MessageType.Error);
            }
            else
                EditorGUILayout.HelpBox(variant == 0 ? "留空使用原型外观。" : "留空使用共用外观。", MessageType.Info);
        }

        EditorGUILayout.HelpBox("仅替换显示模型。保留原始根节点的比例。角色脚底对齐原点，面朝局部 -Z。", MessageType.None);
        if (GUILayout.Button("保存并应用"))
        {
            AssetDatabase.SaveAssets();
            if (Application.isPlaying && catalog == Resources.Load<ModelCatalog>(ModelCatalog.ResourceName))
                foreach (var session in FindObjectsOfType<Park>())
                    session.RefreshModels(catalog);
        }
    }
}
