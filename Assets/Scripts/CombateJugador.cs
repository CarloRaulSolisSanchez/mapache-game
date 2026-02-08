using System;
using UnityEngine;

public class CombateJugador : MonoBehaviour
{
    [SerializeField] private int vida;
    private MenuGameOver menuGameOver;

    public event EventHandler MuerteJugador;

    private void Start()
    {
        menuGameOver = FindObjectOfType<MenuGameOver>();
        if (menuGameOver != null)
        {
            menuGameOver.ActualizarTextoVida(vida);
        }
    }

    public void TomarDano(int cantidadDano)
    {
        vida -= cantidadDano;
        if (menuGameOver != null)
        {
            menuGameOver.ActualizarTextoVida(vida);
        }

        if (vida <= 0){
            MuerteJugador?.Invoke(this, EventArgs.Empty);
            Destroy(gameObject);
            menuGameOver.ActualizarTextoVida(0);
        }
    }

    public int GetVida()
    {
        return vida;
    }
}