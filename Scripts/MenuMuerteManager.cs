using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMuerteManager : MonoBehaviour
{
    public static MenuMuerteManager Instance; // Singleton

    public GameObject menuMuerteCanvas; // Canvas del menú de muerte

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // Establece esta instancia como Singleton
        }
        else
        {
            Destroy(gameObject); // Evita duplicados
        }
    }

    private void Start()
    {
        // Asegúrate de que el menú esté desactivado al inicio
        if (menuMuerteCanvas != null)
        {
            menuMuerteCanvas.SetActive(false);
        }
    }

    public void MostrarMenuMuerte()
    {
        if (menuMuerteCanvas != null)
        {
            menuMuerteCanvas.SetActive(true); // Muestra el menú de muerte
            Time.timeScale = 0f; // Pausa el juego
        }
    }

    public void ReiniciarNivel()
{
    Time.timeScale = 1f; // Restaura el tiempo normal
    menuMuerteCanvas.SetActive(false); // Asegúrate de ocultar el menú de muerte
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reinicia la escena actual
}


    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}

