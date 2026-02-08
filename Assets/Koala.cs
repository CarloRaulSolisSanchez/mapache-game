using UnityEngine;

public class Koala : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            FinDelJuego.instance.MostrarFinDelJuego();
        }
    }
}