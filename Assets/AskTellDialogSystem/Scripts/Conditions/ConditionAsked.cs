using UnityEngine;

[CreateAssetMenu(fileName = "new Condition", menuName = "ScriptableObjects/Conditions/Asked")]
public class ConditionAsked : Condition
{
    public Question asked;

    public override bool Verify(ConversationAgent p_agent)
    {
        if (p_agent.shortTermMemory.Count < 1)
            return false;

        if (p_agent.shortTermMemory[p_agent.shortTermMemory.Count - 1] == asked)
            isTrue = true;
        else
            isTrue = false;

        if (inverted)
            isTrue = !isTrue;
        return isTrue;
    }
}