using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>一个回合双方的效果汇总。</summary>
    public sealed class TurnResolution
    {
        private readonly ReadOnlyCollection<RuleApplication> _applications;

        public TurnResolution(IEnumerable<RuleApplication> applications)
        {
            _applications = new List<RuleApplication>(applications ?? new List<RuleApplication>()).AsReadOnly();

            int playerHope = 0, playerFaith = 0, enemyHope = 0, enemyFaith = 0;
            for (int i = 0; i < _applications.Count; i++)
            {
                RuleApplication app = _applications[i];
                if (app.Target == BattleSide.Player)
                {
                    playerHope += app.HopeDelta;
                    playerFaith += app.FaithDelta;
                }
                else
                {
                    enemyHope += app.HopeDelta;
                    enemyFaith += app.FaithDelta;
                }
            }

            PlayerHopeDelta = playerHope;
            PlayerFaithDelta = playerFaith;
            EnemyHopeDelta = enemyHope;
            EnemyFaithDelta = enemyFaith;
        }

        public IReadOnlyList<RuleApplication> Applications { get { return _applications; } }
        public int PlayerHopeDelta { get; private set; }
        public int PlayerFaithDelta { get; private set; }
        public int EnemyHopeDelta { get; private set; }
        public int EnemyFaithDelta { get; private set; }
    }
}
