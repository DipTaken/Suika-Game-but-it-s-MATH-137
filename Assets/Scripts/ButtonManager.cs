using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    public void SwitchScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        PlayClickSound();
        Application.Quit();
    }

    public void Pause()
    {
        PlayClickSound();
        GameManager.instance.GetComponent<GameManager>().PauseGame(); 
    }

    private void PlayClickSound()
    {
        SoundManager.instance.buttonClick.Play();
    }
}
