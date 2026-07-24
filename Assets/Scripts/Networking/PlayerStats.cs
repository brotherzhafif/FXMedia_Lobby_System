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

    public override void OnStartClient()
    {
        base.OnStartClient();
        FindUIReferences();
        UpdateHealthUI(health);
    }

    private void FindUIReferences()
    {
        // PENTING: Gunakan GetComponentInChildren pada prefab player ini, BUKAN GameObject.Find
        // Supaya HP Text & Slider terhubung ke masing-masing player (Player 1 ke UI Player 1, Player 2 ke UI Player 2)
        if (healthSlider == null) healthSlider = GetComponentInChildren<Slider>(true);
        if (healthText == null) healthText = GetComponentInChildren<TMP_Text>(true);
    }

    private void OnHealthChanged(int oldHealth, int newHealth)
    {
        FindUIReferences();
        UpdateHealthUI(newHealth);
    }

    private void UpdateHealthUI(int value)
    {
        FindUIReferences();
        if (healthSlider != null) healthSlider.value = value;
        if (healthText != null) healthText.text = $"{value} HP";
    }

    [Command]
    public void CmdTakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        Debug.Log($"Server calculated new health for connection {connectionToClient.connectionId}: {health}");
    }
}