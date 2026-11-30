using UnityEngine;

/// <summary>逐句对白事件的统一入口，避免把剧情逻辑写进 DialogController。</summary>
public static class DialogLineEvents
{
    public const string GiveResolute = "GiveResolute";

    public static void Apply(string eventId)
    {
        if (string.IsNullOrEmpty(eventId)) return;
        if (GameState.Instance == null || GameState.Instance.story == null) return;

        switch (eventId)
        {
            case GiveResolute:
                GameState.Instance.story.GrantResoluteReward();
                break;

            default:
                Debug.LogWarning("[DialogLineEvents] Unknown line event: " + eventId);
                break;
        }
    }
}
