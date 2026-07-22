using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Utilidad centralizada para cargar escenas y salir de la aplicación.
/// Se coloca en cualquier objeto de UI (o en un objeto vacío "SceneLoader")
/// y se referencia desde los botones vía OnClick() en el Inspector.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    // Carga una escena por nombre. El nombre debe coincidir exactamente
    // con el nombre del archivo de escena y debe estar en Build Settings.
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Recarga la escena actual (útil para "Reintentar" en Game Over).
    public void ReloadCurrentScene()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }

    // Cierra la aplicación. En el Editor de Unity esto no hace nada visible;
    // solo funciona en un build compilado (.exe, .apk, etc).
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}

