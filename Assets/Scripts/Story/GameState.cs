using InTheCave.Battle.Core;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    public StoryFlags story = new StoryFlags();

    [HideInInspector] public BattleRequest battleRequest;

    public void ClearBattleRequest()
    {
        battleRequest = null;
    }

    void Awake()
    {
        // 单例
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // ⭐ 每次启动游戏时，重置剧情
        // ResetStory();
    }

    public void ResetStory()
    {
        story.mapIntroPlayed = false;
        if (story.metNpcIds == null) story.metNpcIds = new System.Collections.Generic.List<string>();
        story.metNpcIds.Clear();
        story.readyForBattle = false;
        story.battleUnlocked = false;
        story.battleTutorialSeen = false;

        story.battleWon = false;
        story.battleLostOnce = false;
        story.battleResultDialogShown = false;
        story.lastBattleOutcome = BattleOutcome.None;
        story.lastBattleNpcId = string.Empty;

        story.resoluteRewardGranted = false;

        battleRequest = null;

        Debug.Log("Story reset: new game started");
    }
}
