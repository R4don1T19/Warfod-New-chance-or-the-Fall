using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string startScene;
    public void OnExit()
    {
        Application.Quit();
    }
    public void OnStartGame()
    {
        SceneManager.LoadScene(startScene);
    }
}
