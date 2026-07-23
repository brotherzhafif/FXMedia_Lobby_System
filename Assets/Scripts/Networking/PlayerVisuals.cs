using Mirror;
using UnityEngine;

public class PlayerVisuals : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnColorChanged))]
    public Color playerColor = Color.white;

    private void OnColorChanged(Color oldColor, Color newColor)
    {
        GetComponent<Renderer>().material.color = newColor;
        Debug.Log($"Client updated mesh color from {oldColor} to {newColor}");
    }

    [Server]
    public void SetRandomColor()
    {
        playerColor = new Color(Random.value, Random.value, Random.value);
    }
}