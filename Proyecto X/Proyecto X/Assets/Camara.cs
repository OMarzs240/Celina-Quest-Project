using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camara : MonoBehaviour
{
   public GameObject Celina; 

    void Update()
    {
        Vector3 position = transform.position;
        position.x = Celina.transform.position.x;
        transform.position = position;
    }
}
