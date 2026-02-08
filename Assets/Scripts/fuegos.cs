using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fuegos : MonoBehaviour {

    [SerializeField] private int dano;
    [SerializeField] private AudioClip sonidoContacto;  // Referencia al clip de sonido
    private AudioSource audioSource;

    private void Start()
    {
        // Añadir el componente AudioSource al objeto fuego
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = sonidoContacto;
    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Player")){
            collision.gameObject.GetComponent<CombateJugador>().TomarDano(dano);
            audioSource.Play();  // Reproducir el sonido de contacto
        }
    }
}