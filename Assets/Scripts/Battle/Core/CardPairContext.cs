using System;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 一对牌的结算上下文。效果规则只能通过这里读写本对的信息，
    /// 不能直接修改 BattleSideState 或后续对。
    /// </summary>
    public sealed class CardPairContext
    {
        private readonly CardKind _playerCard;
        private readonly CardKind _enemyCard;
        private readonly CardDefinition _playerDefinition;
        private readonly CardDefinition _enemyDefinition;
        private readonly int _playerHope;
        private readonly int _playerFaith;
        private readonly int _enemyHope;
        private readonly int _enemyFaith;
        private readonly int _playerResolutePlays;
        private readonly int _enemyResolutePlays;

        private int _playerStrength;
        private int _enemyStrength;
        private int _playerStrengthBonus;
        private int _enemyStrengthBonus;
        private int _playerHopeDelta;
        private int _enemyHopeDelta;
        private int _playerFaithDelta;
        private int _enemyFaithDelta;
        private int _playerFaithLoss;
        private int _enemyFaithLoss;
        private int _playerFaithLossReduction;
        private int _enemyFaithLossReduction;
        private int _playerDefeatHopeLoss;
        private int _enemyDefeatHopeLoss;
        private bool _playerDefeatFaithLossReplaced;
        private bool _enemyDefeatFaithLossReplaced;
        private int _resultSwapCount;
        private BattleSide? _forcedWinner;
        private bool _forceConflict;

        public CardPairContext(
            int pairNumber,
            CardKind playerCard,
            CardKind enemyCard,
            CardDefinition playerDefinition,
            CardDefinition enemyDefinition,
            int playerHope,
            int playerFaith,
            int enemyHope,
            int enemyFaith,
            int playerResolutePlays,
            int enemyResolutePlays)
        {
            PairNumber = pairNumber;
            _playerCard = playerCard;
            _enemyCard = enemyCard;
            _playerDefinition = playerDefinition ?? throw new ArgumentNullException(nameof(playerDefinition));
            _enemyDefinition = enemyDefinition ?? throw new ArgumentNullException(nameof(enemyDefinition));
            _playerHope = playerHope;
            _playerFaith = playerFaith;
            _enemyHope = enemyHope;
            _enemyFaith = enemyFaith;
            _playerResolutePlays = Math.Max(0, playerResolutePlays);
            _enemyResolutePlays = Math.Max(0, enemyResolutePlays);
        }

        public int PairNumber { get; }

        public CardKind Card(BattleSide side)
        {
            return side == BattleSide.Player ? _playerCard : _enemyCard;
        }

        public CardDefinition Definition(BattleSide side)
        {
            return side == BattleSide.Player ? _playerDefinition : _enemyDefinition;
        }

        public int Hope(BattleSide side)
        {
            return side == BattleSide.Player ? _playerHope : _enemyHope;
        }

        public int Faith(BattleSide side)
        {
            return side == BattleSide.Player ? _playerFaith : _enemyFaith;
        }

        public int ResolutePlays(BattleSide side)
        {
            return side == BattleSide.Player ? _playerResolutePlays : _enemyResolutePlays;
        }

        public int Strength(BattleSide side)
        {
            return side == BattleSide.Player ? _playerStrength : _enemyStrength;
        }

        public void SetStrength(BattleSide side, int strength)
        {
            strength = Math.Max(0, strength);
            if (side == BattleSide.Player) _playerStrength = strength;
            else _enemyStrength = strength;
        }

        public void AddStrengthBonus(BattleSide side, int amount)
        {
            if (side == BattleSide.Player) _playerStrengthBonus += amount;
            else _enemyStrengthBonus += amount;
        }

        public int StrengthBonus(BattleSide side)
        {
            return side == BattleSide.Player ? _playerStrengthBonus : _enemyStrengthBonus;
        }

        public bool IsBuddhaClass(BattleSide side)
        {
            return Definition(side).IsBuddhaClass;
        }

        public BattleSide? ForcedWinner { get { return _forcedWinner; } }

        /// <summary>
        /// 强制某一方获胜。多个效果同向则保持；出现相反强制时放弃强制，回到强度比较。
        /// </summary>
        public void ForceWinner(BattleSide side)
        {
            if (_forceConflict)
            {
                return;
            }

            if (!_forcedWinner.HasValue)
            {
                _forcedWinner = side;
            }
            else if (_forcedWinner.Value != side)
            {
                _forcedWinner = null;
                _forceConflict = true;
            }
        }

        public PairOutcome? Outcome { get; private set; }

        public void SetOutcome(PairOutcome outcome)
        {
            Outcome = outcome;
        }

        public int FaithLoss(BattleSide side)
        {
            return side == BattleSide.Player ? _playerFaithLoss : _enemyFaithLoss;
        }

        public void SetFaithLoss(BattleSide side, int amount)
        {
            amount = Math.Max(0, amount);
            if (side == BattleSide.Player) _playerFaithLoss = amount;
            else _enemyFaithLoss = amount;
        }

        public int HopeDelta(BattleSide side)
        {
            return side == BattleSide.Player ? _playerHopeDelta : _enemyHopeDelta;
        }

        public void AddHopeDelta(BattleSide side, int amount)
        {
            if (side == BattleSide.Player) _playerHopeDelta += amount;
            else _enemyHopeDelta += amount;
        }

        public int FaithDelta(BattleSide side)
        {
            return side == BattleSide.Player ? _playerFaithDelta : _enemyFaithDelta;
        }

        public void AddFaithDelta(BattleSide side, int amount)
        {
            if (side == BattleSide.Player) _playerFaithDelta += amount;
            else _enemyFaithDelta += amount;
        }

        public int ResultSwapCount { get { return _resultSwapCount; } }

        public void RequestResultSwap()
        {
            _resultSwapCount++;
        }

        /// <summary>该方失败或平局时，FAITH 损失减少的点数（坚定/安宁）。</summary>
        public int FaithLossReduction(BattleSide side)
        {
            return side == BattleSide.Player ? _playerFaithLossReduction : _enemyFaithLossReduction;
        }

        public void ReduceFaithLoss(BattleSide side, int amount)
        {
            if (amount <= 0) return;
            if (side == BattleSide.Player) _playerFaithLossReduction += amount;
            else _enemyFaithLossReduction += amount;
        }

        /// <summary>该方输掉本对时，用 HOPE 损失代替基础 FAITH 损失（尸体对佛像类）。</summary>
        public int DefeatHopeLoss(BattleSide side)
        {
            return side == BattleSide.Player ? _playerDefeatHopeLoss : _enemyDefeatHopeLoss;
        }

        public bool DefeatFaithLossReplaced(BattleSide side)
        {
            return side == BattleSide.Player
                ? _playerDefeatFaithLossReplaced
                : _enemyDefeatFaithLossReplaced;
        }

        public void ReplaceDefeatFaithLossWithHope(BattleSide side, int hopeLoss)
        {
            if (hopeLoss <= 0) return;
            if (side == BattleSide.Player)
            {
                _playerDefeatHopeLoss += hopeLoss;
                _playerDefeatFaithLossReplaced = true;
            }
            else
            {
                _enemyDefeatHopeLoss += hopeLoss;
                _enemyDefeatFaithLossReplaced = true;
            }
        }
    }
}
