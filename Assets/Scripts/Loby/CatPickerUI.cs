using UnityEngine;
using UnityEngine.UI;
using System;

public class CatPickerUI : MonoBehaviour
{
    public static CatPickerUI Instance;

    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform listContainer;
    [SerializeField] private GameObject catButtonPrefab;
    [SerializeField] private CatData[] allCatData;

    private Action<CatData> onSelectedCallback;

    void Awake()
    {
        Instance = this;
        panelRoot.SetActive(false);
    }

    public void Open(Action<CatData> onSelected)
    {
        onSelectedCallback = onSelected;

        foreach (Transform child in listContainer)
            Destroy(child.gameObject);

        foreach (var data in allCatData)
        {
            GameObject btnObj = Instantiate(catButtonPrefab, listContainer);
            Transform iconTransform = btnObj.transform.Find("Icon");
            Image icon = iconTransform != null ? iconTransform.GetComponent<Image>() : null;

            if (icon != null && data.catPrefab != null)
            {
                SpriteRenderer sr = data.catPrefab.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    icon.sprite = sr.sprite;
                    icon.type = Image.Type.Simple;
                }
            }

            CatData capturedData = data;
            btnObj.GetComponent<Button>().onClick.AddListener(() => OnCatSelected(capturedData));
        }

        panelRoot.SetActive(true);
    }

    void OnCatSelected(CatData data)
    {
        onSelectedCallback?.Invoke(data);
        panelRoot.SetActive(false);
    }

    public void Close()
    {
        panelRoot.SetActive(false);
    }
}