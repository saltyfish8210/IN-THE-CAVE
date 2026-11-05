using System.Collections.Generic;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 卡牌内容工具：
/// - 校验 SO 目录（重复、缺失、规则文案）；
/// - 从代码内置目录一键生成默认 CardDefinitionSO 资产。
/// 行为规则仍在 Core，这里只处理“内容资产”。
/// </summary>
public static class CardCatalogTools
{
    private const string CardFolder = "Assets/Battle/Data/Cards";
    private const string CatalogPath = "Assets/Battle/Data/CardCatalog.asset";

    [MenuItem("Tools/Battle/Create Default Card Assets")]
    public static void CreateDefaultCardAssets()
    {
        EnsureFolder("Assets/Battle/Data");
        EnsureFolder(CardFolder);

        List<CardDefinitionSO> assets = new List<CardDefinitionSO>();
        int created = 0;

        foreach (CardDefinition definition in CardCatalog.Default.All)
        {
            string path = CardFolder + "/Card_" + definition.Kind + ".asset";
            CardDefinitionSO card = AssetDatabase.LoadAssetAtPath<CardDefinitionSO>(path);
            if (card == null)
            {
                card = ScriptableObject.CreateInstance<CardDefinitionSO>();
                card.kind = definition.Kind;
                card.displayName = definition.DisplayName;
                card.aiRole = definition.AiProfile.Role;
                card.aiPriority = definition.AiProfile.Priority;

                CardVisualStyle style;
                if (CardVisualCatalog.Default.TryGet(definition.Kind, out style))
                {
                    card.backgroundColor = style.Background;
                    card.soloDescription = style.Description;
                }

                AssetDatabase.CreateAsset(card, path);
                created++;
            }

            assets.Add(card);
        }

        CardCatalogSO catalog = AssetDatabase.LoadAssetAtPath<CardCatalogSO>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<CardCatalogSO>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }
        catalog.cards = assets.ToArray();
        EditorUtility.SetDirty(catalog);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = catalog;
        EditorGUIUtility.PingObject(catalog);

        Debug.Log("[CardCatalogTools] Created " + created + " card asset(s); catalog: "
                  + CatalogPath);
    }

    [MenuItem("Tools/Battle/Validate Card Catalogs")]
    public static void ValidateAllCatalogs()
    {
        string[] guids = AssetDatabase.FindAssets("t:CardCatalogSO");
        if (guids.Length == 0)
        {
            Debug.LogWarning("[CardCatalogTools] No CardCatalogSO assets found.");
            return;
        }

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            CardCatalogSO catalog = AssetDatabase.LoadAssetAtPath<CardCatalogSO>(path);
            if (catalog == null) continue;

            CardCatalogBuildResult result = catalog.Build();
            foreach (string error in result.Errors)
            {
                Debug.LogError("[CardCatalogTools] " + path + ": " + error);
            }
            foreach (string warning in result.Warnings)
            {
                Debug.LogWarning("[CardCatalogTools] " + path + ": " + warning);
            }

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                result.Catalog, CardEffectCatalog.Default, BattleRuleCatalog.Default);
            foreach (string issue in issues)
            {
                Debug.LogError("[CardCatalogTools] " + path + ": " + issue);
            }

            if (!result.HasErrors && issues.Count == 0)
            {
                Debug.Log("[CardCatalogTools] " + path + " is valid.");
            }
        }
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            string name = System.IO.Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}

[CustomEditor(typeof(CardCatalogSO))]
public sealed class CardCatalogSOEditor : Editor
{
    private string _report;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();
        if (GUILayout.Button("Validate This Catalog"))
        {
            CardCatalogSO catalog = (CardCatalogSO)target;
            CardCatalogBuildResult result = catalog.Build();

            List<string> lines = new List<string>();
            foreach (string error in result.Errors)
            {
                lines.Add("ERROR: " + error);
            }
            foreach (string warning in result.Warnings)
            {
                lines.Add("WARN: " + warning);
            }

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                result.Catalog, CardEffectCatalog.Default, BattleRuleCatalog.Default);
            foreach (string issue in issues)
            {
                lines.Add("ERROR: " + issue);
            }

            _report = lines.Count == 0
                ? "Catalog is valid (" + result.Catalog.All.Count + " cards)."
                : string.Join("\n", lines);
        }

        if (GUILayout.Button("Create / Refresh Default Card Assets"))
        {
            CardCatalogTools.CreateDefaultCardAssets();
        }

        if (!string.IsNullOrEmpty(_report))
        {
            EditorGUILayout.HelpBox(
                _report,
                _report.StartsWith("Catalog is valid")
                    ? MessageType.Info
                    : MessageType.Warning);
        }
    }
}
