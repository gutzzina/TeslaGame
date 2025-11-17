using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{

    public GameObject seccionTriviaPrefab; // ¡Arrastra el prefab especial aquí!
    public int intervaloObstaculos = 10; // Cada cuántos obstáculos normales aparece la sección especial
    private int contadorObstaculos = 0; // Contador interno

    public float espaciadoExtraTrivia = 30f;

    // Arreglo (Array) para almacenar todos tus prefabs de obstáculos (los modelos 3D).
    public GameObject[] obstaculoPrefabs; 

    // Referencia al objeto del jugador para saber dónde está.
    public Transform playerTransform;

    // Distancia Z mínima antes de generar el siguiente obstáculo.
    public float spawnDistancia = 80f; 

    public float distanciaInicialSegura = 30f;

    // Distancia Z actual más lejana donde se ha generado un obstáculo.
    private float zMaxGenerado = 0f; 

    // La distancia que debe haber entre los obstáculos.
    public float distanciaEntreObstaculos = 15f; 

    public float alturaDeGeneracionY = 0.0f;
    public float[] posicionesXCarriles = { -3.22f, 0f, 3.14f };

    void Start()
    {
        // Al arrancar el juego, establecemos el límite de generación muy adelante.
        // Esto crea un espacio libre antes del primer obstáculo.
        zMaxGenerado = distanciaInicialSegura;
    }

    void Update()
    {
        // Si el jugador se ha acercado a la última posición generada, 
        // ¡es hora de generar más!
        if (playerTransform.position.z + spawnDistancia > zMaxGenerado)
        {
            GenerarObstaculo();
        }
    }

    void GenerarObstaculo()
   {
    // Calculamos la posición Z 'base' para la siguiente generación
    float nuevaPosicionZ = zMaxGenerado + distanciaEntreObstaculos;

    if (contadorObstaculos >= intervaloObstaculos)
    {
        // APLICAMOS EL ESPACIO EXTRA:
        // Si toca la trivia, incrementamos la posición Z antes de generar.
        nuevaPosicionZ += espaciadoExtraTrivia; 
        
        // 1. Generar la Sección de Trivia
        Vector3 spawnPositionTrivia = new Vector3(0f, alturaDeGeneracionY, nuevaPosicionZ);
        Instantiate(seccionTriviaPrefab, spawnPositionTrivia, Quaternion.identity);
        
        // Reiniciamos el contador
        contadorObstaculos = 0;
    }
    else
    {
        // 2. Generar Obstáculo Normal (lógica actual sin cambios)
        int indiceAleatorio = Random.Range(0, obstaculoPrefabs.Length);
        GameObject obstaculoElegido = obstaculoPrefabs[indiceAleatorio];

        float nuevaPosicionX = posicionesXCarriles[Random.Range(0, posicionesXCarriles.Length)];
        Vector3 spawnPosition = new Vector3(nuevaPosicionX, alturaDeGeneracionY, nuevaPosicionZ);
        
        Instantiate(obstaculoElegido, spawnPosition, Quaternion.identity);

        // Incrementamos el contador
        contadorObstaculos++; 
    }
    
    // 3. Actualizar la posición más lejana generada con el valor (ajustado o no) de nuevaPosicionZ
    zMaxGenerado = nuevaPosicionZ;
}
}