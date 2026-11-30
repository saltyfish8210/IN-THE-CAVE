using System.Collections;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>
/// 驱动 Engine + 顺序决策 + UI 的唯一 MonoBehaviour。
/// 每局：发牌/公开双方手牌 → 玩家点击交换/锁定 → 敌人 AI 锁定 → 双方顺序揭示
/// → 自动逐对结算 → RoundEnd → 下一局。
/// </summary>
public sealed class BattleFlowController : MonoBehaviour
{
    private const float DecisionTimeoutSeconds = 30f;
    private const float PairRevealDelaySeconds = 0.8f;
    private const float AutoOrderDelaySeconds = 0.8f;

    private BattleEngine _engine;
    private IBattleView _view;
    private BattleResultReporter _reporter;
    private IBattleDecisionProvider _enemyProvider;
    private BattleEnemyAiProfile _enemyAiProfile;
    private bool _autoPlay;
    private bool _initialized;

    private readonly DecisionGate _orderGate = new DecisionGate();
    private bool _playerOrderLocked;
    private bool _enemyOrderReady;
    private bool _resolving;
    private int _stateVersion;
    private Coroutine _autoRoutine;
    private Coroutine _pairRoutine;
    private BattleRng _localAiRng;

    public void Initialize(
        BattleEngine engine,
        IBattleView view,
        BattleResultReporter reporter,
        IBattleDecisionProvider enemyProvider,
        bool autoPlay,
        BattleEnemyAiProfile enemyAiProfile = null)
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
        _enemyProvider = enemyProvider ?? new LocalBattleAiProvider(
            _engine.Cards, _engine.Config, _engine.Effects, _engine.Seed, enemyAiProfile);
        _enemyAiProfile = enemyAiProfile;
        _autoPlay = autoPlay;
        _localAiRng = BattleRng.Derive(_engine.Seed, 3);

        _engine.EventRaised += OnEngineEvent;
        _enemyProvider.Notice += OnProviderNotice;
        _view.OrderLockRequested += OnOrderLockRequested;
        _view.ContinueRequested += OnContinueRequested;
        _view.InspectRequested += OnInspectRequested;
        _view.ReturnToMapRequested += OnReturnToMapRequested;
    }

    public void Begin()
    {
        if (!_autoPlay && !TutorialSeen())
        {
            _view.ShowTutorial(BeginBattle);
            return;
        }

        BeginBattle();
    }

    private void BeginBattle()
    {
        if (!_autoPlay)
        {
            MarkTutorialSeen();
        }

        string aiName = _enemyProvider.DisplayName;
        _view.AppendLog("敌方 AI：" + BattleLocalization.AiName(aiName) + "。");
        _engine.StartBattle();
        UpdateStats();
        EnterOrderPhase();
    }

    private static bool TutorialSeen()
    {
        if (GameState.Instance != null)
        {
            return GameState.Instance.story.battleTutorialSeen;
        }
        return PlayerPrefs.GetInt("BattleTutorialSeen", 0) != 0;
    }

    private static void MarkTutorialSeen()
    {
        if (GameState.Instance != null)
        {
            GameState.Instance.story.battleTutorialSeen = true;
        }
        else
        {
            PlayerPrefs.SetInt("BattleTutorialSeen", 1);
        }
    }

    private void Update()
    {
        if (_view != null)
        {
            if (Input.GetKeyDown(KeyCode.R)) _view.ToggleReference();
            if (Input.GetKeyDown(KeyCode.L)) _view.ToggleLog();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (Input.GetKeyDown(KeyCode.F8))
        {
            if (GameState.Instance != null)
            {
                GameState.Instance.story.battleTutorialSeen = false;
            }
            PlayerPrefs.DeleteKey("BattleTutorialSeen");
            Debug.Log("[Battle] Tutorial reset. Re-enter the battle scene to see it.");
        }
        if (Input.GetKeyDown(KeyCode.F9)) ForceOutcome(BattleOutcome.PlayerWin);
        if (Input.GetKeyDown(KeyCode.F10)) ForceOutcome(BattleOutcome.EnemyWin);
        if (Input.GetKeyDown(KeyCode.F11)) ForceOutcome(BattleOutcome.Draw);
#endif
    }

    private void OnDestroy()
    {
        _orderGate.Invalidate();
        StopAuto();
        StopPairRoutine();
        StopAllCoroutines();

        if (_engine != null) _engine.EventRaised -= OnEngineEvent;
        if (_enemyProvider != null) _enemyProvider.Notice -= OnProviderNotice;
        if (_view != null)
        {
            _view.OrderLockRequested -= OnOrderLockRequested;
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

        // BattleView logs the player-facing lines in Chinese (orders, pairs,
        // round end, result). Only the round banner is added here.
        if (battleEvent.Type == BattleEventType.RoundStarted)
        {
            _view.AppendLog("—— 第 " + battleEvent.Round + " 局 ——");
        }
    }

    private void EnterOrderPhase()
    {
        StopPairRoutine();
        StopAuto();
        _stateVersion++;
        _playerOrderLocked = false;
        _enemyOrderReady = false;
        _resolving = false;

        UpdateStats();
        _view.ShowOrderChoose(
            _engine.GetHand(BattleSide.Player),
            _engine.GetHand(BattleSide.Enemy),
            false);

        int epoch = _orderGate.Begin();
        _enemyProvider.RequestOrderDecision(
            _engine.CreateAiView(BattleSide.Enemy),
            _engine.CreateOrderContext(BattleSide.Enemy),
            order => OnEnemyOrderDecided(epoch, order));

        if (!_enemyOrderReady)
        {
            StartCoroutine(DecisionTimeoutRoutine(_orderGate, epoch));
        }

        if (_autoPlay)
        {
            StartAuto(AutoOrderRoutine());
        }
    }

    private void OnEnemyOrderDecided(int epoch, IReadOnlyList<int> order)
    {
        if (!_orderGate.TrySettle(epoch))
        {
            return;
        }
        ApplyEnemyOrder(order);
    }

    private void ApplyEnemyOrder(IReadOnlyList<int> order)
    {
        if (_engine.Phase != BattlePhase.OrderChoose)
        {
            return;
        }

        int[] normalized = NormalizeOrder(BattleSide.Enemy, order);
        _enemyOrderReady = true;

        if (!_engine.TryLockOrder(BattleSide.Enemy, normalized))
        {
            return;
        }

        if (_engine.AreOrdersRevealed)
        {
            EnterOrdersRevealed();
        }
        else if (!_playerOrderLocked)
        {
            _view.ShowEnemyOrderLocked();
            _view.ShowMessage("敌人已锁定顺序，请选择你的顺序。");
        }
    }

    private void OnOrderLockRequested(IReadOnlyList<int> order)
    {
        if (_playerOrderLocked || _engine.Phase != BattlePhase.OrderChoose)
        {
            return;
        }

        int[] normalized = NormalizeOrder(BattleSide.Player, order);
        if (!_engine.TryLockOrder(BattleSide.Player, normalized))
        {
            _view.ShowMessage("顺序无效。");
            return;
        }

        _playerOrderLocked = true;
        _view.ShowPlayerOrderLocked(normalized);

        if (_engine.AreOrdersRevealed)
        {
            EnterOrdersRevealed();
        }
    }

    private void EnterOrdersRevealed()
    {
        if (_resolving)
        {
            return;
        }

        _resolving = true;
        StopPairRoutine();
        StopAuto();
        _stateVersion++;
        _orderGate.Invalidate();

        UpdateStats();
        _view.ShowOrdersRevealed(
            _engine.GetRevealedOrder(BattleSide.Player),
            _engine.GetRevealedOrder(BattleSide.Enemy),
            _engine.GetHand(BattleSide.Player),
            _engine.GetHand(BattleSide.Enemy));

        _pairRoutine = StartCoroutine(ResolvePairsRoutine());
    }

    private IEnumerator ResolvePairsRoutine()
    {
        while (_engine.CanResolveNextPair)
        {
            PairResolution pair = _engine.ResolveNextPair();
            UpdateStats();
            _view.ShowPairResolution(pair, _engine.RoundNumber, !_autoPlay);
            _view.SetRoundPair(_engine.RoundNumber, pair.PairNumber, _engine.Config.HandSize);

            if (_autoPlay)
            {
                yield return new WaitForSecondsRealtime(PairRevealDelaySeconds);
            }
            else
            {
                yield return WaitForLeftClick();
            }

            if (_engine.Phase == BattlePhase.BattleEnded)
            {
                _resolving = false;
                _pairRoutine = null;
                ShowGameOver();
                yield break;
            }

            if (_engine.Phase == BattlePhase.RoundEnd)
            {
                _resolving = false;
                _pairRoutine = null;
                UpdateStats();
                _view.ShowRoundEnd(_engine.RoundNumber);
                if (_autoPlay)
                {
                    StartAuto(AutoContinueRoundRoutine());
                }
                yield break;
            }
        }

        _resolving = false;
        _pairRoutine = null;
    }

    private static IEnumerator WaitForLeftClick()
    {
        // GetMouseButtonDown stays true for the whole frame. After a click
        // advances one pair, the next wait would immediately return in the
        // same frame and skip the following pair; wait one frame first.
        yield return null;
        while (!Input.GetMouseButtonDown(0))
        {
            yield return null;
        }
    }

    private void OnContinueRequested()
    {
        if (_resolving)
        {
            return;
        }

        if (_engine.Phase == BattlePhase.RoundEnd)
        {
            _engine.BeginNextRound();
            UpdateStats();
            EnterOrderPhase();
            return;
        }

        if (_engine.Phase == BattlePhase.BattleEnded)
        {
            ShowGameOver();
        }
    }

    private void OnInspectRequested()
    {
        DeckInspectionInfo info = new DeckInspectionInfo
        {
            Cards = _engine.Cards,
            Config = _engine.Config,
            EnemyName = _engine.EnemyDisplayName,
            RoundNumber = _engine.RoundNumber,
            PlayerDeck = _engine.GetDeckComposition(BattleSide.Player),
            EnemyDeck = _engine.GetDeckComposition(BattleSide.Enemy),
            PlayerHand = _engine.GetHand(BattleSide.Player),
            EnemyHand = _engine.GetHand(BattleSide.Enemy),
            PlayerUnused = _engine.GetUnusedCards(BattleSide.Player),
            EnemyUnused = _engine.GetUnusedCards(BattleSide.Enemy),
            Pairs = _engine.ResolvedPairs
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
        StopPairRoutine();
        _orderGate.Invalidate();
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

    private void ForceOutcome(BattleOutcome outcome)
    {
        if (_engine == null) return;

        StopAuto();
        StopPairRoutine();
        _orderGate.Invalidate();

        if (_engine.ForceOutcome(outcome))
        {
            ShowGameOver();
        }
    }

    private void UpdateStats()
    {
        _view.SetStats(
            BattleSide.Player, _engine.Player.Hope, _engine.Player.Faith,
            _engine.Config.MaxHope, _engine.Config.MaxFaith,
            _engine.PlayerResolutePlays);
        _view.SetStats(
            BattleSide.Enemy, _engine.Enemy.Hope, _engine.Enemy.Faith,
            _engine.Config.MaxHope, _engine.Config.MaxFaith,
            _engine.EnemyResolutePlays);
        _view.SetRoundPair(
            _engine.RoundNumber, _engine.PairNumber, _engine.Config.HandSize);
    }

    private int[] NormalizeOrder(BattleSide side, IReadOnlyList<int> order)
    {
        int handCount = _engine.GetHand(side).Count;
        if (BattleOrder.IsValid(order, handCount))
        {
            return Copy(order);
        }

        IReadOnlyList<int> fallback = BattleAi.ChooseOrder(
            _engine.CreateAiView(side),
            _engine.Config,
            _engine.Cards,
            _engine.Effects,
            _localAiRng,
            side == BattleSide.Enemy ? _enemyAiProfile : null);

        if (fallback != null && fallback.Count == handCount)
        {
            return Copy(fallback);
        }

        int[] identity = new int[handCount];
        for (int i = 0; i < handCount; i++) identity[i] = i;
        return identity;
    }

    private static int[] Copy(IReadOnlyList<int> order)
    {
        int[] result = new int[order.Count];
        for (int i = 0; i < order.Count; i++) result[i] = order[i];
        return result;
    }

    private IEnumerator DecisionTimeoutRoutine(DecisionGate gate, int epoch)
    {
        yield return new WaitForSecondsRealtime(DecisionTimeoutSeconds);

        if (!gate.IsCurrent(epoch) || !gate.TrySettle(epoch))
        {
            yield break;
        }

        Debug.LogWarning("[Battle] Enemy order timed out; using local AI.");
        ApplyEnemyOrder(BattleAi.ChooseOrder(
            _engine.CreateAiView(BattleSide.Enemy),
            _engine.Config,
            _engine.Cards,
            _engine.Effects,
            _localAiRng,
            _enemyAiProfile));
    }

    private IEnumerator AutoOrderRoutine()
    {
        int version = _stateVersion;
        yield return new WaitForSecondsRealtime(AutoOrderDelaySeconds);

        if (version != _stateVersion
            || _engine.Phase != BattlePhase.OrderChoose
            || _playerOrderLocked)
        {
            yield break;
        }

        IReadOnlyList<int> order = BattleAi.ChooseOrder(
            _engine.CreateAiView(BattleSide.Player),
            _engine.Config,
            _engine.Cards,
            _engine.Effects,
            _localAiRng);
        OnOrderLockRequested(order);
    }

    private IEnumerator AutoContinueRoundRoutine()
    {
        int version = _stateVersion;
        yield return new WaitForSecondsRealtime(1f);

        if (version != _stateVersion) yield break;

        if (_engine.Phase == BattlePhase.RoundEnd)
        {
            OnContinueRequested();
        }
        else if (_engine.Phase == BattlePhase.BattleEnded)
        {
            ShowGameOver();
        }
    }

    private void StartAuto(IEnumerator routine)
    {
        StopAuto();
        if (_autoPlay && routine != null)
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

    private void StopPairRoutine()
    {
        if (_pairRoutine != null)
        {
            StopCoroutine(_pairRoutine);
            _pairRoutine = null;
        }
    }
}
