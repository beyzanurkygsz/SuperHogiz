using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coinSystem : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("character"))
        {
            Destroy(gameObject);
        }
    }
}
