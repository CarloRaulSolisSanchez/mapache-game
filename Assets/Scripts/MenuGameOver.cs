using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuGameOver : MonoBehaviour
{
    public static MenuGameOver instance;

    [SerializeField] private GameObject menuGameOver;
    [SerializeField] private TMP_Text vidaText;
    [SerializeField] private AudioClip backgroundMusic;

    private CombateJugador combateJugador;
    private AudioSource audioSource;
    private static bool musicPlaying = false;

/*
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
*/
    private void Start()
    {
        combateJugador = GameObject.FindGameObjectWithTag("Player").GetComponent<CombateJugador>();
        combateJugador.MuerteJugador += ActivarMenu;
        ActualizarTextoVida(combateJugador.GetVida());

        if (!musicPlaying)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
            musicPlaying = true;
        }

        menuGameOver.SetActive(false);
    }

    private void ActivarMenu(object sender, EventArgs e)
    {
        menuGameOver.SetActive(true);
    }

    public void ActualizarTextoVida(int vida)
    {
        vidaText.text = "Vida: " + vida;
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Destroy(gameObject);
    }

    public void MenuInicial(string nombre)
    {
        SceneManager.LoadScene(nombre);
        menuGameOver.SetActive(false);
    }

    public void Salir()
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
