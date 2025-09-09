using UnityEngine;

public class GoodAnimator : MonoBehaviour
{
    private const string MoveTrigger = "Move";
    private const string IdleTrigger = "Idle";

    [SerializeField] private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void PlayMovingAnimation()
    {
    }

    public void PlayIdleAnimation()
    {
    }
}
