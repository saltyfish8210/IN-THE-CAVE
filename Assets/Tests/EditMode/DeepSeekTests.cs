using InTheCave.Battle.Core;
using InTheCave.Battle.DeepSeek;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class DeepSeekTests
    {
        [Test]
        public void Settings_ApplyDefaultsAndNeverExposeKey()
        {
            DeepSeekSettings settings;
            string error;
            bool ok = DeepSeekSettings.TryCreate(
                "SECRET-KEY", "", "", 0f, out settings, out error);

            Assert.IsTrue(ok, error);
            Assert.AreEqual(DeepSeekSettings.DefaultEndpoint, settings.Endpoint);
            Assert.AreEqual(DeepSeekSettings.DefaultModel, settings.Model);
            Assert.AreEqual(DeepSeekSettings.DefaultTimeoutSeconds, settings.TimeoutSeconds);
            StringAssert.DoesNotContain("SECRET-KEY", settings.ToString());
        }

        [Test]
        public void Settings_RejectRemoteHttp()
        {
            DeepSeekSettings settings;
            string error;
            Assert.IsFalse(DeepSeekSettings.TryCreate(
                "k", "", "http://example.com", 15f, out settings, out error));
            Assert.IsNotNull(error);
        }

        [Test]
        public void Settings_AllowLocalhostHttp()
        {
            DeepSeekSettings settings;
            string error;
            Assert.IsTrue(DeepSeekSettings.TryCreate(
                "k", "", "http://127.0.0.1:8765", 15f, out settings, out error), error);
        }

        [Test]
        public void Settings_ClampTimeout()
        {
            Assert.AreEqual(25f, DeepSeekSettings.SanitizeTimeout(100f));
            Assert.AreEqual(15f, DeepSeekSettings.SanitizeTimeout(0f));
        }

        [Test]
        public void Parser_AcceptsValidOrder()
        {
            int[] order;
            Assert.IsTrue(DeepSeekDecisionParser.TryParseOrder(
                "{\"order\":[0,2,1]}", 3, out order));
            CollectionAssert.AreEqual(new[] { 0, 2, 1 }, order);
        }

        [Test]
        public void Parser_AcceptsWhitespace()
        {
            int[] order;
            Assert.IsTrue(DeepSeekDecisionParser.TryParseOrder(
                "text { \"order\" : [ 2 , 0 , 1 ] } trailing", 3, out order));
            CollectionAssert.AreEqual(new[] { 2, 0, 1 }, order);
        }

        [TestCase("{\"order\":[0,0,1]}")]
        [TestCase("{\"order\":[0,1,3]}")]
        [TestCase("{\"order\":[0,1]}")]
        [TestCase("{\"order\":[0,1,2,3]}")]
        [TestCase("{\"order\":[-1,0,1]}")]
        [TestCase("{\"order\":[0,1,x]}")]
        [TestCase("{\"order\":[]}")]
        [TestCase("{\"card_index\":1}")]
        [TestCase("not-json")]
        public void Parser_RejectsInvalidOrder(string content)
        {
            int[] order;
            Assert.IsFalse(DeepSeekDecisionParser.TryParseOrder(content, 3, out order));
            Assert.IsNull(order);
        }

        [Test]
        public void Prompt_DescribesNewRulesAndOrderFormat()
        {
            string system = DeepSeekPromptBuilder.BuildSystemPrompt(
                CardCatalog.Default, BattleConfig.Default);

            StringAssert.Contains("HOPE and FAITH start at 5/5", system);
            StringAssert.Contains("BOTH hands are revealed", system);
            StringAssert.Contains("BUDDHA-CLASS", system);
            StringAssert.Contains("All card effects trigger before strength", system);
            StringAssert.Contains("CHILD", system);
            StringAssert.Contains("loses to CORPSE regardless of strength", system);
            StringAssert.Contains("BUDDHA HEAD", system);
            StringAssert.Contains("the opponent loses 1 FAITH", system);
            StringAssert.Contains("CAVE", system);
            StringAssert.Contains("swaps the winner and loser", system);
            StringAssert.Contains("PEACE", system);
            StringAssert.Contains("base FAITH loss is reduced by 1", system);
            StringAssert.Contains("RESOLUTE", system);
            StringAssert.Contains("strength 2, +1 for each previous play", system);
            StringAssert.Contains("FAITH increases are capped at 5", system);
            StringAssert.Contains("{\"order\": [a, b, c]}", system);
            StringAssert.DoesNotContain("card_index", system);
            StringAssert.DoesNotContain("At the end of every round", system);
            StringAssert.DoesNotContain("FAITH would exceed", system);
            StringAssert.DoesNotContain("single-card effects", system);
        }

        [Test]
        public void Prompt_IncludesEnemyPersonality()
        {
            BattleEnemyAiProfile profile = BattleEnemyAiProfileDefaults.For("the stupid");

            string system = DeepSeekPromptBuilder.BuildSystemPrompt(
                CardCatalog.Default, BattleConfig.Default, profile);

            StringAssert.Contains(profile.PersonalityPrompt, system);
        }

        [Test]
        public void UserPrompt_ContainsBothHandsAndNoHiddenSection()
        {
            BattleOrderContext context = new BattleOrderContext(
                BattleSide.Enemy, 1, 3, 5, 5,
                5, 5, 5, 5,
                new[] { CardKind.Statue, CardKind.Person, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Fool, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Fool, CardKind.Statue });

            string user = DeepSeekPromptBuilder.BuildUserPrompt(context, CardCatalog.Default);

            StringAssert.Contains("Your hand (public)", user);
            StringAssert.Contains("Opponent hand (public)", user);
            StringAssert.Contains("0 = STATUE", user);
            StringAssert.Contains("{\"order\": [...]}", user);
            StringAssert.DoesNotContain("HIDDEN", user);
        }
    }
}
