using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class nextLevel : MonoBehaviour
{
      private void OnCollisionEnter2D(Collision2D collision){

        if (collision.gameObject.CompareTag("Player")) {
            Debug.Log("Colisión detectada con el jugador");    
            SceneManager.LoadScene("2"); // Carga la nueva escena cuando el personaje toque el pato
        }
    }
}
