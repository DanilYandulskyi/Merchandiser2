using UnityEngine;

public class ConversationIconAnimator : MonoBehaviour 
{
    private const string SpawnTrigger = "Spawn";

    [SerializeField] private Animator _animator;

    public void PlaySpawnAnimation()
    {
        _animator.SetTrigger(SpawnTrigger);
    }
}