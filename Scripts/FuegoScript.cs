using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuegoScript : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D Rigidbody2D;
    private Vector2 Direction;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Rigidbody2D.velocity = Direction * Speed;
    }

    public void SetDirection(Vector2 direction)
    {
        Direction = direction;
    }

void OnTriggerEnter2D(Collider2D collision)
{
    // Verifica si el objeto tiene la etiqueta "esqueletoenem"
    if (collision.CompareTag("esqueletoenem"))
    {
        // Intenta obtener el componente EsqueletoScript
        EsqueletoScript esqueleto1 = collision.GetComponent<EsqueletoScript>();
        if (esqueleto1 != null)
        {
            esqueleto1.Hit(); // Llama al método Hit si existe
            Destroy(gameObject); // Destruye el proyectil
            return; // Sal de la función después de destruir
        }

        // Intenta obtener el componente Esqueleto1Script
        Esqueleto1Script esqueleto2 = collision.GetComponent<Esqueleto1Script>();
        if (esqueleto2 != null)
        {
            esqueleto2.Hit(); // Llama al método Hit si existe
            Destroy(gameObject); // Destruye el proyectil
            return; // Sal de la función después de destruir
        }
    }
    else if (collision.CompareTag("lovecraft")) // Verifica si colisiona con el jugador
    {
        LoveCraftMov lovecraft = collision.GetComponent<LoveCraftMov>();
        if (lovecraft != null)
        {
            lovecraft.Hit(); // Llama al método Hit del jugador
        }
        Destroy(gameObject); // Destruye el proyectil
    }
}


    public void DestroyFuego()
    {
        Destroy(gameObject); // Método para destruir el fuego si es necesario llamarlo externamente
    }
}
