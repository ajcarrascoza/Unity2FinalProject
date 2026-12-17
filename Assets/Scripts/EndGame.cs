using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndGame : MonoBehaviour
{
    public float waitTime = 10f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(EndGameTimer());
    }

    IEnumerator EndGameTimer()
    {
        yield return new WaitForSecondsRealtime(waitTime);

        SceneManager.LoadScene("MainMenu");
    }
}
