using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoveCraftMov : MonoBehaviour
{
    [Header("VALORES CONFIGURABLES")]
    [SerializeField] private float velocidad;
    [SerializeField] public float fuerzaSalto;
    [SerializeField] public bool saltoMejorado;
    [SerializeField] public float saltoLargo = 1.5f;
    [SerializeField] public float saltoCorto = 1f;
    [SerializeField] private Transform checkGround;
    [SerializeField] private float checkGroundRadio;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private GameObject FuegoPrefab;
    [SerializeField] private float limiteVacio = -10.0f;

    [Header("VALORES INFORMATIVOS")]

    private Rigidbody2D rPlayer;
    private Animator aPlayer;
    private float h;
    private bool tocaSuelo = false;
    private bool miraDerecha = true;
    private bool saltando = false;
    private bool puedoSaltar = false;

    private bool enPlataforma = false;
    private Vector2 nuevaVelocidad;
    private float LastShoot;
    private int Health = 8; // Salud inicial
    private int MaxHealth = 10; // Salud máxima
    private Vector3 initialPosition;
    public MenuMuerteManager menuMuerteManager; // Asignar desde el Inspector

    void Start()
    {
        rPlayer = GetComponent<Rigidbody2D>();
        aPlayer = GetComponent<Animator>();
        initialPosition = transform.position;
    }

    private void Update()
    {
    recibePulsaciones();
    variablesAnimador();

    if (transform.position.y < limiteVacio)
    {
        Debug.Log("Lovecraft cayó al vacío.");

        // Llama al menú de muerte si cae al vacío
        if (MenuMuerteManager.Instance != null)
        {
            MenuMuerteManager.Instance.MostrarMenuMuerte();
        }
        else
        {
            Debug.LogError("No se encontró el MenuMuerteManager en la escena.");
        }
    }
    }

    void FixedUpdate()
    {
        checkTocaSuelo();
        movimientoPlayer();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Vida")) // Detecta colisión con objetos de vida
        {
            AumentarVida(1); // Aumenta la vida en 1 (puedes ajustar el valor)
            Destroy(collision.gameObject); // Destruye el objeto de vida
        }
        else if (collision.CompareTag("bolafuego"))
        {
            Hit();
            Destroy(collision.gameObject); // Destruye el proyectil al colisionar
        }
        else if (collision.CompareTag("Pinchos"))
        {
            Debug.Log("Quita salud");
            Hit();
        }
    }

    private void movimientoPlayer()
    {
        if (tocaSuelo && !saltando)
        {
            nuevaVelocidad.Set(velocidad * h, 0.0f);
            rPlayer.velocity = nuevaVelocidad;
        }
        else if (!tocaSuelo)
        {
            nuevaVelocidad.Set(velocidad * h, rPlayer.velocity.y);
            rPlayer.velocity = nuevaVelocidad;
        }
    }

    private void recibePulsaciones()
    {
        h = Input.GetAxisRaw("Horizontal");
        if ((h > 0 && !miraDerecha) || (h < 0 && miraDerecha))
        {
            giraPlayer();
        }
        if (Input.GetButtonDown("Jump") && puedoSaltar)
        {
            Salto();
        }
        if (saltoMejorado)
        {
            SaltoMejorado();
        }
        if (Input.GetButtonDown("Fire1") && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }
    }

    private void Salto()
    {
        saltando = true;
        puedoSaltar = false;
        rPlayer.velocity = new Vector2(rPlayer.velocity.x, 0f);
        rPlayer.AddForce(new Vector2(0, fuerzaSalto), ForceMode2D.Impulse);
    }

    private void SaltoMejorado()
    {
        if (rPlayer.velocity.y < 0)
        {
            rPlayer.velocity += Vector2.up * Physics2D.gravity.y * saltoLargo * Time.deltaTime;
        }
        else if (rPlayer.velocity.y > 0 && !Input.GetButton("Jump"))
        {
            rPlayer.velocity += Vector2.up * Physics2D.gravity.y * saltoCorto * Time.deltaTime;
        }
    }

    private void Shoot()
    {
        Vector3 direction = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        GameObject fuego = Instantiate(FuegoPrefab, transform.position + direction * 1.0f, Quaternion.identity);
        fuego.GetComponent<FuegoScript>().SetDirection(direction);
    }

    

    public void Hit()
{
    Health -= 1;
    if (Health <= 0)
    {
        if (MenuMuerteManager.Instance != null)
        {
            MenuMuerteManager.Instance.MostrarMenuMuerte();
        }
        else
        {
            Debug.LogError("No se encontró el MenuMuerteManager.");
        }
    }
}



    private void Respawn()
{
    // Asegúrate de que el tiempo esté corriendo
    Time.timeScale = 1f;

    // Oculta el menú de muerte si está activo
    if (MenuMuerteManager.Instance != null && MenuMuerteManager.Instance.menuMuerteCanvas.activeSelf)
    {
        MenuMuerteManager.Instance.menuMuerteCanvas.SetActive(false);
    }

    // Restaurar valores iniciales del personaje
    Health = MaxHealth; // Restablece la salud al máximo
    transform.position = initialPosition; // Restablece la posición inicial
    rPlayer.velocity = Vector2.zero; // Detiene cualquier movimiento
    miraDerecha = true; // Orientación hacia la derecha
    saltando = false;
    puedoSaltar = true;
    tocaSuelo = true;

    // Restablecer el Animator a su estado inicial
    aPlayer.SetFloat("VelocidadX", 0f);
    aPlayer.ResetTrigger("Morir");
    aPlayer.Play("Idle"); // Reproduce la animación de "Quieto"

    Debug.Log("Respawn realizado. Personaje listo para moverse.");
}



    private void checkTocaSuelo()
    {
        tocaSuelo = Physics2D.OverlapCircle(checkGround.position, checkGroundRadio, capaSuelo);
        if (rPlayer.velocity.y <= 0f)
        {
            saltando = false;
        }
        if (tocaSuelo && !saltando)
        {
            puedoSaltar = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PlataformaMovil")
        {
            rPlayer.velocity = Vector3.zero;
            transform.parent = collision.transform;
            enPlataforma = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PlataformaMovil")
        {
            transform.parent = null;
            enPlataforma = false;
        }
    }

    private void variablesAnimador()
    {
        aPlayer.SetFloat("VelocidadX", Mathf.Abs(rPlayer.velocity.x));
    }

    public void AumentarVida(int cantidad)
    {
        Health = Mathf.Min(Health + cantidad, MaxHealth); // Asegura que la salud no exceda el máximo
        Debug.Log("Vida aumentada. Salud actual: " + Health);
    }

    void giraPlayer()
    {
        miraDerecha = !miraDerecha;
        Vector3 escalaGiro = transform.localScale;
        escalaGiro.x *= -1;
        transform.localScale = escalaGiro;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(checkGround.position, checkGroundRadio);
    }
}
