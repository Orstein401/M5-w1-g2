using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    Rigidbody rb;
    float h;
    float v;
    float speed = 5f;


    void Start()
    {
     rb = GetComponent<Rigidbody>();   
    }

    void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0, v);
        rb.velocity = dir * speed;
    }
}
