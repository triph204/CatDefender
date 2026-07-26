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
        ClearListContainer();
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    void ClearListContainer()
    {
        if (listContainer == null) return;

        for (int i = listContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(listContainer.GetChild(i).gameObject);
        }
    }

    public void Open(Action<CatData> onSelected)
    {
        onSelectedCallback = onSelected;

        ClearListContainer();

        foreach (var data in allCatData)
        {
            if (!IsUnlocked(data)) continue; // <-- CHỈ hiện mèo đã mua/mở khóa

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

    bool IsUnlocked(CatData data)
    {
        if (data.isDefaultUnlocked) return true;
        return PlayerPrefs.GetInt($"{data.catId}_unlocked", 0) == 1;
    }

    void OnCatSelected(CatData data)
    {
        onSelectedCallback?.Invoke(data);
        Close();
    }

    public void Close()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        ClearListContainer();
    }
}