using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashLoader : MonoBehaviour
{
    void Start()
    {
        Invoke("LoadMenu", 2f);
    }

    void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}