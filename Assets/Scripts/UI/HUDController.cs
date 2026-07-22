using UnityEngine;
using TMPro;

/// <summary>
/// Actualiza en pantalla las vidas y coleccionables leyendo el estado
/// centralizado en GameManager. Se coloca en "HUDCanvas".
/// </summary>
public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI collectiblesText;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        livesText.text = $"Vidas: {GameManager.Instance.CurrentLives}";
        collectiblesText.text = $"Gemas: {GameManager.Instance.CollectiblesCount}/{GameManager.Instance.TotalCollectiblesInLevel}";
    }
}

