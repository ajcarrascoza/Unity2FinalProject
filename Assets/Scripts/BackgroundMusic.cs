using UnityEngine;
using UnityEngine.SceneManagement;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;

    public string mainMenuScene = "MainMenu";

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += CheckScene;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= CheckScene;
    }

    void CheckScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == mainMenuScene || scene.name == "EndScene" || scene.name == "HowtoPlayScene" || scene.name == "CreditsScene")
        {
            Destroy(gameObject);
        }
    }
}
