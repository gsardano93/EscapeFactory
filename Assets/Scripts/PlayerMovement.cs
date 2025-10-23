using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float groundDistance;
    [SerializeField] LayerMask whatIsGround;
    [SerializeField] float speed;
    CharacterController characterController;
    float gravity = -9.8f;
    Vector3 velocity;
    bool isGrounded;
    bool canMove = true;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundDistance, whatIsGround);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 moveDir = transform.forward * z + transform.right * x;
        if (canMove)
            characterController.Move(speed * moveDir * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundDistance);
    }
    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }

}
