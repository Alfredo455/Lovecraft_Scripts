using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EsqueletoScript : MonoBehaviour
{
    public GameObject FuegoPrefab;
    public GameObject lovecraft;
    private float LastShoot;
    private int Health = 5;

    [SerializeField]
    private float shootingInterval = 0.25f; // Intervalo entre disparos, ajustable desde el Inspector.

    private void Update()
    {
        if (lovecraft == null) return;

        Vector3 direction = lovecraft.transform.position - transform.position;
        if (direction.x >= 0.0f) transform.localScale = new Vector3(3.0f, 3.0f, 3.0f);
        else transform.localScale = new Vector3(-3.0f, 3.0f, 3.0f);

        float distance = Mathf.Abs(lovecraft.transform.position.x - transform.position.x);

        if (distance < 3.0f && Time.time > LastShoot + shootingInterval)
        {
            Shoot();
            LastShoot = Time.time;
        }
    }

    private void Shoot()
    {
        Vector3 direction;
        if (transform.localScale.x > 0) direction = Vector2.right;
        else direction = Vector2.left;

        GameObject fuego = Instantiate(FuegoPrefab, transform.position + direction * 2.0f, Quaternion.identity);
        fuego.GetComponent<FuegoScript>().SetDirection(direction);
    }

    public void Hit()
    {
        Health -= 1; // Asegura que se reduzca la salud
        if (Health <= 0) Destroy(gameObject); // Destruye el esqueleto si la salud llega a cero
    }

    public void SetShootingInterval(float interval)
    {
        shootingInterval = interval; // Ajusta el intervalo de disparo
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Asegúrate de que el tag esté correcto y que Lovecraft tenga un método para causar daño
        if (collision.gameObject.CompareTag("lovecraft"))
        {
            Hit(); // Lovecraft causa daño directamente al esqueleto
        }
    }
}
