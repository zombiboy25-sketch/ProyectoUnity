using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Estado global de la partida: vidas del jugador y coleccionables recogidos.
/// Singleton persistente entre escenas (DontDestroyOnLoad).
/// Se coloca en un GameObject vacío "GameManager", presente SOLO en MainMenu
/// (persiste automáticamente al resto de escenas gracias a DontDestroyOnLoad).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingLives = 3;

    public int CurrentLives { get; private set; }
    public int CollectiblesCount { get; private set; }
    public int TotalCollectiblesInLevel = 0; // se puede asignar desde el nivel al iniciar

    private void Awake()
    {
        // Patrón Singleton: si ya existe una instancia, esta se destruye
        // (evita duplicados al recargar el MainMenu).
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        CurrentLives = startingLives;
    }

    public void AddCollectible()
    {
        CollectiblesCount++;
        Debug.Log($"Coleccionables: {CollectiblesCount}/{TotalCollectiblesInLevel}");
    }

    public void LoseLife()
    {
        CurrentLives--;
        if (CurrentLives <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    // Reinicia el estado al volver a jugar desde cero (llamado por SceneLoader en GameOver/MainMenu).
    public void ResetGameState()
    {
        CurrentLives = startingLives;
        CollectiblesCount = 0;
    }
}

