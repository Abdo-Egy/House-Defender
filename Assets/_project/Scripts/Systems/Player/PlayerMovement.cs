using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float runSpeed = 6f;
    [SerializeField] float jumpPower = 5f;
    [SerializeField] float gravityPower = -20f;
    [SerializeField] float rotationSpeed = 10f;

    InputManager _inputManager;
    CharacterController _characterController;
    Animator _animator;

    Vector3 velocity;

    void Start()
    {
        _inputManager = InputManager.Instance;
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
        ApplyGravity();
        Jump();
    }

    void Move()
    {
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        Vector3 dir = camForward * _inputManager.Move.y + camRight * _inputManager.Move.x;
            
        if(dir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        Vector3 move = dir * runSpeed;

        move.y = velocity.y;

        _characterController.Move(move * Time.deltaTime);
        

        if (dir.magnitude != 0)
        {
            _animator.SetFloat("Speed", dir.magnitude, 0.1f, Time.deltaTime);
        }
        else
        {
            _animator.SetFloat("Speed", 0, 0.1f, Time.deltaTime);
        }

    }

    void Jump()
    {
        if (_characterController.isGrounded && _inputManager.Jump)
        {
            velocity.y = Mathf.Sqrt(jumpPower * -2f * gravityPower);
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravityPower * Time.deltaTime;
    }
}