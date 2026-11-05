using InTheCave.Battle.Core;
using InTheCave.Battle.DeepSeek;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class DeepSeekTests
    {
        private static BattleAiView View()
        {
            return new BattleAiView(
                new[] { CardKind.Person, CardKind.Statue },
                new CardKind[0],
                new CardKind[0],
                new CardKind[0]);
        }

        [Test]
        public void Settings_UseDefaultsAndSanitizeTimeout()
        {
            DeepSeekSettings settings;
            string error;

            Assert.IsTrue(DeepSeekSettings.TryCreate(
                "secret-key", "", "", float.NaN, false, out settings, out error));
            Assert.AreEqual(DeepSeekSettings.DefaultModel, settings.Model);
            Assert.AreEqual(DeepSeekSettings.DefaultEndpoint, settings.Endpoint);
            Assert.AreEqual(DeepSeekSettings.DefaultTimeoutSeconds, settings.TimeoutSeconds);
            Assert.IsFalse(settings.ToString().Contains("secret-key"));
        }

        [Test]
        public void Settings_AllowLocalhostHttpButNotRemoteHttp()
        {
            DeepSeekSettings settings;
            string error;

            Assert.IsTrue(DeepSeekSettings.TryCreate(
                "key", "model", "http://127.0.0.1:8765/chat/completions", 0f, false,
                out settings, out error));
            Assert.AreEqual(DeepSeekSettings.DefaultTimeoutSeconds, settings.TimeoutSeconds);

            Assert.IsFalse(DeepSeekSettings.TryCreate(
                "key", "model", "http://example.com/chat", 10f, false,
                out settings, out error));
            Assert.IsNotNull(error);
        }

        [Test]
        public void Settings_ClampLongTimeout()
        {
            DeepSeekSettings settings;
            string error;

            Assert.IsTrue(DeepSeekSettings.TryCreate(
                "key", "model", "https://api.deepseek.com/chat/completions", 100f, false,
                out settings, out error));
            Assert.AreEqual(DeepSeekSettings.MaxTimeoutSeconds, settings.TimeoutSeconds);
        }

        [TestCase("https://api.deepseek.com/chat/completions", true)]
        [TestCase("http://localhost:8765/chat/completions", true)]
        [TestCase("http://127.0.0.1:8765/chat/completions", true)]
        [TestCase("http://example.com/chat", false)]
        [TestCase("ftp://example.com/chat", false)]
        [TestCase("not-a-uri", false)]
        public void EndpointValidation(string endpoint, bool expected)
        {
            string error;
            Assert.AreEqual(expected, DeepSeekSettings.IsAllowedEndpoint(endpoint, out error));
        }

        [TestCase("{\"card_index\": 1}", 1, true)]
        [TestCase("{\"card_index\": 0}", 0, true)]
        [TestCase("{\"card_index\": -1}", 0, false)]
        [TestCase("{\"card_index\": 2}", 0, false)]
        [TestCase("{}", 0, false)]
        [TestCase("{\"card_index\": 999999999999999999999}", 0, false)]
        public void Parser_HandlesValidAndInvalidDecisions(
            string content,
            int expectedIndex,
            bool expectedSuccess)
        {
            int index;
            bool success = DeepSeekDecisionParser.TryParseDecision(
                content, View(), out index);

            Assert.AreEqual(expectedSuccess, success);
            if (expectedSuccess)
            {
                Assert.AreEqual(expectedIndex, index);
            }
        }

        [Test]
        public void Prompt_ContainsCardsAndRules()
        {
            string prompt = DeepSeekPromptBuilder.BuildSystemPrompt(
                CardCatalog.Default, BattleRuleCatalog.Default);

            StringAssert.Contains("MORTAL", prompt);
            StringAssert.Contains("CHILD", prompt);
            StringAssert.Contains("Resolution order", prompt);
            StringAssert.Contains("Each turn", prompt);
            StringAssert.Contains("At the end of every round", prompt);
        }

        [Test]
        public void Prompt_ContainsFinalCardsAndRules()
        {
            string prompt = DeepSeekPromptBuilder.BuildSystemPrompt(
                CardCatalog.Default, BattleRuleCatalog.Default);

            StringAssert.Contains("GIANT BUDDHA", prompt);
            StringAssert.Contains("RESOLUTE", prompt);
            StringAssert.Contains("BUDDHA HEAD", prompt);
            StringAssert.Contains("PEACE", prompt);
            StringAssert.Contains("RESOLUTE vs STATUE", prompt);
            StringAssert.Contains("RESOLUTE vs GIANT BUDDHA", prompt);
        }

        [Test]
        public void Prompt_MatchesCurrentResourceAndChildCorpseRules()
        {
            string prompt = DeepSeekPromptBuilder.BuildSystemPrompt(
                CardCatalog.Default, BattleRuleCatalog.Default);

            StringAssert.Contains("restarts from 0", prompt);
            StringAssert.Contains("never replaced or redrawn", prompt);
            Assert.IsFalse(prompt.Contains("draws a replacement"));
            Assert.IsFalse(prompt.Contains("reset to 3 and gain 1 HOPE"));
        }

        [Test]
        public void UserPrompt_HidesOrShowsHiddenInformation()
        {
            BattleDecisionContext context = CreateContext();

            string hiddenOff = DeepSeekPromptBuilder.BuildUserPrompt(context, false);
            string hiddenOn = DeepSeekPromptBuilder.BuildUserPrompt(context, true);

            StringAssert.Contains("Legal card indices", hiddenOff);
            Assert.IsFalse(hiddenOff.Contains("HIDDEN"));
            StringAssert.Contains("HIDDEN opponent hand", hiddenOn);
        }

        private static BattleDecisionContext CreateContext()
        {
            return new BattleDecisionContext
            {
                Side = BattleSide.Enemy,
                RoundNumber = 1,
                TurnNumber = 1,
                TurnsPerRound = 3,
                OwnHope = 3,
                OwnFaith = 1,
                OpponentHope = 3,
                OpponentFaith = 1,
                OwnHand = new[] { CardKind.Person, CardKind.Statue },
                OwnDeck = new[] { CardKind.Person, CardKind.Statue },
                OwnPlayed = new CardKind[0],
                OwnDiscards = new CardKind[0],
                OwnDrawPileCount = 2,
                OpponentDeck = new[] { CardKind.Person, CardKind.Corpse },
                OpponentPlayed = new CardKind[0],
                OpponentDiscards = new CardKind[0],
                OpponentHandCount = 3,
                OwnDrawPile = new[] { CardKind.Corpse },
                OpponentHand = new[] { CardKind.Person },
                OpponentDrawPile = new CardKind[0]
            };
        }
    }
}
