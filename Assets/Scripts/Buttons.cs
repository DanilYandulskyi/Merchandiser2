using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class Buttons : MonoBehaviour
{
    public event Action NewLevelLoaded;

    public void PlayLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
        NewLevelLoaded?.Invoke();
    }
}
