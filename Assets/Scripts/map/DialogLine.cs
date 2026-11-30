using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogLine
{
    public string speaker;     // 说话人名字
    [TextArea(2, 4)]
    public string content;     // 对话内容

    [Tooltip("该句完整显示后触发的剧情事件；留空表示无。目前支持 GiveResolute。")]
    public string eventId;
}

