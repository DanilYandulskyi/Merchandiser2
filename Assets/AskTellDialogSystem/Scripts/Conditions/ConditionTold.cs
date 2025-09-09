using UnityEngine;

[CreateAssetMenu(fileName = "new Condition", menuName = "ScriptableObjects/Conditions/Told")]
public class ConditionTold : Condition
{
    public Statement told;

    public override bool Verify(ConversationAgent p_agent)
    {
        if (p_agent.shortTermMemory.Count < 1)
            return false;

        if (p_agent.shortTermMemory[p_agent.shortTermMemory.Count - 1] == told)
            isTrue = true;
        else
            isTrue = false;

        if (inverted)
            isTrue = !isTrue;
        return isTrue;
    }
}