using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class CardEffectExtensionTests
    {
        private sealed class GainFaithSelfEffect : ICardSelfEffectRule
        {
            public const string EffectId = "TestGainFaith";

            public string RuleId { get { return EffectId; } }

            public bool Matches(CardKind card)
            {
                return card == CardKind.Statue;
            }

            public void Apply(BattleEffectContext context, BattleSide owner, CardKind card)
            {
                context.AddFaithDelta(owner, 1, EffectId);
            }
        }

        [Test]
        public void CustomEffect_IsAppliedWithoutEngineChanges()
        {
            CardEffectCatalog effects = new CardEffectCatalog(
                new ICardSelfEffectRule[] { new GainFaithSelfEffect() },
                new ICardPlayEffectRule[0],
                new IMatchupRule[0]);

            CardKind[] hand = BattleFixtures.Repeat(CardKind.Statue, 3);
            CardKind[] draw = BattleFixtures.Repeat(CardKind.Statue, 2);
            CardKind[] deck = BattleFixtures.Repeat(CardKind.Statue, 5);

            FixedBattleDealer dealer = new FixedBattleDealer(
                BattleConfig.Default, hand, draw, hand, draw);

            BattleEngine engine = new BattleEngine(
                BattleConfig.Default, 12345, deck, deck, effects, dealer);

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            // 自定义 statue 自效果：双方 FAITH 已是 3，+1 溢出转为 HOPE+1（2->3），
            // FAITH 从 0 开始；证明引擎不感知具体牌种、只执行 catalog 规则。
            Assert.AreEqual(0, engine.Player.Faith);
            Assert.AreEqual(0, engine.Enemy.Faith);
            Assert.AreEqual(3, engine.Player.Hope);
            Assert.AreEqual(3, engine.Enemy.Hope);
        }
    }
}
