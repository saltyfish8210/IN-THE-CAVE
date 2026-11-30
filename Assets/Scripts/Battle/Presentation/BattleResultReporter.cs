using InTheCave.Battle.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>战斗结束后的唯一出口：写剧情标记、清请求、回地图。幂等。</summary>
public sealed class BattleResultReporter
{
    private readonly bool _storyMode;
    private bool _reported;

    public BattleResultReporter(bool storyMode)
    {
        _storyMode = storyMode;
    }

    public void Report(BattleOutcome outcome)
    {
        if (_reported) return;
        _reported = true;

        StoryBattleResult result = BattleStoryResultPolicy.Resolve(outcome);
        if (_storyMode && GameState.Instance != null && result.WriteFlags)
        {
            GameState.Instance.story.battleResultDialogShown = false;
            GameState.Instance.story.lastBattleOutcome = outcome;
            GameState.Instance.story.battleWon = BattleStoryResultPolicy.Passes(outcome);
            GameState.Instance.story.battleLostOnce = BattleStoryResultPolicy.Fails(outcome);

            if (outcome == BattleOutcome.Draw)
            {
                Debug.Log("[Battle] Draw counted as defeat for story routing.");
            }
        }

        if (GameState.Instance != null)
        {
            GameState.Instance.ClearBattleRequest();
        }

        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.LoadScene(SceneNames.Map);
        }
        else
        {
            SceneManager.LoadScene(SceneNames.Map);
        }
    }
}
