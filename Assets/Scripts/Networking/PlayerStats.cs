using Mirror;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnHealthChanged))]
    public int health = 100;

    public Slider healthSlider;
    public TMP_Text healthText;

    public override void OnStartLocalPlayer()
    {
        GameObject sliderObj = GameObject.Find("HealthBar");
        GameObject textObj = GameObject.Find("HealthText");

        if (sliderObj != null) healthSlider = sliderObj.GetComponent<Slider>();
        if (textObj != null) healthText = textObj.GetComponent<TMP_Text>();

        UpdateHealthUI(health);
    }

    void OnHealthChanged(int oldHealth, int newHealth)
    {
        UpdateHealthUI(newHealth);
    }

    void UpdateHealthUI(int value)
    {
        if (healthSlider != null) healthSlider.value = value;
        if (healthText != null) healthText.text = $"{value} HP";
    }

    [Command]
    public void CmdTakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        Debug.Log($"Server calculated new health: {health}");
    }
}