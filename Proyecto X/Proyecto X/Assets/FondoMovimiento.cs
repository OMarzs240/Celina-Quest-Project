using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FondoMovimiento : MonoBehaviour

{
    [SerializeField] private Vector2 velocidadMovimiento; // Velocidad de movimiento del fondo
    private Vector2 offset; // Desplazamiento de la textura
    private Material material; // Material del fondo

    private void Awake()
    {
        // Obtén el material del componente SpriteRenderer
        material = GetComponent<SpriteRenderer>().material;
    }

    private void Update()
    {
        // Calcula el desplazamiento basado en la velocidad y el tiempo
        offset = velocidadMovimiento * Time.deltaTime;
        // Actualiza el desplazamiento de la textura en el material
        material.mainTextureOffset += offset;
    }
}