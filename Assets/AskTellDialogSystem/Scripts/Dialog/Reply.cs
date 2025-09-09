using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Reply", menuName = "ScriptableObjects/Reply")]
public class Reply : Dialog
{
    [Header("Reply")]
    //[TextArea]
    //public string text;
    [Header("List of Conditions")]
    public List<Condition> conditions;

    public bool CheckCondtions(ConversationAgent p_agent)
    {
        foreach (Condition c in conditions)
        {
            if (!c.Verify(p_agent))
            {
                return false;
            }
        }

        return true;
    }
}