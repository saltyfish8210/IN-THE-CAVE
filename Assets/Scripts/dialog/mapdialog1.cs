using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mapdialog1 : MonoBehaviour
{
    [Header("References")]
    public DialogController dialogController;
    public DialogLine[] dialogLines;
    public string npcName = "leader";
    public GameObject nextdialog = null;

    /// <summary>
    /// 只有「从 start 场景首次进入 map」才允许播放 Leader 入场对话。
    /// 战斗返回、阶段移动、直接打开 map 场景都不播放。
    /// </summary>
    public static bool ShouldPlayIntro()
    {
        if (GameState.Instance == null || GameState.Instance.story == null)
            return false;

        if (GameState.Instance.story.mapIntroPlayed)
            return false;

        if (SceneTransition.Instance == null)
            return false;

        return SceneTransition.Instance.LoadedFromScene == SceneNames.Start;
    }

    void Start()
    {
        // ⭐ 已经见过 leader，或不是从 start 进入 map，就不再播放开场对话
        if (!ShouldPlayIntro())
        {
            gameObject.SetActive(false);
            return;
        }

        dialogController.StartDialog(
            npcName,
            dialogLines,
            OnDialogEnd
        );
    }

    void OnDialogEnd()
    {
        if (dialogController != null)
            dialogController.EndDialog();

        if (GameState.Instance != null && GameState.Instance.story != null)
            GameState.Instance.story.mapIntroPlayed = true;

        GameObject leader = GameObject.Find("leader");

        if (leader != null)
            leader.transform.position = new Vector3(-205.0f, 0.25f, leader.transform.position.z);

        if (nextdialog != null)
            nextdialog.SetActive(true);

        // 入场对白结束，恢复玩家移动（由 Performation1 在演出开始时锁定）。
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Map.PlayerAnimController movement = player.GetComponent<Map.PlayerAnimController>();
            if (movement != null)
                movement.EnableMove(true);
        }

        gameObject.SetActive(false);
    }
}
