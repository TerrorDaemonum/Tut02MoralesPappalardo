using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Collectible : MonoBehaviour
{
    public float rotateSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
}

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0);



    }
    private void OnTriggerEnter(Collider other)
    {
        
        
            Destroy(gameObject);
        
    }
}
