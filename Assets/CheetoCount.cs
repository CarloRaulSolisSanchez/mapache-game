using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Cheeto : MonoBehaviour
{
    public static int CheetoCount=0; //Contador para llevar la cuenta global
    public TextMeshProUGUI counterText; //Referencia al texto en la UI
    [SerializeField] private AudioClip sonidoContacto;  // Referencia al clip de sonido
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = sonidoContacto;
        UpdateCounterText();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CheetoCount++;
            UpdateCounterText();
            Destroy(gameObject);// Destruye la imagen recolectada
            audioSource.Play(); 
        }
    }

    void UpdateCounterText()
    {
        counterText.text="Cheetos: "+CheetoCount;
    }
}