using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    /// <summary>
    /// This is an abstract function  to change scenes.
    /// </summary>
    /// <param name="scene">Set to scene number to change scene.</param>
    public void ChangeScene(int scene)
    {
        SceneManager.LoadScene(scene);
    }

    /// <summary>
    /// This is the function to quit the game.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }
}
