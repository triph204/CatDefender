using UnityEngine;
using UnityEngine.UI;

public class DoorHealthBarUI : MonoBehaviour
{
    [SerializeField] private BaseDoor door;
    [SerializeField] private Slider healthSlider;

    void Start()
    {
        door.OnHealthChanged += UpdateHealthBar;
        healthSlider.value = (float)door.CurrentHealth / door.MaxHealth;
    }

    void UpdateHealthBar(int current, int max)
    {
        healthSlider.value = (float)current / max;
    }

    void OnDestroy()
    {
        door.OnHealthChanged -= UpdateHealthBar;
    }
}