using UnityEngine;
using System.Collections;

public class Viento : MonoBehaviour
{
    [SerializeField] float influencia = 0;
    [SerializeField] int direccionx = 0;
    [SerializeField] int direcciony = 0;
    
    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(Movimiento());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        Vector2 velocidadViento = new Vector2(direccionx * influencia, direcciony * influencia);

        //rb.linearVelocity += velocidadViento;
        rb.AddForce (velocidadViento);
    }

    IEnumerator Movimiento()
    {
        while (true)
        {   
            yield return new WaitForSeconds(Random.Range(5f,15f));
            direccionx = Random.Range (-1, 2);
            direcciony = Random.Range (-1, 2);
            if (direccionx != 0 || direcciony != 0){
            influencia = Random.Range (0.1f, 0.2f);
            print ("Direccion del viento: " + direccionx * influencia + "X\n" + direcciony * influencia + "Y\n");
            }
            else
            {
                influencia = 0f;
            }

        }
    }
}
