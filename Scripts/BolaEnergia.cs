using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BolaEnergia : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D Rigidbody2D;
    private Vector3 Direction;

    private void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Rigidbody2D.velocity = Direction * Speed;
    }

    public void SetDirection(Vector3 direction)
    {
        Direction = direction;
    }

    public void DestroyBolaEnergia()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CthulhuScript Cthulhu = other.GetComponent<CthulhuScript>();
        LoveCraftMov loveCraft = other.GetComponent<LoveCraftMov>();

        if (Cthulhu != null)
        {
            Cthulhu.Hit();
        }
        if (loveCraft != null)
        {
            loveCraft.Hit();
        }

        DestroyBolaEnergia();
    }
}
