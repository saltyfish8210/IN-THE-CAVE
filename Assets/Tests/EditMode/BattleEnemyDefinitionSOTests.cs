using InTheCave.Battle.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace InTheCave.Battle.Tests
{
    /// <summary>
    /// 直接加载随包敌人资产，确保“只有 the stupid 使用特殊 profile”的配置不会回退。
    /// BattleEnemyDefinitionSO 在 Assembly-CSharp，测试程序集不能直接引用，因此走 SerializedObject。
    /// </summary>
    public class BattleEnemyDefinitionSOTests
    {
        private const string DataFolder = "Assets/Battle/Data/";

        [TestCase("Enemy_TheStupid", "the stupid", 1, true)]
        [TestCase("Enemy_TheLittle", "the little", 0, false)]
        [TestCase("Enemy_TheLost", "the lost", 0, false)]
        [TestCase("Enemy_TheSorrowful", "the sorrowful", 0, false)]
        [TestCase("Enemy_Leader", "leader", 0, false)]
        public void ShippedEnemyProfile_OnlyStupidHasCustomPersonality(
            string assetName, string enemyId, int expectedStyle, bool hasCustomProfile)
        {
            Object asset = AssetDatabase.LoadAssetAtPath<Object>(DataFolder + assetName + ".asset");
            Assert.IsNotNull(asset, assetName + ".asset is missing.");

            SerializedObject serialized = new SerializedObject(asset);
            Assert.AreEqual(enemyId, serialized.FindProperty("enemyId").stringValue, assetName + " enemyId");
            Assert.AreEqual(expectedStyle, serialized.FindProperty("aiOrderStyle").enumValueIndex, assetName + " order style");
            Assert.AreEqual(hasCustomProfile, serialized.FindProperty("aiProfileConfigured").boolValue, assetName + " configured");
            Assert.AreEqual(
                hasCustomProfile,
                !string.IsNullOrWhiteSpace(serialized.FindProperty("personalityPrompt").stringValue),
                assetName + " personality prompt");
            Assert.AreEqual(
                BattleConfig.Default.DeckSize,
                serialized.FindProperty("deck").arraySize,
                assetName + " deck size");
        }
    }
}
