using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMusic : MonoBehaviour
{
    private static MenuMusic instance;
    private AudioSource music;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        music = GetComponent<AudioSource>();
        music.Play();

        SceneManager.sceneLoaded += CheckScene;
    }

    void CheckScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu" &&
            scene.name != "HowtoPlayScene" &&
            scene.name != "CreditsScene")
        {
            music.Stop();
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= CheckScene;

        if (instance == this)
        {
            instance = null;
        }
    }
}