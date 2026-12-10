using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenMenu : MonoBehaviour
{
    public void StartGame()
    {
        if (SceneFade.Instance != null)
        {
            SceneFade.Instance.GoToScene("The Office at the Paper");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
                "The Office at the Paper");
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
