using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 moveInput;
    private Rigidbody rb;

    void Awake() { rb = GetComponent<Rigidbody>(); }

    // >>> AÇILIR LİSTEDE GÖRÜNEN DOĞRU İMZA <<<
    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        // Yatay düzlemde hareket
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        Vector3 vel = new Vector3(move.x, rb.velocity.y, move.z);
        rb.velocity = vel;

        // Yönünü hareket yönüne çevir (isteğe bağlı)
        Vector3 look = new Vector3(moveInput.x, 0f, moveInput.y);
        if (look.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 0.2f);
    }
}


