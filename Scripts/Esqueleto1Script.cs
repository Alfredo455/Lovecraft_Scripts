using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esqueleto1Script : MonoBehaviour
{
    [Header("Configuración del Enemigo")]
    [SerializeField] private float velocidadMovimiento = 2.0f; // Velocidad del enemigo
    [SerializeField] private float rangoDeteccion = 5.0f; // Rango para detectar al jugador
    [SerializeField] private float rangoAtaque = 1.5f; // Rango para realizar el ataque físico
    [SerializeField] private int daño = 1; // Daño infligido al jugador
    [SerializeField] private float tiempoEntreAtaques = 1.0f; // Tiempo de espera entre ataques

    [Header("Estado del Enemigo")]
    [SerializeField] private int Health = 5; // Salud del enemigo
    private bool estaMuerto = false; // Estado de muerte

    [Header("Referencias")]
    public GameObject lovecraft; // Referencia al jugador
    private Rigidbody2D rb;
    private Animator animator;
    private Collider2D colliderPuño; // Referencia al collider del puño
    private float tiempoDesdeUltimoAtaque = 0f; // Control del tiempo entre ataques

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Encuentra el collider del puño
        Transform puño = transform.Find("Puño");
        if (puño != null)
        {
            colliderPuño = puño.GetComponent<Collider2D>();
            colliderPuño.enabled = false; // Desactiva el collider al inicio
        }
        else
        {
            Debug.LogError("No se encontró el objeto Puño en el enemigo.");
        }

        if (lovecraft == null)
        {
            Debug.LogError("No se ha asignado al jugador (lovecraft) en el Inspector.");
        }

        // Reproduce la animación de aparición
        animator.SetTrigger("Aparecer");
    }

    private void Update()
    {
        if (lovecraft == null || estaMuerto) return;

        // Actualiza el tiempo desde el último ataque
        tiempoDesdeUltimoAtaque += Time.deltaTime;

        Vector3 direccion = lovecraft.transform.position - transform.position;

        // Cambia la dirección del enemigo según la posición del jugador
        if (direccion.x >= 0.0f) transform.localScale = new Vector3(3.0f, 3.0f, 3.0f);
        else transform.localScale = new Vector3(-3.0f, 3.0f, 3.0f);

        float distancia = Vector3.Distance(lovecraft.transform.position, transform.position);

        if (distancia <= rangoDeteccion && distancia > rangoAtaque)
        {
            // Persigue al jugador si está en rango de detección pero fuera del rango de ataque
            PerseguirJugador(direccion);
        }
        else if (distancia <= rangoAtaque)
        {
            // Ataca si el jugador está en rango de ataque
            Ataque();
        }
        else
        {
            // Si no está en rango, se detiene
            DetenerMovimiento();
        }
    }

    private void PerseguirJugador(Vector3 direccion)
    {
        rb.velocity = new Vector2(direccion.normalized.x * velocidadMovimiento, rb.velocity.y);
        animator.SetBool("Persiguiendo", true); // Activa la animación de caminar
    }

    private void DetenerMovimiento()
    {
        rb.velocity = Vector2.zero; // Detiene el movimiento
        animator.SetBool("Persiguiendo", false); // Cambia a animación de estar quieto
    }

    private void Ataque()
    {
        if (tiempoDesdeUltimoAtaque >= tiempoEntreAtaques)
        {
            tiempoDesdeUltimoAtaque = 0f;

            // Activa la animación de ataque
            animator.SetTrigger("Atacar");
        }
    }

    public void Hit()
    {
        if (estaMuerto) return;

        Health -= 1; // Reduce la salud del enemigo
        Debug.Log("El Esqueleto recibió daño. Salud restante: " + Health);

        if (Health <= 0)
        {
            Muerte();
        }
    }

    private void Muerte()
    {
        estaMuerto = true;

        // Detiene todo movimiento y reproduce la animación de muerte
        rb.velocity = Vector2.zero;
        animator.SetTrigger("Morir");

        // Destruye el objeto después de un tiempo para permitir que la animación se reproduzca
        Destroy(gameObject, 1.5f); // Ajusta el tiempo según la duración de la animación de muerte
    }

    // Eventos de animación para habilitar/deshabilitar el collider del puño
    public void ActivarColliderPuño()
    {
        if (colliderPuño != null)
        {
            colliderPuño.enabled = true;
            Debug.Log("Collider del puño activado.");
        }
    }

    public void DesactivarColliderPuño()
    {
        if (colliderPuño != null)
        {
            colliderPuño.enabled = false;
            Debug.Log("Collider del puño desactivado.");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Dibuja los rangos de detección y ataque en la vista de la escena
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (colliderPuño != null && colliderPuño.enabled && collision.CompareTag("lovecraft"))
    {
        LoveCraftMov jugador = collision.GetComponent<LoveCraftMov>();
        if (jugador != null)
        {
            jugador.Hit(); // Aplica daño al jugador
            Debug.Log("Puño golpeó al jugador.");
        }
    }
}

}

