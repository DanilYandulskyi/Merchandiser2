using System;
using UnityEngine;
using YG;

public class GamePlayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _pauseButtonImage;
    [SerializeField] private Sprite _pauseSprite;   
    [SerializeField] private Sprite _resumeSprite;

    public event Action Paused;

    private void Awake()
    {
        ResumeGame();
    }

    private void OnMouseDown()
    {
        ToggleGame();
    }

    public void ToggleGame()
    {
        if (Time.timeScale == 0)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        Paused?.Invoke();
        _pauseButtonImage.sprite = _resumeSprite;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        _pauseButtonImage.sprite = _pauseSprite;
    }
}
