using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// v1 确定性 AI：按 CardAiRole 打分，不随机，平手取最小下标。
    /// 新增卡牌只需要在 CardCatalog 指定角色，不需要改这里。
    /// </summary>
    public static class BattleAi
    {
        private const int CounterPersonScore = 100;
        private const int CounterPersonFallbackScore = 10;
        private const int AggressiveScore = 90;
        private const int DisruptorScore = 80;
        private const int SafeScore = 70;
        private const int BadScore = 0;
        private const int UnknownScore = 50;

        public static int ChooseCardIndex(BattleAiView view, CardCatalog cards = null)
        {
            if (view == null || view.OwnHand.Count == 0)
            {
                return -1;
            }

            CardCatalog catalog = cards ?? CardCatalog.Default;

            int opponentPeopleLeft = CountKind(view.OpponentDeckComposition, CardKind.Person)
                                     - CountKind(view.OpponentPlayedCards, CardKind.Person)
                                     - CountKind(view.OpponentPublicDiscards, CardKind.Person);

            int bestIndex = 0;
            int bestScore = int.MinValue;

            for (int i = 0; i < view.OwnHand.Count; i++)
            {
                int score = ScoreOf(view.OwnHand[i], opponentPeopleLeft, catalog);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        private static int ScoreOf(CardKind card, int opponentPeopleLeft, CardCatalog cards)
        {
            switch (RoleOf(card, cards))
            {
                case CardAiRole.CounterPerson:
                    return opponentPeopleLeft > 0 ? CounterPersonScore : CounterPersonFallbackScore;
                case CardAiRole.Aggressive:
                    return AggressiveScore;
                case CardAiRole.Disruptor:
                    return DisruptorScore;
                case CardAiRole.Safe:
                    return SafeScore;
                case CardAiRole.Bad:
                    return BadScore;
                default:
                    return UnknownScore;
            }
        }

        private static CardAiRole RoleOf(CardKind card, CardCatalog cards)
        {
            CardDefinition definition;
            if (cards.TryGet(card, out definition))
            {
                return definition.AiProfile.Role;
            }
            return CardAiRole.Safe;
        }

        private static int CountKind(IReadOnlyList<CardKind> cards, CardKind kind)
        {
            if (cards == null) return 0;

            int count = 0;
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i] == kind) count++;
            }
            return count;
        }
    }
}
