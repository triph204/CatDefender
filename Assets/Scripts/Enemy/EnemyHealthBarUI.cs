using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBarUI : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Vector3 offset = new Vector3(0, 0.6f, 0); // vị trí lệch lên trên đầu quái
    [SerializeField] private Canvas worldCanvas; // Canvas World Space gắn trên đầu quái

    void Start()
    {
        enemyHealth.OnHealthChanged += UpdateHealthBar;

        UpdateHealthBar(enemyHealth.CurrentHealth, enemyHealth.MaxHealth);
    }

    void LateUpdate()
    {
        transform.position = enemyHealth.transform.position + offset;
        transform.rotation = Camera.main.transform.rotation; // giữ luôn thẳng, không bị xoay theo world
    }

    void UpdateHealthBar(int current, int max)
    {
        healthSlider.value = (float)current / max;
        healthSlider.gameObject.SetActive(current < max); // chỉ hiện khi máu không còn đầy
    }
    void OnDestroy()
    {
        if (enemyHealth != null)
            enemyHealth.OnHealthChanged -= UpdateHealthBar;
    }
}