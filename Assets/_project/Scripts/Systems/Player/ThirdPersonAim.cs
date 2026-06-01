using UnityEngine;

public class ThirdPersonAim : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float rotateSpeed;
    InputManager _inputManager;

    float _rotationX;
    float _rotationY;

    void Start()
    {
        _inputManager = InputManager.Instance;
    }

    void LateUpdate()
    {
        _rotationY += _inputManager.Look.x * rotateSpeed;
        _rotationX -= _inputManager.Look.y * rotateSpeed;
        _rotationX = Mathf.Clamp(_rotationX, -45f, 45f);

        target.rotation = Quaternion.Euler(_rotationX, _rotationY, 0);
    }
}
