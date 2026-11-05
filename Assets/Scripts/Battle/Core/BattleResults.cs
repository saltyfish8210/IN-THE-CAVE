namespace InTheCave.Battle.Core
{
    public sealed class TurnResult
    {
        public TurnResult(CardKind playerCard, CardKind enemyCard)
        {
            PlayerCard = playerCard;
            EnemyCard = enemyCard;
        }

        public CardKind PlayerCard { get; }
        public CardKind EnemyCard { get; }
    }
}
