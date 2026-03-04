using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moving_Player = 4f;


    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    private void FixedUpdate()
    {
        Vector2 inputVector = GameInput.instance.GetMovementVector(); 


        inputVector = inputVector.normalized;

        rb.MovePosition(rb.position + inputVector*(moving_Player*Time.fixedDeltaTime));
    }
}