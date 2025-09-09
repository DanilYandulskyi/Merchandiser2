using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Reply List", menuName = "ScriptableObjects/DialogLists/ReplyList")]
public class ReplyList : ScriptableObject
{
    public List<Reply> replies;
}
