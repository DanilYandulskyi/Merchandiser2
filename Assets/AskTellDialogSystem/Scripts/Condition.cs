using UnityEngine;

public abstract class Condition : ScriptableObject
{
    protected bool isTrue;
    public bool inverted = false;

    public virtual bool Verify(ConversationAgent p_agent)
    {
        if (inverted)
            isTrue=!isTrue;
        return isTrue;
    }
}