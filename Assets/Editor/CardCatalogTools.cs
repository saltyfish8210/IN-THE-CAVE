using System.Collections.Generic;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 卡牌内容工具：生成/迁移/校验 CardDefinitionSO。实际行为规则在 Core。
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
                ApplyDefaultRules(card, definition);
                card.displayName = definition.DisplayName;

                CardVisualStyle style;
                if (CardVisualCatalog.Default.TryGet(definition.Kind, out style))
                {
                    card.backgroundColor = style.Background;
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

    /// <summary>把旧资产的 aiRole/soloDescription 等字段升级为新 schema，保留名称/颜色。</summary>
    [MenuItem("Tools/Battle/Migrate Card Assets To New Rules")]
    public static void MigrateCardAssetsToNewRules()
    {
        string[] guids = AssetDatabase.FindAssets("t:CardDefinitionSO");
        int migrated = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            CardDefinitionSO card = AssetDatabase.LoadAssetAtPath<CardDefinitionSO>(path);
            if (card == null) continue;

            CardDefinition definition = CardDefinitionDefaults.For(card.kind);
            if (string.IsNullOrWhiteSpace(card.displayName))
            {
                card.displayName = definition.DisplayName;
            }

            ApplyDefaultRules(card, definition);
            EditorUtility.SetDirty(card);
            migrated++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[CardCatalogTools] Migrated " + migrated + " CardDefinitionSO asset(s).");
    }

    [MenuItem("Tools/Battle/Migrate Enemy AI Profiles")]
    public static void MigrateEnemyAiProfiles()
    {
        string[] guids = AssetDatabase.FindAssets("t:BattleEnemyDefinitionSO");
        int migrated = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BattleEnemyDefinitionSO enemy = AssetDatabase.LoadAssetAtPath<BattleEnemyDefinitionSO>(path);
            if (enemy == null) continue;

            BattleEnemyAiProfile profile = BattleEnemyAiProfileDefaults.For(enemy.enemyId);
            bool hasCustomProfile = profile.OrderStyle != BattleAiOrderStyle.Adaptive
                                    || !string.IsNullOrWhiteSpace(profile.PersonalityPrompt);
            enemy.aiOrderStyle = profile.OrderStyle;
            enemy.personalityPrompt = hasCustomProfile ? profile.PersonalityPrompt : string.Empty;
            enemy.aiProfileConfigured = hasCustomProfile;
            EditorUtility.SetDirty(enemy);
            migrated++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[CardCatalogTools] Migrated " + migrated + " enemy AI profile(s).");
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
                result.Catalog, CardEffectRegistry.Default);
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

    private static void ApplyDefaultRules(CardDefinitionSO card, CardDefinition definition)
    {
        card.strengthSource = definition.StrengthSource;
        card.constantStrength = definition.ConstantStrength;
        card.strengthBonus = definition.StrengthBonus;
        card.effectKind = definition.Effect;
        card.effectMagnitude = definition.EffectMagnitude;
        card.effectMagnitude2 = definition.EffectMagnitude2;
        card.isBuddhaClass = definition.IsBuddhaClass;
        card.isPlaceholder = definition.IsPlaceholder;
        card.effectDescription = definition.EffectDescription;
        card.behaviorConfigured = true;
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
                result.Catalog, CardEffectRegistry.Default);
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

        if (GUILayout.Button("Migrate All Card Assets To New Rules"))
        {
            CardCatalogTools.MigrateCardAssetsToNewRules();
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
