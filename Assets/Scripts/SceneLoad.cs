using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f; // resume trước khi chuyển scene, tránh scene mới bị đứng hình
        SceneManager.LoadScene(sceneName);
    }


}