using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformaCae : MonoBehaviour
{
    [SerializeField] private float tiempoEspera;
    [SerializeField] private float tiempoReaparece;

    [SerializeField] private GameObject sprite1;
    [SerializeField] private float margen;

    private Rigidbody2D rBody;
    private Vector3 posIni;
    private SpriteRenderer spr1;
    private bool menea = false;
    private float meneaDer = 0.02f;
    // Start is called before the first frame update
    void Start()
    {
        rBody = GetComponent<Rigidbody2D>();
        posIni = transform.position;
        spr1 = sprite1.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (menea)
        {
            transform.position = new Vector3 (transform.position.x + meneaDer, transform.position.y, transform.position.z);
            if(transform.position.x >= posIni.x + margen || transform.position.x <= posIni.x - margen) meneaDer *= -1;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "lovecraft")
        {
                Invoke("Cae", tiempoEspera);
                Invoke("Reaparece", tiempoReaparece);
                menea = true;
        }
    }

    private void Cae()
    {
        rBody.isKinematic = false;
    }
    
    private void Reaparece()
    {
        menea = false;
        rBody.velocity = Vector3.zero;
        rBody.isKinematic = true; 
        transform.position = posIni;
        Color c1 = spr1.material.color;
        c1.a = 0f;
        spr1.material.color = c1;
        StartCoroutine("FadeIn");

    }

    IEnumerator FadeIn()
    {
        for (float f = 0.0f; f <=1; f+= 0.1f)
        {
            Color c1 = spr1.material.color;
            c1.a = f;
            spr1.material.color = c1;
            yield return new WaitForSeconds(0.025f);
        }
    }
}

