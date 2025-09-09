using UnityEngine;

public class SettingsShowerAnimator : MonoBehaviour
{
    private const string ClickTrigger = "Click";

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void PlayClickedAnimation()
    {
        _animator.SetTrigger(ClickTrigger); 
    }
}
