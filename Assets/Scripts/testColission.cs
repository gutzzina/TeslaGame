using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Capsule"))
        {
            Debug.Log("La cápsula ha chocado con el cubo.");
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Capsule"))
        {
            Debug.Log("La cápsula sigue colisionando con el cubo.");
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Capsule"))
        {
            Debug.Log("La cápsula dejó de colisionar con el cubo.");
        }
    }
}