using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DestructorDeObjeto : MonoBehaviour
{
    // Referencia al jugador
    private Transform playerTransform; 

    // Distancia máxima que el obstáculo puede estar detrás del jugador antes de ser destruido.
    public float distanciaDestruccion = 10f; 

    void Start()
    {
        // Encontramos el objeto del jugador por su tag. ¡Asegúrate de que el coche tiene la tag "Player"!
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Comprobamos si la posición Z del objeto es al menos 20 unidades menor que la posición Z del jugador.
        if (transform.position.z < playerTransform.position.z - distanciaDestruccion)
        {
            Destroy(gameObject);
        }
    }
}
