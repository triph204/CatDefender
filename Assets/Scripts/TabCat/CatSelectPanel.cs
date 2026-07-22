using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

[RequireComponent(typeof(Image))]
public class CatSelectPanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image highlightRing; // kéo Image PNG vòng vàng vào đây
    public event Action<CatSelectPanel> OnPanelClicked;

    void Awake()
    {
        if (highlightRing != null)
            highlightRing.gameObject.SetActive(false); // ẩn viền lúc đầu
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Audio.instance.PlaySound(Audio.instance.lobbyClick);

        OnPanelClicked?.Invoke(this);
    }

    public void SetHighlight(bool isOn)
    {
        if (highlightRing != null)
            highlightRing.gameObject.SetActive(isOn);
    }
    public void SelectManually()
    {
        OnPanelClicked?.Invoke(this);
    }
}