using System;
using UnityEngine;

public class GamePlayer : MonoBehaviour
{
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

    public void PauseGame()
    {
        Time.timeScale = 0f;
        Paused?.Invoke();
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }
}
