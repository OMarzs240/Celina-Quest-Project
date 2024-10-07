using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript1 : MonoBehaviour
{
   public float moveSpeed = 5f;  // Velocidad de movimiento
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        // Obtén la referencia al Rigidbody2D del jugador
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Entrada del teclado para el movimiento horizontal
        float moveX = Input.GetAxisRaw("Horizontal");
        movement = new Vector2(moveX, 0f);  // Solo movimiento horizontal
    }

    void FixedUpdate()
    {
        // Aplica el movimiento al Rigidbody2D
        rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
    }
}
