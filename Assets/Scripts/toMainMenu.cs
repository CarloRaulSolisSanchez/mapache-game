using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class toMainMenu : MonoBehaviour {
    private void OnCollisionEnter2D(Collision2D collision){

        if (collision.gameObject.CompareTag("Player")) {
            Debug.Log("Colisión detectada con el jugador");    
            SceneManager.LoadScene("MENU"); // Carga la nueva escena cuando el personaje toque el pato
        }
    }
}
