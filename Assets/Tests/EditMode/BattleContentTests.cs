using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleContentTests
    {
        [Test]
        public void PlayerDeck_HasTwoPersonTwoStatueOneCorpse()
        {
            Assert.AreEqual(2, BattleContent.PlayerDeck.Count(c => c == CardKind.Person));
            Assert.AreEqual(2, BattleContent.PlayerDeck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, BattleContent.PlayerDeck.Count(c => c == CardKind.Corpse));
            Assert.AreEqual(5, BattleContent.PlayerDeck.Count);
        }

        [Test]
        public void StupidDeck_HasTwoPersonTwoStatueOneFool()
        {
            BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition("the stupid");

            Assert.AreEqual("The Stupid", definition.DisplayName);
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Person));
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Fool));
            Assert.AreEqual(5, definition.Deck.Count);
        }

        [Test]
        public void LittleDeck_HasTwoPersonTwoStatueOneChild()
        {
            BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition("the little");

            Assert.AreEqual("The Little", definition.DisplayName);
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Person));
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Child));
            Assert.AreEqual(5, definition.Deck.Count);
        }

        [Test]
        public void LostDeck_HasTwoPersonTwoStatueOneCave()
        {
            BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition("the lost");

            Assert.AreEqual("The Lost", definition.DisplayName);
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Person));
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Cave));
            Assert.AreEqual(5, definition.Deck.Count);
        }

        [Test]
        public void SorrowfulDeck_HasTwoPersonOneStatueOneHeadlessBuddhaOneSilence()
        {
            BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition("the sorrowful");

            Assert.AreEqual("The Sorrowful", definition.DisplayName);
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Person));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.HeadlessBuddha));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Silence));
            Assert.AreEqual(5, definition.Deck.Count);
        }

        [Test]
        public void LeaderDeck_AndPostSorrowfulPlayerDeck()
        {
            BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition("leader");

            Assert.AreEqual("The Leader", definition.DisplayName);
            Assert.AreEqual(2, definition.Deck.Count(c => c == CardKind.Person));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.GiantBuddha));
            Assert.AreEqual(1, definition.Deck.Count(c => c == CardKind.Corpse));
            Assert.AreEqual(5, definition.Deck.Count);

            // 战胜 the sorrowful 后玩家牌组改为：2人/1像/1尸体/1坚定。
            Assert.IsTrue(definition.HasPlayerDeck);
            Assert.AreEqual(5, definition.PlayerDeck.Count);
            Assert.AreEqual(2, definition.PlayerDeck.Count(c => c == CardKind.Person));
            Assert.AreEqual(1, definition.PlayerDeck.Count(c => c == CardKind.Statue));
            Assert.AreEqual(1, definition.PlayerDeck.Count(c => c == CardKind.Corpse));
            Assert.AreEqual(1, definition.PlayerDeck.Count(c => c == CardKind.Resolute));
        }

        [Test]
        public void EnemyAiProfiles_OnlyStupidHasSpecialPersonality()
        {
            Assert.AreEqual(BattleAiOrderStyle.StrengthDescending,
                BattleContent.GetEnemyDefinition("the stupid").AiProfile.OrderStyle);

            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleContent.GetEnemyDefinition("the little").AiProfile.OrderStyle);
            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleContent.GetEnemyDefinition("the lost").AiProfile.OrderStyle);
            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleContent.GetEnemyDefinition("the sorrowful").AiProfile.OrderStyle);
            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleContent.GetEnemyDefinition("leader").AiProfile.OrderStyle);

            Assert.AreEqual(BattleAiRiskStyle.SlightlyAggressive,
                BattleContent.GetEnemyDefinition("the little").AiProfile.RiskStyle);
            Assert.AreEqual(BattleAiRiskStyle.Aggressive,
                BattleContent.GetEnemyDefinition("the lost").AiProfile.RiskStyle);
            Assert.AreEqual(BattleAiRiskStyle.SlightlyConservative,
                BattleContent.GetEnemyDefinition("the sorrowful").AiProfile.RiskStyle);
            Assert.AreEqual(BattleAiRiskStyle.Perfect,
                BattleContent.GetEnemyDefinition("leader").AiProfile.RiskStyle);
        }

        [Test]
        public void UnknownEnemyId_FallsBackToStupid()
        {
            BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition("nobody");

            Assert.AreEqual(BattleContent.DefaultEnemyId, definition.Id);
        }

        [Test]
        public void EnemyLookup_IsCaseInsensitive()
        {
            BattleEnemyDefinition definition;
            bool found = BattleContent.TryGetEnemyDefinition("THE LITTLE", out definition);

            Assert.IsTrue(found);
            Assert.AreEqual("the little", definition.Id);
        }

        [Test]
        public void TryGetEnemyDefinition_ReturnsFalseForUnknown()
        {
            BattleEnemyDefinition definition;
            bool found = BattleContent.TryGetEnemyDefinition("nobody", out definition);

            Assert.IsFalse(found);
            Assert.IsNull(definition);
        }

        [Test]
        public void DeckValidation_RejectsWrongSize()
        {
            BattleDeck deck = new BattleDeck(new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse });

            Assert.Throws<System.ArgumentException>(() => deck.Validate());
        }

        [Test]
        public void DeckValidation_AcceptsFiveCards()
        {
            BattleDeck deck = new BattleDeck(new[]
            {
                CardKind.Person, CardKind.Person,
                CardKind.Statue, CardKind.Statue,
                CardKind.Corpse
            });

            Assert.DoesNotThrow(() => deck.Validate());
            Assert.AreEqual(5, deck.Count);
            Assert.AreEqual(2, deck.CountOf(CardKind.Statue));
        }
    }
}
