using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;

public interface IBattleView
{
    event Action<IReadOnlyList<int>> OrderLockRequested;
    event Action ContinueRequested;
    event Action InspectRequested;
    event Action ReturnToMapRequested;

    void SetStats(
        BattleSide side,
        int hope,
        int faith,
        int maxHope,
        int maxFaith,
        int resolutePlays);
    void SetRoundPair(int round, int pair, int pairs);

    void ShowOrderChoose(
        IReadOnlyList<CardKind> playerHand,
        IReadOnlyList<CardKind> enemyHand,
        bool enemyLocked);

    void ShowPlayerOrderLocked(IReadOnlyList<int> order);
    void ShowEnemyOrderLocked();
    void ShowWaitingForOpponent();

    void ShowOrdersRevealed(
        IReadOnlyList<int> playerOrder,
        IReadOnlyList<int> enemyOrder,
        IReadOnlyList<CardKind> playerHand,
        IReadOnlyList<CardKind> enemyHand);

    void ShowPairResolution(PairResolution resolution, int roundNumber, bool waitForClick);
    void ShowRoundEnd(int round);
    void ShowGameOver(
        BattleOutcome outcome,
        int playerHope,
        int playerFaith,
        int enemyHope,
        int enemyFaith,
        int maxHope,
        int maxFaith);

    void ShowDeckInspection(DeckInspectionInfo info);
    void ShowTutorial(Action onDismiss);
    void ToggleReference();
    void ToggleLog();
    void AppendLog(string line);
    void ShowMessage(string message);
    void ShowEnemyThinking();
}
