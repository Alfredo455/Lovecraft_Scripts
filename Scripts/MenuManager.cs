using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject menuCanvas; // Canvas del menú principal
    public GameObject gameElements; // Los elementos del juego que deben activarse al empezar (opcional)

    private void Start()
    {
        if (menuCanvas == null)
        {
            Debug.LogError("El menú principal no está asignado.");
        }

        if (gameElements == null)
        {
            Debug.LogWarning("No se han asignado elementos del juego en el Inspector.");
        }
        else
        {
            gameElements.SetActive(false); // Desactiva los elementos del juego al inicio
        }

        if (menuCanvas != null)
        {
            menuCanvas.SetActive(true); // Asegúrate de que el menú esté visible al inicio
        }
    }

    public void ComenzarPartida()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false); // Oculta el menú
        }

        if (gameElements != null)
        {
            gameElements.SetActive(true); // Activa los elementos del juego
        }

        Time.timeScale = 1f; // Asegúrate de restaurar el tiempo del juego
        Debug.Log("Partida comenzada.");
    }

    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1f; // Restaura el tiempo
        SceneManager.LoadScene("MenuPrincipal"); // Carga la escena del menú principal
        Debug.Log("Regresando al menú principal...");
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
