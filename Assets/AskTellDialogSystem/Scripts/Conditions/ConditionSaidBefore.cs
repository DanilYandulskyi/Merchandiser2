using UnityEngine;

[CreateAssetMenu(fileName = "new Condition", menuName = "ScriptableObjects/Conditions/SaidBefore")]
public class ConditionSaidBefore : Condition
{
    public override bool Verify(ConversationAgent p_agent)
    {
        if (p_agent.shortTermMemory.Count < 1)
            return false;

        if (p_agent.shortTermMemory.Contains(p_agent.shortTermMemory[p_agent.shortTermMemory.Count - 1]))
            isTrue = true;
        else
            isTrue = false;

        if (inverted)
            isTrue = !isTrue;
        return isTrue;
    }
}