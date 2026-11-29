using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using NUnit.Framework;
using UnityEditor;

namespace InTheCave.Battle.Tests
{
    /// <summary>
    /// 直接加载随包敌人资产，确保“只有 the stupid 使用特殊 profile”的配置不会回退。
    /// </summary>
    public class BattleEnemyDefinitionSOTests
    {
        private const string DataFolder = "Assets/Battle/Data/";

        [TestCase("Enemy_TheStupid", "the stupid", BattleAiOrderStyle.StrengthDescending, true, BattleAiRiskStyle.Conservative)]
        [TestCase("Enemy_TheLittle", "the little", BattleAiOrderStyle.Adaptive, false, BattleAiRiskStyle.SlightlyAggressive)]
        [TestCase("Enemy_TheLost", "the lost", BattleAiOrderStyle.Adaptive, false, BattleAiRiskStyle.Aggressive)]
        [TestCase("Enemy_TheSorrowful", "the sorrowful", BattleAiOrderStyle.Adaptive, false, BattleAiRiskStyle.SlightlyConservative)]
        [TestCase("Enemy_Leader", "leader", BattleAiOrderStyle.Adaptive, false, BattleAiRiskStyle.Perfect)]
        public void ShippedEnemyProfile_OnlyStupidHasCustomPersonality(
            string assetName,
            string enemyId,
            BattleAiOrderStyle expectedStyle,
            bool hasCustomProfile,
            BattleAiRiskStyle expectedRisk)
        {
            BattleEnemyDefinitionSO asset = AssetDatabase.LoadAssetAtPath<BattleEnemyDefinitionSO>(
                DataFolder + assetName + ".asset");
            Assert.IsNotNull(asset, assetName + ".asset is missing.");
            Assert.AreEqual(enemyId, asset.enemyId, assetName + " enemyId");

            BattleEnemyDefinition definition = asset.ToDefinition();

            Assert.AreEqual(expectedStyle, definition.AiProfile.OrderStyle, assetName + " order style");
            Assert.AreEqual(expectedRisk, definition.AiProfile.RiskStyle, assetName + " risk style");
            Assert.AreEqual(
                hasCustomProfile,
                !string.IsNullOrWhiteSpace(definition.AiProfile.PersonalityPrompt),
                assetName + " personality prompt");
            Assert.AreEqual(BattleConfig.Default.DeckSize, definition.Deck.Count, assetName + " deck size");
        }
    }
}
