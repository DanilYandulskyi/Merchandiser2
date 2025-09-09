using System.Collections.Generic;
using UnityEngine;

public class ConversationAgent : MonoBehaviour
{
    [Header("Name")]
    public string agentName;

    [Header("Dialog")]
    public ReplyList replies;

    [Header("Memory")]
    public List<Dialog> shortTermMemory = new List<Dialog>();
    public List<Dialog> longTermMemory = new List<Dialog>();

    private void Start()
    {
        SortReplies();
    }

    private void OnValidate()
    {
        SortReplies();
    }

    public void SortReplies()
    {
        //sort actions based on number of conditions
        replies.replies.Sort(SortByMostConditions);
    }
    static int SortByMostConditions(Reply p_reply1, Reply p_reply2)
    {
        return p_reply2.conditions.Count.CompareTo(p_reply1.conditions.Count);
    }

    public void MoveToLongTerm()
    {
        longTermMemory.AddRange(shortTermMemory);
        shortTermMemory.Clear();
    }

    public Reply GetReply()
    {
        foreach (Reply r in replies.replies)
        {
            if (r.CheckCondtions(this))
            {
                //if coditions for reply are met then return that reply
                return r;
            }
        }
        //else return last reply
        return replies.replies[replies.replies.Count - 1];
    }
}