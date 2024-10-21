using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript1 : MonoBehaviour
{
    public float Speed;
    public float JumpForce;
    public float moveSpeed = 5f;  // Velocidad de movimiento
    public float jumpCooldown = 0.5f; // Tiempo de cooldown para el salto
    private Rigidbody2D rb;
    private Animator Animator;
    private float Horizontal;
    private Vector2 movement;
    private bool Grounded;
    private bool canJump = true; // Indica si el personaje puede saltar
    private float jumpCooldownTimer = 0f; // Temporizador para el cooldown

    void Start()
    {
        // Obtén la referencia al Rigidbody2D y al Animator del jugador
        rb = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Entrada del teclado para el movimiento horizontal
        Horizontal = Input.GetAxisRaw("Horizontal");
        movement = new Vector2(Horizontal, 0f);  // Solo movimiento horizontal

        // Actualiza la dirección del personaje en función de la entrada
        if (Horizontal < 0.0f)
            transform.localScale = new Vector3(-0.4586448f, 0.405571f, 1.0f);
        else if (Horizontal > 0.0f)
            transform.localScale = new Vector3(0.4586448f, 0.405571f, 1.0f);

        // Actualiza el parámetro "RUNNING" para la animación
        Animator.SetBool("RUNNING", Horizontal != 0.0f);

        // Dibuja un rayo hacia abajo para verificar si el personaje está en el suelo
        Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);
        if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
        {
            Grounded = true;
        }
        else
        {
            Grounded = false;
        }

        // Actualiza el parámetro "IsJumping" para la animación de salto
        Animator.SetBool("IsJumping", !Grounded);

        // Actualiza el temporizador de cooldown para el salto
        if (!canJump)
        {
            jumpCooldownTimer += Time.deltaTime;
            if (jumpCooldownTimer >= jumpCooldown)
            {
                canJump = true;
                jumpCooldownTimer = 0f;
            }
        }

        // Salta si el jugador presiona "W", está en el suelo y puede saltar
        if (Input.GetKeyDown(KeyCode.W) && Grounded && canJump)
        {
            Jump();
        }
    }

    private void Jump()
    {
        // Aplica la fuerza de salto al Rigidbody2D
        rb.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        // Establece el parámetro "IsJumping" en true para activar la animación de salto
        Animator.SetBool("IsJumping", true);
        // Inicia el cooldown del salto
        canJump = false;
    }

    void FixedUpdate()
    {
        // Aplica el movimiento al Rigidbody2D
        rb.velocity = new Vector2(movement.x * moveSpeed, rb.velocity.y);
    }
}