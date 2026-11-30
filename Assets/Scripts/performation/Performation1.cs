using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Performation1 : MonoBehaviour
{
    [Header("Characters")]
    public GameObject leader;
    public GameObject player;
    public GameObject wall;
    public GameObject dialog;
    private Map.PlayerAnimController playerMovement;
    private bool ismoving = false;
    // Start is called before the first frame update
    void Start()
    {
        // ⭐ 只有从 start 首次进入 map 才播放这段入场演出；
        // 战斗返回 map 时不重播。
        if (!mapdialog1.ShouldPlayIntro())
        {
            gameObject.SetActive(false);
            return;
        }

        // 入场演出只属于 map 场景；不要跨场景保留，避免战斗返回后出现重复演出物体。
        wall.SetActive(false);
        playerMovement = player.GetComponent<Map.PlayerAnimController>();

        leader.transform.position = new Vector3(10.0f, leader.transform.position.y, leader.transform.position.z);
        player.transform.position = new Vector3(11.0f, player.transform.position.y, player.transform.position.z);

        playerMovement.EnableMove(false);
        ismoving = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (ismoving != true)
            return;

        // 如果演出没结束就切场景，场景内的引用会被销毁。
        if (leader == null || player == null || playerMovement == null)
        {
            ismoving = false;
            return;
        }

        leader.transform.position = new Vector3(leader.transform.position.x - 0.025f, leader.transform.position.y, leader.transform.position.z);
        player.transform.position = new Vector3(player.transform.position.x - 0.025f, player.transform.position.y, player.transform.position.z);

        if (player.transform.position.x <= 8.0f)
        {
            ismoving = false;
            if (wall != null)
                wall.SetActive(true);

            // 入场对白播放完之前保持锁定移动，避免玩家跳过对话直接去找 NPC。
            if (dialog != null)
                dialog.SetActive(true);
        }
    }
}
