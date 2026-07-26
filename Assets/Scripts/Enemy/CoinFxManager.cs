using UnityEngine;
using System.Collections;

public class CoinFxManager : MonoBehaviour
{
    public static CoinFxManager instance;

    [SerializeField] private GameObject coinPrefab;      // Prefab GameObject thuong: Transform + SpriteRenderer
    [SerializeField] private Transform moneyTarget;       // Transform thuong (khong can Canvas/RectTransform)
    [SerializeField] private PlayerWallet wallet;

    [Header("Nay nhe tai cho (tuy chon)")]
    [SerializeField] private float popHeight = 0.2f;   // do cao nay len rat nho, de 0 neu khong muon nay gi ca
    [SerializeField] private float popDuration = 0.15f;
    [SerializeField] private float waitOnGround = 0.2f;

    [Header("Bay toi tien")]
    [SerializeField] private float flyDuration = 0.6f;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void SpawnCoin(Vector3 deathWorldPos, int amount)
    {
        if (coinPrefab == null || moneyTarget == null) return;

        // Coin xuat hien dung tai vi tri quai chet, khong roi tu tren troi xuong
        GameObject coin = Instantiate(coinPrefab, deathWorldPos, Quaternion.identity);

        StartCoroutine(CoinSequence(coin.transform, deathWorldPos, amount));
    }

    IEnumerator CoinSequence(Transform coinTr, Vector3 groundPos, int amount)
    {
        // Nay nhe len roi rot xuong dung tai cho (khong dich chuyen vi tri xa)
        if (popHeight > 0f)
        {
            Vector3 popPos = groundPos + Vector3.up * popHeight;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / popDuration;
                float bounce = Mathf.Sin(t * Mathf.PI); // len roi xuong lai
                coinTr.position = groundPos + Vector3.up * (popHeight * bounce);
                yield return null;
            }
            coinTr.position = groundPos;
        }

        yield return new WaitForSeconds(waitOnGround);

        Vector3 startPos = coinTr.position;
        Vector3 endPos = moneyTarget.position;

        float ft = 0f;
        while (ft < 1f)
        {
            ft += Time.deltaTime / flyDuration;
            float eased = 1f - Mathf.Pow(1f - ft, 3f);
            coinTr.position = Vector3.Lerp(startPos, endPos, eased);
            yield return null;
        }

        if (wallet != null)
            wallet.Add(amount);

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.itemUse);

        Destroy(coinTr.gameObject);
    }
}