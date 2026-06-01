using Unity.Cinemachine;
using UnityEngine;
using DG.Tweening;
public class PlayerShoot : MonoBehaviour
{
    [SerializeField] float maxFOV = 60f;
    [SerializeField] float minFOV = 40f;
    [SerializeField] float fireRateInSecond = 10;
    [SerializeField] float rotationSpeed = 10f;
    [SerializeField] CinemachineCamera cinemachineCamera;

    Animator _animator;
    InputManager _inputManager;
    Camera _mainCamera;

    float _time;
    bool _changeFOV;

    void Start()
    {
        _inputManager = InputManager.Instance;
        _mainCamera = Camera.main;
        _animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (_inputManager.Attack)
        {
            if (!_changeFOV)
            {
                DOVirtual.Float(cinemachineCamera.Lens.FieldOfView, minFOV, 0.1f, value => cinemachineCamera.Lens.FieldOfView = value);
                _changeFOV = true;
            }

            if (Time.time > _time)
            {
                Vector3 forward = _mainCamera.transform.forward;
                forward.y = 0;
                transform.forward = forward;
                _animator.SetTrigger("Shoot");
                _time = Time.time + 1f / fireRateInSecond;
            }
        }
        else
        {
            if(_changeFOV)
            {
                DOVirtual.Float(cinemachineCamera.Lens.FieldOfView, maxFOV, 0.1f, value => cinemachineCamera.Lens.FieldOfView = value);
                _changeFOV = false;
            }
        }
    }
    public void Shoot()
    {

        Debug.Log("Shoot");
    }
}
