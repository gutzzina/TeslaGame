using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{

    // NUEVAS VARIABLES PARA CONTROL DE TRIVIA
    public int maxTriviaCount = 3; // Máximo de preguntas que tienes
    private int triviaSpawnCount = 0; // Contador que será usado como ID (0, 1, 2)

    public QuizManager quizManager;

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
        float nuevaPosicionZ = zMaxGenerado + distanciaEntreObstaculos;
        bool seGeneroSoloObstaculoNormal = true; // Bandera para controlar si generamos la trivia


        // VERIFICACIÓN PRINCIPAL: Solo ejecuta la lógica si la bandera está activa.
        if (QuizManager.triviaGeneracionActivada)
        {
            // LÓGICA DE TRIVIA
            if (contadorObstaculos >= intervaloObstaculos)
            {
                // 1. Verificar si hay preguntas disponibles y si la secuencia NO está activa
                if (triviaSpawnCount < maxTriviaCount && quizManager != null && !quizManager.isSequenceActive)
                {
                    // Toca generar la sección de Trivia

                    // Aplicamos el espacio extra
                    nuevaPosicionZ += espaciadoExtraTrivia; 
                    
                    Vector3 spawnPositionTrivia = new Vector3(0f, alturaDeGeneracionY, nuevaPosicionZ);
                    
                    // Instanciar y OBTENER REFERENCIA
                    GameObject triviaGO = Instantiate(seccionTriviaPrefab, spawnPositionTrivia, Quaternion.identity);
                    
                    // Asignar el ID usando el nuevo script
                    TriviaSectionController sectionController = triviaGO.GetComponent<TriviaSectionController>();
                    if (sectionController != null)
                    {
                        sectionController.questionID = triviaSpawnCount; // Asigna 0, luego 1, luego 2
                    }
                    
                    // Actualizar contadores
                    triviaSpawnCount++;
                    contadorObstaculos = 0; // Reiniciamos el ciclo
                    seGeneroSoloObstaculoNormal = false; // Indicamos que SÍ se generó la trivia
                }
                // else: Si toca trivia, pero isSequenceActive es TRUE, no hacemos nada aquí
                //       y dejamos que el código genere un obstáculo normal abajo.
            }
        }

        // LÓGICA DE OBSTÁCULO NORMAL
        if (seGeneroSoloObstaculoNormal)
        {
            // Generar Obstáculo Normal (usando tu lógica existente)
            int indiceAleatorio = Random.Range(0, obstaculoPrefabs.Length);
            GameObject obstaculoElegido = obstaculoPrefabs[indiceAleatorio];

            float nuevaPosicionX = posicionesXCarriles[Random.Range(0, posicionesXCarriles.Length)];
            Vector3 spawnPosition = new Vector3(nuevaPosicionX, alturaDeGeneracionY, nuevaPosicionZ);
            
            Instantiate(obstaculoElegido, spawnPosition, Quaternion.identity);

            // Solo incrementamos si fue un obstáculo normal
            contadorObstaculos++; 
        }
        
        // Actualizar la posición más lejana generada
        zMaxGenerado = nuevaPosicionZ;
    }
}