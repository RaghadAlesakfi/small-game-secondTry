using UnityEngine;
using UnityEngine.SceneManagement;

public class WinSceneControl : MonoBehaviour
{
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
// public void PlayAgain()
// {
//     ScoreControl.totalScore = 0;
//     SceneManager.LoadScene("Level01");
// }

public void PlayAgain()
{
    ScoreControl.totalScore = 0;
    LevelMaintain.levelNumber = 4;
    SceneManager.LoadScene("Level01");
}
    public void QuitGame()
    {
        Application.Quit();
    }

    
}