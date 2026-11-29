using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using UnityEngine;

[Serializable]
public class StoryFlags
{
    [Header("Map Intro")]
    public bool mapIntroPlayed = false;

    [Header("NPC Progress")]
    public List<string> metNpcIds = new List<string>();

    [Header("Battle Progress")]
    public bool readyForBattle = false;
    public bool battleUnlocked = false;

    public bool battleWon = false;        // 最近一次战斗是否胜利（只对 lastBattleNpcId 生效）
    public bool battleLostOnce = false;   // 最近一次战斗是否失败（只对 lastBattleNpcId 生效）
    [Tooltip("最近一次战斗的原始结果；只有 PlayerWin 允许推进剧情")]
    public BattleOutcome lastBattleOutcome = BattleOutcome.None;

    [Header("Battle Return Routing")]
    [Tooltip("最近一次战斗对应的 NPC 标识（用于回到地图后路由到正确 NPC）")]
    public string lastBattleNpcId = "";

    public bool HasMet(string npcId)
    {
        return !string.IsNullOrEmpty(npcId) && metNpcIds != null && metNpcIds.Contains(npcId);
    }

    public void MarkMet(string npcId)
    {
        if (string.IsNullOrEmpty(npcId)) return;
        if (metNpcIds == null) metNpcIds = new List<string>();
        if (!metNpcIds.Contains(npcId)) metNpcIds.Add(npcId);
    }
}
