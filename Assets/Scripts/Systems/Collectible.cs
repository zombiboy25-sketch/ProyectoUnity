using UnityEngine;

/// <summary>
/// Al ser tocado por el jugador, se destruye y notifica al GameManager
/// para incrementar el contador de coleccionables recogidos.
/// Se coloca en cada Prefab "Collectible".
/// </summary>
public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddCollectible();
            Destroy(gameObject);
        }
    }
}

