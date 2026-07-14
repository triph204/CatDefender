using UnityEngine;
using UnityEngine.UI;

public class CatPickerUI : MonoBehaviour
{
    public static CatPickerUI Instance;

    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform listContainer;
    [SerializeField] private GameObject catButtonPrefab;
    [SerializeField] private CatData[] allCatData;

    private PlacementSlot targetSlot;

    void Awake()
    {
        Instance = this;
        panelRoot.SetActive(false);
    }

    public void Open(PlacementSlot slot)
    {
        targetSlot = slot;

        foreach (Transform child in listContainer)
            Destroy(child.gameObject);

        foreach (var data in allCatData)
        {
            GameObject btnObj = Instantiate(catButtonPrefab, listContainer);

            Transform iconTransform = btnObj.transform.Find("Icon");
            Debug.Log($"[PICKER] iconTransform = {(iconTransform == null ? "NOT FOUND" : "FOUND")}");

            Image icon = iconTransform != null ? iconTransform.GetComponent<Image>() : null;

            if (icon != null && data.catPrefab != null)
            {
                SpriteRenderer sr = data.catPrefab.GetComponentInChildren<SpriteRenderer>();
                Debug.Log($"[PICKER] catPrefab={data.catId}, SpriteRenderer found={sr != null}, sprite={(sr != null && sr.sprite != null ? sr.sprite.name : "NULL")}");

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
        targetSlot.PlaceCat(data);
        panelRoot.SetActive(false);
    }

    public void Close()
    {
        panelRoot.SetActive(false);
    }
}