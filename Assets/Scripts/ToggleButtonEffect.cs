using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ToggleButtonEffect : MonoBehaviour
{
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite selectedSprite;

    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float duration = 0.15f;

    private Coroutine currentAnim;

    public void SetSelected(bool isSelected)
    {
        buttonImage.sprite = isSelected ? selectedSprite : normalSprite;

        if (currentAnim != null) StopCoroutine(currentAnim);
        currentAnim = StartCoroutine(ScaleTo(isSelected ? selectedScale : normalScale));
    }

    IEnumerator ScaleTo(float targetScale)
    {
        Vector3 fromScale = transform.localScale;
        Vector3 toScale = Vector3.one * targetScale;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / duration;
            transform.localScale = Vector3.Lerp(fromScale, toScale, t);
            yield return null;
        }

        transform.localScale = toScale;
    }
}