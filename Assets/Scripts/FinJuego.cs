using UnityEngine;
using UnityEngine.SceneManagement;

public class FinDelJuego : MonoBehaviour
{
    public static FinDelJuego instance;

    [SerializeField] private GameObject finDelJuegoPanel;
    [SerializeField] private string mensajeFinDelJuego = "Fin del Juego";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        finDelJuegoPanel.SetActive(false);
    }

    public void MostrarFinDelJuego()
    {
        finDelJuegoPanel.SetActive(true);
        // Aquí puedes configurar el texto u otras acciones cuando se muestra el fin del juego
        Debug.Log(mensajeFinDelJuego);
    }

    public void ReiniciarJuego()
    {
        // Aquí puedes reiniciar el nivel actual o cargar una escena diferente
        // Por ejemplo, puedes reiniciar la escena actual de esta manera:
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MenuInicial(string nombre)
    {
        // Aquí cargas la escena del menú inicial
        SceneManager.LoadScene(nombre);
    }

    public void SalirDelJuego()
    {
        // Aquí sales del juego
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Método para ocultar el panel de fin del juego
    public void OcultarFinDelJuego()
    {
        finDelJuegoPanel.SetActive(false);
    }
}
