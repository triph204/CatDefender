using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;

        if (Transition.instance != null)
            Transition.instance.PlayTransition(sceneName);
        else
            SceneManager.LoadScene(sceneName); // fallback nếu chưa có Transition trong Scene
    }

    public void ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        string currentScene = SceneManager.GetActiveScene().name;

        if (Transition.instance != null)
            Transition.instance.PlayTransition(currentScene);
        else
            SceneManager.LoadScene(currentScene);
    }
}