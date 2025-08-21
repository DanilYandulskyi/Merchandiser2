using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public class Buttons : MonoBehaviour
{
    [SerializeField] private MusicPlayer _musicPlayer;
    [SerializeField] private GamePlayer _gamePlayer;

    public void PlayLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    public void QuitGame()
    {
        YG2.GameplayStop();

        Debug.Log("Игра завершена");
    }

    public void ToogleGame()
    {
        _gamePlayer.ToggleGame();
    }

    public void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToggleMusic()
    {
        if (_musicPlayer.IsMusicPlaying)
            _musicPlayer.PauseMusic();
        else 
            _musicPlayer.PlayMusic();
    }
}
