using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Slider bossHealthSlider;

    private void Start()
    {
        // Initialize HUD elements if needed
    }

    public void UpdateHealth(float currentHealth)
    {
        playerHealthSlider.value = currentHealth;
    }

    public void ShowBossHealth(float bossHealth)
    {
        bossHealthSlider.gameObject.SetActive(true);
        bossHealthSlider.value = bossHealth;
    }

    public void HideBossHealth()
    {
        bossHealthSlider.gameObject.SetActive(false);
    }
}