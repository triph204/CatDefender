using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class Transition : MonoBehaviour
{
    public static Transition instance;
    public VideoPlayer transitionVideo;
    public GameObject videoOverlay; // kéo Canvas/RawImage chứa video vào đây
    public float waitTime = 1f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (videoOverlay != null)
            videoOverlay.SetActive(false); // tắt hẳn ngay từ đầu, không hiện gì cả
    }

    public void PlayTransition(string sceneName)
    {
        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.trans);
        if (videoOverlay != null)
            videoOverlay.SetActive(true); // chỉ bật đúng lúc cần chạy transition

        transitionVideo.Play();

        yield return new WaitForSecondsRealtime((float)transitionVideo.clip.length + waitTime);

        SceneManager.LoadScene(sceneName);
    }

    public void OnChangeScene(string sceneName)
    {
        Transition.instance.PlayTransition(sceneName);
    }
}