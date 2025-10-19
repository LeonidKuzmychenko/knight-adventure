using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {

    public static Player Instance {
        get; private set;
    }

    private Rigidbody2D rb;
    private float moveSpeed = 3f;

    private float minMoovingSpeed = 0.1f;
    private bool isRunning = false;

    private void Awake() {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate() {
        HandleMovement();

    }

    private void HandleMovement() {
        Vector2 inputVector = GameInput.Instance.GetMovementVector();
        rb.MovePosition(rb.position + inputVector * moveSpeed * Time.fixedDeltaTime);
        isRunning = Math.Abs(inputVector.x) > minMoovingSpeed || Math.Abs(inputVector.y) > minMoovingSpeed;
    }

    public bool IsRunning() {
        return isRunning;
    }
    public Vector3 GetPlayerScreenPosition() {
        return Camera.main.WorldToScreenPoint(transform.position);
    }
}
