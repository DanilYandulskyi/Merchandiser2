using UnityEngine;

public class ExplosionAnimator : MonoBehaviour
{
    private const string Explode = "Explode";

    [SerializeField] private Animator _animator;

    public void PlayAnimation()
    {
        _animator.SetTrigger(Explode);
    }
}
