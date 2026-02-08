using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class showHideText : MonoBehaviour
{
    public GameObject textBox;

    private void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Player")) {
            textBox.SetActive(true);
        }
    }

    private void Update() {
        // Detectar si se presiona la tecla espacio
        if (Input.GetKeyDown(KeyCode.Space)) {
            // Ocultar el cuadro de texto cuando se presiona la tecla espacio
            textBox.SetActive(false);
        }
    }
}
