using UnityEngine;
using UnityEngine.UI;

public class SettingsShower : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private SettingsShowerAnimator _animator;
    
    private bool _isActive = false;

    private void Awake()
    {
        _animator = GetComponent<SettingsShowerAnimator>();
    }

    private void OnMouseDown()
    {
        Show();
    }

    private void Show()
    {
        _isActive = !_isActive;
        _image.gameObject.SetActive(_isActive);
        _animator.PlayClickedAnimation();
    }
}
