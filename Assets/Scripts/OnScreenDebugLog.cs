using UnityEngine;
using TMPro;
using System.Collections;

public class OnScreenDebugLog : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot; // kéo chính cái Panel (Image) vào đây
    [SerializeField] private TextMeshProUGUI logText;
    [SerializeField] private float displayDuration = 2f;

    private Coroutine hideCoroutine;

    void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    void OnEnable()
    {
        GameToast.OnMessage += HandleMessage;
    }

    void OnDisable()
    {
        GameToast.OnMessage -= HandleMessage;
    }

    void HandleMessage(string message)
    {
        if (logText != null)
            logText.text = message;

        if (panelRoot != null)
            panelRoot.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);

        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

}