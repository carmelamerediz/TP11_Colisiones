using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroColisiones : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

 
    void OnCollisionEnter(Collision col)
    {
       Debug.Log("Hubo una colision con " + col.gameObject.name);
       Destroy(col.gameObject, 3f);

    }
}
