using InTheCave.Battle.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class NPCInteract : MonoBehaviour
{
    [Header("References")]
    public DialogController dialogController;
    public Map.PlayerAnimController playerMovement;

    [Header("NPC Info")]
    public string npcName = "unknow";
    public string option1 = null;
    public string option2 = null;
    public string leave = null;

    [Header("Dialog Data")]
    public List<DialogData> dialogs;

    [Tooltip("用于战斗返回后定位到这个 NPC。建议每个 NPC 唯一")]
    public string npcId = "VillageChief";

    [Header("Battle")]
    public string battleSceneName = SceneNames.CardBattle;
    [Tooltip("新战斗的敌人牌组键；留空则使用 npcId")]
    public string battleEnemyId = "";
    [Tooltip("标记最终战；战斗界面标题会显示 FINAL BATTLE")]
    public bool isFinalBattle = false;

    [Header("Input")]
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public GameObject talkHint;

    private bool playerInRange;
    private bool dialogOpen;
    private float originalY;
    private bool ismoving = false;

    private enum NPCStoryStage
    {
        None,
        FirstMeet,
        ReadyAsk,
        BattleLose,
        BattleWinMain,
        BattleWinMenu,
        BattleWinSubDialog,
        TheEnd
    }

    private NPCStoryStage currentStage = NPCStoryStage.None;

    void Start()
    {
        if (playerMovement == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerMovement = playerObj.GetComponent<Map.PlayerAnimController>();
            }
        }
    }

    void Update()
    {
        if (playerInRange && !dialogOpen && Input.GetKeyDown(interactKey))
            OpenDialog();

        if (dialogOpen && Input.GetKeyDown(KeyCode.Escape))
            ForceCloseDialog();
    }

    // =======================
    // 入口
    // =======================
    void OpenDialog()
    {
        if (dialogOpen) return;

        BeginDialog();
        StartDialogByCurrentStage();
    }

    public void TriggerImmediateDialog()
    {
        if (dialogOpen) return;

        BeginDialog();
        StartDialogByCurrentStage();
    }

    void BeginDialog()
    {
        dialogOpen = true;

        if (playerMovement != null)
            playerMovement.EnableMove(false);

        if (talkHint != null)
            talkHint.SetActive(false);
    }

    // =======================
    // 战斗结果通知（Router 调）
    // =======================
    public void TriggerBattleWinMain()
    {
        if (GameState.Instance == null || GameState.Instance.story == null
            || !BattleStoryResultPolicy.Passes(GameState.Instance.story.lastBattleOutcome))
        {
            Debug.LogWarning("[NPCInteract] Ignoring TriggerBattleWinMain: last outcome is not PlayerWin.");
            return;
        }

        GameState.Instance.story.battleWon = true;
        GameState.Instance.story.battleLostOnce = false;
        currentStage = NPCStoryStage.BattleWinMain;
    }

    public void TriggerBattleLose()
    {
        if (GameState.Instance == null || GameState.Instance.story == null
            || !BattleStoryResultPolicy.Fails(GameState.Instance.story.lastBattleOutcome))
        {
            Debug.LogWarning("[NPCInteract] Ignoring TriggerBattleLose: last outcome is not a defeat.");
            return;
        }

        GameState.Instance.story.battleLostOnce = true;
        GameState.Instance.story.battleWon = false;
        currentStage = NPCStoryStage.BattleLose;
    }

    // =======================
    // 根据状态选对白
    // =======================
    void StartDialogByCurrentStage()
    {
        var story = GameState.Instance.story;
        bool isResultTarget = story.lastBattleNpcId == npcId;

        if (BattleStoryResultPolicy.Passes(story.lastBattleOutcome) && isResultTarget)
        {
            currentStage = NPCStoryStage.BattleWinMain;
            PlayDialog("BattleWinMain");
            return;
        }

        if (BattleStoryResultPolicy.Fails(story.lastBattleOutcome) && isResultTarget)
        {
            currentStage = NPCStoryStage.BattleLose;
            PlayDialog("BattleLose");
            return;
        }

        if (!story.HasMet(npcId))
        {
            story.MarkMet(npcId);
            currentStage = NPCStoryStage.FirstMeet;
            PlayDialog("FirstMeet");
            return;
        }

        currentStage = NPCStoryStage.ReadyAsk;
        PlayDialog("ReadyAsk");
    }

    // =======================
    // 播放对白
    // =======================
    void PlayDialog(string dialogId)
    {
        DialogData dialog = GetDialog(dialogId);
        if (dialog == null)
        {
            Debug.LogError($"[NPCInteract] 找不到 DialogData: {dialogId}");
            FinishDialog();
            return;
        }
        if (dialogId == "BattleWin_Option2" && npcName == "leader")
            currentStage = NPCStoryStage.TheEnd;
        dialogController.StartDialog(npcName, dialog.lines, OnDialogEnd);
    }

    // =======================
    // 对话结束推进
    // =======================
    void OnDialogEnd()
    {
        switch (currentStage)
        {
            case NPCStoryStage.FirstMeet:
                currentStage = NPCStoryStage.ReadyAsk;
                PlayDialog("ReadyAsk");
                break;

            case NPCStoryStage.ReadyAsk:
                dialogController.ShowChoices(
                    "Ready",
                    OnChoiceReady,
                    "Not Ready",
                    OnChoiceNotReady
                );
                break;

            case NPCStoryStage.BattleLose:
                // 播放完失败对白：立刻关闭对话框；等玩家再次靠近并按 E 才进入 ReadyAsk
                ClearBattleResult();
                dialogController.EndDialog();
                FinishDialog();
                break;

            case NPCStoryStage.BattleWinMain:
                currentStage = NPCStoryStage.BattleWinMenu;
                ShowBattleWinMenu(option1, option2, leave);
                break;

            case NPCStoryStage.BattleWinSubDialog:
                currentStage = NPCStoryStage.BattleWinMenu;
                ShowBattleWinMenu(option1, option2, leave);
                break;
            
            case NPCStoryStage.TheEnd:
                performending();
                dialogController.EndDialog();
                FinishDialog();
                break;

            default:
                FinishDialog();
                break;
        }
    }

    // =======================
    // ReadyAsk
    // =======================
    void OnChoiceReady()
    {
        GameState.Instance.story.readyForBattle = true;
        GameState.Instance.story.battleUnlocked = true;
        GameState.Instance.story.lastBattleNpcId = npcId;
        // 清除上一场战斗的结果，避免中途返回时误触发上场的胜负对话
        GameState.Instance.story.battleWon = false;
        GameState.Instance.story.battleLostOnce = false;
        GameState.Instance.story.battleResultDialogShown = false;
        GameState.Instance.story.lastBattleOutcome = BattleOutcome.None;
        // 新战斗：敌人显示名 + 牌组键；剧情路由 id 仍由 StoryFlags.lastBattleNpcId 负责
        string enemyId = string.IsNullOrEmpty(battleEnemyId) ? npcId : battleEnemyId;
        GameState.Instance.battleRequest = new BattleRequest(npcName, enemyId, isFinalBattle, 0);
        Debug.Log("[NPCInteract] 玩家准备好战斗，记录战斗来源 NPC ID: " + npcId);

        dialogController.EndDialog();
        SceneTransition.Instance.LoadScene(battleSceneName);
    }

    void OnChoiceNotReady()
    {
        dialogController.EndDialog();
        FinishDialog();
    }

    // =======================
    // 战斗胜利后的固定 3 按钮
    // =======================
    void ShowBattleWinMenu(string option1 = "option1", string option2 = "option2", string leave = "leave")
    {
        dialogController.ShowChoices(
            option1,
            () => EnterBattleWinSubDialog("BattleWin_Option1"),

            option2,
            () => EnterBattleWinSubDialog("BattleWin_Option2"),

            leave,
            () => EndBattleWinConversation()
        );
    }

    void FixedUpdate()
    {
        if(ismoving == true)
        {
            if (playerMovement != null)
                playerMovement.EnableMove(false);

            if(gameObject.transform.position.y - originalY >= 0.25f || gameObject.transform.position.y >= 0.25f)
            {
                ismoving = false;
                if (playerMovement != null)
                    playerMovement.EnableMove(true);
            }
            if (ismoving == true)
                gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y +0.025f, gameObject.transform.position.z); 
        }
    }
    
    void EnterBattleWinSubDialog(string dialogId)
    {
        currentStage = NPCStoryStage.BattleWinSubDialog;
        PlayDialog(dialogId);
    }

    void EndBattleWinConversation()
    {
        // NPC 让路示例
        // GetComponent<Collider2D>().enabled = false;
        originalY = gameObject.transform.position.y;
        ismoving = true;

        dialogController.EndDialog();
        FinishDialog();

        // Leader 的胜利菜单要保留，直到玩家听完“My friend”并进入结局；
        // 其他 NPC 离开后清掉战斗结果，避免下一场战斗播放错误对白。
        if (npcId != "leader")
        {
            ClearBattleResult();
        }
    }

    // =======================
    // 清理
    // =======================
    void ForceCloseDialog()
    {
        bool hadBattleResult = currentStage == NPCStoryStage.BattleWinMain
                               || currentStage == NPCStoryStage.BattleWinMenu
                               || currentStage == NPCStoryStage.BattleWinSubDialog
                               || currentStage == NPCStoryStage.BattleLose;

        // 普通 NPC 的战斗结果在关闭对话时清掉；Leader 的胜利结果保留到结局。
        if (hadBattleResult && (currentStage == NPCStoryStage.BattleLose || npcId != "leader"))
        {
            ClearBattleResult();
        }

        dialogController.EndDialog();
        FinishDialog();
    }

    void ClearBattleResult()
    {
        if (GameState.Instance == null || GameState.Instance.story == null)
            return;

        GameState.Instance.story.battleWon = false;
        GameState.Instance.story.battleLostOnce = false;
        GameState.Instance.story.battleResultDialogShown = false;
        GameState.Instance.story.lastBattleOutcome = BattleOutcome.None;
        GameState.Instance.story.lastBattleNpcId = string.Empty;
    }

    void FinishDialog()
    {
        dialogOpen = false;
        currentStage = NPCStoryStage.None;

        if (playerMovement != null)
            playerMovement.EnableMove(true);
    }

    // =======================
    // 触发器
    // =======================
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (talkHint != null)
                talkHint.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (talkHint != null)
                talkHint.SetActive(false);
        }
    }

    DialogData GetDialog(string id)
    {
        foreach (var d in dialogs)
        {
            if (d != null && d.dialogId == id)
                return d;
        }
        return null;
    }

    private void performending()
    {
        EndTransition.Instance.LoadScene();
    }
}
