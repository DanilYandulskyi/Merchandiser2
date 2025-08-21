using UnityEngine;
using UnityEngine.UI;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private Sprite _noMusicSprite, _musicSprite;
    [SerializeField] private AudioSource _audioSource;

    private Image _image;

    public bool IsMusicPlaying { get; private set; } = true;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlayMusic()
    {
        _audioSource.Play();
        _image.sprite = _musicSprite;
        IsMusicPlaying = true;
    }

    public void PauseMusic()
    {
        _audioSource.Pause();
        _image.sprite = _noMusicSprite;
        IsMusicPlaying = false;
    }
}
