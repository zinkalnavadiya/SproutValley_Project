// using UnityEngine;

// public class MainMenuUI : MonoBehaviour
// {
//     public GameObject mainMenuPanel;
//     public GameObject creditsPanel;

//     public void PlayGame()
//     {
//         mainMenuPanel.SetActive(false);
//         Time.timeScale = 1;
//     }

//     public void ShowCredits()
//     {
//         creditsPanel.SetActive(true);
//     }

//     public void HideCredits()
//     {
//         creditsPanel.SetActive(false);
//     }
// }



using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void PlayGame() => SceneManager.LoadScene("Gameplay");
    public void OpenCredits() => SceneManager.LoadScene("Credits");

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Replace with your actual main menu scene name
    }
    
}
