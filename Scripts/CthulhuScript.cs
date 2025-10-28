using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CthulhuScript : MonoBehaviour
{
    public Transform lovecraft;
    public GameObject Bola_EnergiaPrefab;

    private int Health = 3;
    private float LastShoot;

    void Update()
    {
        if (lovecraft == null) return; // Evita el error si lovecraft no está asignado

        Vector3 direction = lovecraft.position - transform.position;
        if (direction.x >= 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        else transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);

        float distance = Mathf.Abs(lovecraft.position.x - transform.position.x);

        if (distance < 1.0f && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }
    }

    private void Shoot()
    {
        Vector3 direction = new Vector3(transform.localScale.x, 0.0f, 0.0f);
        GameObject bolae = Instantiate(Bola_EnergiaPrefab, transform.position + direction * 0.1f, Quaternion.identity);
        bolae.GetComponent<BolaEnergia>().SetDirection(direction);
    }

    public void Hit()
    {
        Health -= 1;
        if (Health <= 0) Destroy(gameObject);
    }
}
