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

    void Start()
    {
        if (GameState.Instance != null &&
            GameState.Instance.story != null &&
            GameState.Instance.story.metVillageChief)
        {
            gameObject.SetActive(false);
            return;
        }

        NPCInteract leaderNpc = null;
        GameObject leaderObj = GameObject.Find("leader");
        if (leaderObj != null)
        {
            leaderNpc = leaderObj.GetComponent<NPCInteract>();
            if (leaderNpc != null)
                leaderNpc.enabled = false;
        }

        dialogController.StartDialog(
            npcName,
            dialogLines,
            () => OnDialogEnd(leaderNpc)
        );
    }

    void OnDialogEnd(NPCInteract leaderNpc)
    {
        if (dialogController != null)
            dialogController.EndDialog();

        GameObject leader = GameObject.Find("leader");

        leader.transform.position = new Vector3(-205.0f, 0.25f, leader.transform.position.z);
        
        if (leaderNpc != null)
            leaderNpc.enabled = true;

        if (nextdialog != null)
            nextdialog.SetActive(true);

        gameObject.SetActive(false);
    }
}
