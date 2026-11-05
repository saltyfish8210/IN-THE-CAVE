using System.Collections;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>驱动 Engine + 决策来源 + View 的唯一 MonoBehaviour。</summary>
public sealed class BattleFlowController : MonoBehaviour
{
    private const float DecisionTimeoutSeconds = 30f;

    private BattleEngine _engine;
    private IBattleView _view;
    private BattleResultReporter _reporter;
    private IBattleDecisionProvider _enemyProvider;
    private bool _autoPlay;
    private bool _initialized;

    private readonly DecisionGate _cardGate = new DecisionGate();

    private int _enemyCardIndex = -1;
    private bool _enemyCardReady;
    private int _pendingPlayerCard = -1;
    private bool _waitingRoundContinue;
    private Coroutine _autoRoutine;

    public void Initialize(
        BattleEngine engine,
        IBattleView view,
        BattleResultReporter reporter,
        IBattleDecisionProvider enemyProvider,
        bool autoPlay)
    {
        if (_initialized)
        {
            Debug.LogWarning("[Battle] BattleFlowController already initialized; ignoring duplicate call.");
            return;
        }
        _initialized = true;

        _engine = engine;
        _view = view;
        _reporter = reporter;
        _enemyProvider = enemyProvider ?? new LocalBattleAiProvider(_engine.Cards);
        _autoPlay = autoPlay;

        _engine.EventRaised += OnEngineEvent;
        _enemyProvider.Notice += OnProviderNotice;
        _view.PlayRequested += OnPlayRequested;
        _view.ContinueRequested += OnContinueRequested;
        _view.InspectRequested += OnInspectRequested;
        _view.ReturnToMapRequested += OnReturnToMapRequested;
    }

    public void Begin()
    {
        string aiName = _enemyProvider.DisplayName;
        _view.AppendLog("Enemy AI: " + (string.IsNullOrEmpty(aiName) ? "Unknown" : aiName) + ".");
        _engine.StartBattle();
        UpdateStats();
        EnterTurnChoose();
    }

    private void Update()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // 测试快捷键：F9 直接判定玩家获胜并弹出结算。
        if (Input.GetKeyDown(KeyCode.F9))
        {
            ForcePlayerWin();
        }
#endif
    }

    private void ForcePlayerWin()
    {
        if (_engine == null)
        {
            return;
        }

        StopAuto();
        _cardGate.Invalidate();

        if (_engine.ForceOutcome(BattleOutcome.PlayerWin))
        {
            ShowGameOver();
        }
    }

    private void OnDestroy()
    {
        _cardGate.Invalidate();
        StopAuto();
        StopAllCoroutines();

        if (_engine != null)
        {
            _engine.EventRaised -= OnEngineEvent;
        }
        if (_enemyProvider != null)
        {
            _enemyProvider.Notice -= OnProviderNotice;
        }
        if (_view != null)
        {
            _view.PlayRequested -= OnPlayRequested;
            _view.ContinueRequested -= OnContinueRequested;
            _view.InspectRequested -= OnInspectRequested;
            _view.ReturnToMapRequested -= OnReturnToMapRequested;
        }
    }

    private void OnProviderNotice(string message)
    {
        if (_view != null && !string.IsNullOrEmpty(message))
        {
            _view.AppendLog(message);
        }
    }

    private void OnEngineEvent(BattleEvent battleEvent)
    {
        if (battleEvent.Visibility == BattleEventVisibility.EnemyOnly)
        {
            return;
        }

        string line = BattleLogFormatter.Format(battleEvent);
        if (!string.IsNullOrEmpty(line))
        {
            _view.AppendLog(line);
        }
    }

    private void EnterTurnChoose()
    {
        StopAuto();
        _enemyCardIndex = -1;
        _enemyCardReady = false;
        _pendingPlayerCard = -1;

        UpdateStats();
        _view.ShowChoosePhase(_engine.GetHand(BattleSide.Player));

        int epoch = _cardGate.Begin();
        _enemyProvider.RequestCardDecision(
            _engine.CreateAiView(BattleSide.Enemy),
            _engine.CreateDecisionContext(BattleSide.Enemy),
            index => OnEnemyCardDecided(epoch, index));

        if (!_enemyCardReady)
        {
            StartCoroutine(DecisionTimeoutRoutine(_cardGate, epoch));
        }

        if (_autoPlay)
        {
            StartAuto(AutoTurnRoutine());
        }
    }

    private void OnEnemyCardDecided(int epoch, int index)
    {
        if (!_cardGate.TrySettle(epoch))
        {
            return;
        }
        ApplyEnemyCardDecision(index);
    }

    private void ApplyEnemyCardDecision(int index)
    {
        if (_engine.Phase != BattlePhase.TurnChoose)
        {
            return;
        }

        _enemyCardIndex = NormalizeCardIndex(index);
        _enemyCardReady = true;

        if (_pendingPlayerCard >= 0)
        {
            int pending = _pendingPlayerCard;
            _pendingPlayerCard = -1;
            ResolveWithPlayerCard(pending);
        }
    }

    private void OnPlayRequested(int handIndex)
    {
        if (_engine.Phase != BattlePhase.TurnChoose)
        {
            return;
        }
        if (handIndex < 0 || handIndex >= _engine.Player.HandCount)
        {
            _view.ShowMessage("Invalid card selection.");
            return;
        }

        if (!_enemyCardReady)
        {
            _pendingPlayerCard = handIndex;
            _view.ShowEnemyThinking();
            return;
        }

        ResolveWithPlayerCard(handIndex);
    }

    private void ResolveWithPlayerCard(int handIndex)
    {
        if (_engine.Phase != BattlePhase.TurnChoose)
        {
            return;
        }

        int enemyIndex = _enemyCardIndex;
        if (enemyIndex < 0 || enemyIndex >= _engine.Enemy.HandCount)
        {
            enemyIndex = NormalizeCardIndex(-1);
        }

        if (!_engine.TryCommitBoth(handIndex, enemyIndex))
        {
            _view.ShowMessage("Invalid card selection.");
            return;
        }

        StopAuto();
        TurnResult result = _engine.ResolveTurn();
        UpdateStats();
        _view.ShowReveal(result.PlayerCard, result.EnemyCard);
        _view.ShowTurnResult(result);

        if (_autoPlay)
        {
            StartAuto(AutoContinueRoutine());
        }
    }

    private void OnContinueRequested()
    {
        StopAuto();

        if (_waitingRoundContinue)
        {
            _waitingRoundContinue = false;
            _engine.BeginNextRound();
            EnterTurnChoose();
            return;
        }

        if (_engine.Phase != BattlePhase.TurnResolved)
        {
            return;
        }

        _engine.Continue();

        if (_engine.Phase == BattlePhase.TurnChoose)
        {
            EnterTurnChoose();
        }
        else if (_engine.Phase == BattlePhase.RoundEnd)
        {
            _waitingRoundContinue = true;
            UpdateStats();
            _view.ShowRoundEnd(_engine.RoundNumber);

            if (_autoPlay)
            {
                StartAuto(AutoContinueRoutine());
            }
        }
        else if (_engine.Phase == BattlePhase.BattleEnded)
        {
            ShowGameOver();
        }
    }

    private void OnInspectRequested()
    {
        DeckInspectionInfo info = new DeckInspectionInfo
        {
            Cards = _engine.Cards,
            EnemyName = _engine.EnemyDisplayName,
            PlayerDeck = _engine.GetDeckComposition(BattleSide.Player),
            EnemyDeck = _engine.GetDeckComposition(BattleSide.Enemy),
            PlayerPlayed = _engine.GetPlayedCards(BattleSide.Player),
            EnemyPlayed = _engine.GetPlayedCards(BattleSide.Enemy),
            PlayerDiscards = _engine.GetPublicDiscards(BattleSide.Player),
            EnemyDiscards = _engine.GetPublicDiscards(BattleSide.Enemy),
            PlayerHandCount = _engine.Player.HandCount,
            EnemyHandCount = _engine.Enemy.HandCount,
            PlayerDrawCount = _engine.Player.DrawPileCount,
            EnemyDrawCount = _engine.Enemy.DrawPileCount
        };

        _view.ShowDeckInspection(info);
    }

    private void OnReturnToMapRequested()
    {
        _reporter.Report(_engine.Outcome);
    }

    private void ShowGameOver()
    {
        StopAuto();
        UpdateStats();
        _view.ShowGameOver(
            _engine.Outcome,
            _engine.Player.Hope,
            _engine.Player.Faith,
            _engine.Enemy.Hope,
            _engine.Enemy.Faith,
            _engine.Config.MaxHope,
            _engine.Config.MaxFaith);
    }

    private void UpdateStats()
    {
        _view.SetStats(
            BattleSide.Player, _engine.Player.Hope, _engine.Player.Faith,
            _engine.Config.MaxHope, _engine.Config.MaxFaith);
        _view.SetStats(
            BattleSide.Enemy, _engine.Enemy.Hope, _engine.Enemy.Faith,
            _engine.Config.MaxHope, _engine.Config.MaxFaith);
        _view.SetRoundTurn(_engine.RoundNumber, _engine.TurnNumber, _engine.Config.TurnsPerRound);
        _view.SetEnemyHandCount(_engine.Enemy.HandCount);
    }

    private int NormalizeCardIndex(int index)
    {
        if (index >= 0 && index < _engine.Enemy.HandCount)
        {
            return index;
        }

        int fallback = BattleAi.ChooseCardIndex(
            _engine.CreateAiView(BattleSide.Enemy), _engine.Cards);
        return fallback >= 0 ? fallback : 0;
    }

    private IEnumerator DecisionTimeoutRoutine(DecisionGate gate, int epoch)
    {
        yield return new WaitForSecondsRealtime(DecisionTimeoutSeconds);

        if (!gate.IsCurrent(epoch) || !gate.TrySettle(epoch))
        {
            yield break;
        }

        Debug.LogWarning("[Battle] Enemy decision timed out; using local AI.");
        ApplyEnemyCardDecision(BattleAi.ChooseCardIndex(
            _engine.CreateAiView(BattleSide.Enemy), _engine.Cards));
    }

    private void StartAuto(IEnumerator routine)
    {
        StopAuto();
        if (_autoPlay)
        {
            _autoRoutine = StartCoroutine(routine);
        }
    }

    private void StopAuto()
    {
        if (_autoRoutine != null)
        {
            StopCoroutine(_autoRoutine);
            _autoRoutine = null;
        }
    }

    private bool IsSameState(int round, int turn, BattlePhase phase)
    {
        return _engine.RoundNumber == round
               && _engine.TurnNumber == turn
               && _engine.Phase == phase;
    }

    private IEnumerator AutoTurnRoutine()
    {
        int round = _engine.RoundNumber;
        int turn = _engine.TurnNumber;

        yield return new WaitForSecondsRealtime(0.8f);
        if (!IsSameState(round, turn, BattlePhase.TurnChoose)) yield break;

        int cardIndex = BattleAi.ChooseCardIndex(
            _engine.CreateAiView(BattleSide.Player), _engine.Cards);
        OnPlayRequested(cardIndex);
    }

    private IEnumerator AutoContinueRoutine()
    {
        int round = _engine.RoundNumber;
        int turn = _engine.TurnNumber;
        BattlePhase phase = _engine.Phase;

        yield return new WaitForSecondsRealtime(1.0f);
        if (!IsSameState(round, turn, phase)) yield break;

        OnContinueRequested();
    }
}
