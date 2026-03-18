using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenuControl : MonoBehaviour
{
    [SerializeField] AudioSource buttonPress;
    [SerializeField] GameObject fadeOut;
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
    public void StartGame()
    {
        buttonPress.Play();
        fadeOut.SetActive(true);
        LevelMaintain.levelNumber = 4;
        StartCoroutine(PlayTheGame());
    }

// public void GoToCredits()
// {
//     UnityEngine.SceneManagement.SceneManager.LoadScene("Credits");
// }

  public void GoToCredits()
    {
        buttonPress.Play();
        StartCoroutine(LoadCredits());
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator PlayTheGame()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(4);

    }
     IEnumerator LoadCredits()
    {
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene("Credits");
    }
    public void OpenCredits()
{
    StartCoroutine(OpenCreditsRoutine());
}

IEnumerator OpenCreditsRoutine()
{
    if (buttonPress != null)
        buttonPress.Play();

    yield return new WaitForSeconds(0.2f);
    SceneManager.LoadScene("Credits");
}

}
