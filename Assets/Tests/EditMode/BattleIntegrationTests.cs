using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using NUnit.Framework;
using UnityEditor;

namespace InTheCave.Battle.Tests
{
    /// <summary>
    /// 用真实随包资产跑完整战斗：验证 SO → Core、AI 选序、逐对结算、回合推进、结束条件和资源不变量。
    /// </summary>
    public class BattleIntegrationTests
    {
        private const string CardsPath = "Assets/Battle/Data/CardCatalog.asset";
        private const string EnemyFolder = "Assets/Battle/Data/";

        [TestCase("Enemy_TheStupid", "the stupid")]
        [TestCase("Enemy_TheLittle", "the little")]
        [TestCase("Enemy_TheLost", "the lost")]
        [TestCase("Enemy_TheSorrowful", "the sorrowful")]
        [TestCase("Enemy_Leader", "leader")]
        public void FullBattle_WithShippedAssets_TerminatesAndKeepsInvariants(string assetName, string enemyId)
        {
            CardCatalog cards = LoadCards();
            BattleEnemyDefinition enemy = LoadEnemy(assetName);

            Assert.AreEqual(enemyId, enemy.Id);

            for (int seed = 1; seed <= 5; seed++)
            {
                BattleRun result = Run(cards, enemy, seed);
                Assert.AreEqual(BattlePhase.BattleEnded, result.Engine.Phase, enemyId + " seed " + seed);
                Assert.AreNotEqual(BattleOutcome.None, result.Engine.Outcome, enemyId + " seed " + seed);
                Assert.LessOrEqual(result.Rounds, 30, enemyId + " seed " + seed + " should terminate");
            }
        }

        [TestCase("Enemy_TheStupid", "the stupid")]
        [TestCase("Enemy_Leader", "leader")]
        public void SameSeed_ProducesSameBattle(string assetName, string enemyId)
        {
            CardCatalog cards = LoadCards();
            BattleEnemyDefinition enemy = LoadEnemy(assetName);

            BattleRun first = Run(cards, enemy, 12345);
            BattleRun second = Run(cards, enemy, 12345);

            Assert.AreEqual(first.Engine.Outcome, second.Engine.Outcome, enemyId);
            Assert.AreEqual(first.Rounds, second.Rounds, enemyId);
            Assert.AreEqual(first.Engine.ResolvedPairs.Count, second.Engine.ResolvedPairs.Count, enemyId);
            Assert.AreEqual(first.Engine.Log.Count, second.Engine.Log.Count, enemyId);

            for (int i = 0; i < first.Engine.ResolvedPairs.Count; i++)
            {
                PairResolution a = first.Engine.ResolvedPairs[i];
                PairResolution b = second.Engine.ResolvedPairs[i];
                Assert.AreEqual(a.PlayerCard, b.PlayerCard, enemyId + " pair " + i);
                Assert.AreEqual(a.EnemyCard, b.EnemyCard, enemyId + " pair " + i);
                Assert.AreEqual(a.PlayerStrength, b.PlayerStrength, enemyId + " pair " + i);
                Assert.AreEqual(a.EnemyStrength, b.EnemyStrength, enemyId + " pair " + i);
                Assert.AreEqual(a.Outcome, b.Outcome, enemyId + " pair " + i);
            }
        }

        private static BattleRun Run(CardCatalog cards, BattleEnemyDefinition enemy, int seed)
        {
            BattleConfig config = BattleConfig.Default;
            CardKind[] playerDeck = enemy.HasPlayerDeck
                ? enemy.PlayerDeck.ToArray()
                : BattleContent.PlayerDeck.ToArray();

            BattleEngine engine = new BattleEngine(
                config, seed, playerDeck, enemy.Deck, enemy.DisplayName,
                cards, CardEffectRegistry.Default);

            BattleRng playerAiRng = BattleRng.Derive(seed, 3);
            BattleRng enemyAiRng = new BattleRng(unchecked((ulong)(uint)seed));

            engine.StartBattle();

            int guard = 0;
            while (engine.Phase != BattlePhase.BattleEnded && guard++ < 500)
            {
                AssertBounds(engine, config, enemy.Id);

                if (engine.Phase == BattlePhase.OrderChoose)
                {
                    IReadOnlyList<int> playerOrder = BattleAi.ChooseOrder(
                        engine.CreateAiView(BattleSide.Player), config, cards,
                        CardEffectRegistry.Default, playerAiRng);
                    IReadOnlyList<int> enemyOrder = BattleAi.ChooseOrder(
                        engine.CreateAiView(BattleSide.Enemy), config, cards,
                        CardEffectRegistry.Default, enemyAiRng, enemy.AiProfile);

                    Assert.IsTrue(engine.TryLockOrder(BattleSide.Player, playerOrder), enemy.Id + " player order");
                    Assert.IsTrue(engine.TryLockOrder(BattleSide.Enemy, enemyOrder), enemy.Id + " enemy order");
                }
                else if (engine.CanResolveNextPair)
                {
                    engine.ResolveNextPair();
                }
                else if (engine.CanBeginNextRound)
                {
                    engine.BeginNextRound();
                }
                else
                {
                    Assert.Fail(enemy.Id + " stuck in phase " + engine.Phase);
                }
            }

            Assert.Less(guard, 500, enemy.Id + " did not terminate");
            return new BattleRun(engine, engine.RoundNumber);
        }

        private static void AssertBounds(BattleEngine engine, BattleConfig config, string label)
        {
            Assert.GreaterOrEqual(engine.Player.Hope, 0, label);
            Assert.LessOrEqual(engine.Player.Hope, config.MaxHope, label);
            Assert.GreaterOrEqual(engine.Player.Faith, 0, label);
            Assert.LessOrEqual(engine.Player.Faith, config.MaxFaith, label);
            Assert.GreaterOrEqual(engine.Enemy.Hope, 0, label);
            Assert.LessOrEqual(engine.Enemy.Hope, config.MaxHope, label);
            Assert.GreaterOrEqual(engine.Enemy.Faith, 0, label);
            Assert.LessOrEqual(engine.Enemy.Faith, config.MaxFaith, label);
        }

        private static CardCatalog LoadCards()
        {
            CardCatalogSO catalog = AssetDatabase.LoadAssetAtPath<CardCatalogSO>(CardsPath);
            Assert.IsNotNull(catalog, "CardCatalog.asset is missing.");
            CardCatalogBuildResult result = catalog.Build();
            Assert.IsFalse(result.HasErrors, string.Join(" ", result.Errors));
            return result.Catalog;
        }

        private static BattleEnemyDefinition LoadEnemy(string assetName)
        {
            BattleEnemyDefinitionSO asset = AssetDatabase.LoadAssetAtPath<BattleEnemyDefinitionSO>(
                EnemyFolder + assetName + ".asset");
            Assert.IsNotNull(asset, assetName + ".asset is missing.");
            return asset.ToDefinition();
        }

        private readonly struct BattleRun
        {
            public BattleRun(BattleEngine engine, int rounds)
            {
                Engine = engine;
                Rounds = rounds;
            }

            public BattleEngine Engine { get; }
            public int Rounds { get; }
        }
    }
}
