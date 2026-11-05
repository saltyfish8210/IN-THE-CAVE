using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;

/// <summary>表现层接缝。后续正式卡面/动画实现同一接口即可替换 BattleView。</summary>
public interface IBattleView
{
    event Action<int> PlayRequested;
    event Action ContinueRequested;
    event Action InspectRequested;
    event Action ReturnToMapRequested;

    void SetStats(BattleSide side, int hope, int faith, int maxHope, int maxFaith);
    void SetRoundTurn(int round, int turn, int turnsPerRound);
    void SetEnemyHandCount(int count);
    void ShowChoosePhase(IReadOnlyList<CardKind> hand);
    void ShowReveal(CardKind playerCard, CardKind enemyCard);
    void ShowTurnResult(TurnResult result);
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
    void AppendLog(string line);
    void ShowMessage(string message);
    void ShowEnemyThinking();
}
