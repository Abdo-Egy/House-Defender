using Unity.Cinemachine;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
public class PlayerShoot : MonoBehaviour
{
    public static PlayerShoot Instance { get; private set; }

    [SerializeField] GameObject bullet;
    [SerializeField] Transform shootPoint;

    [SerializeField] float maxFOV = 60f;
    [SerializeField] float minFOV = 40f;
    [SerializeField] float fireRateInSecond = 10;
    [SerializeField] CinemachineCamera cinemachineCamera;

    Animator _animator;
    InputManager _inputManager;
    Camera _mainCamera;

    float _time;
    bool _changeFOV;

    Queue<GameObject> _bulletPool = new Queue<GameObject>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReturnBulletToPool(GameObject bullet)
    {
        bullet.SetActive(false);
        _bulletPool.Enqueue(bullet);
    }

    void Start()
    {
        _inputManager = InputManager.Instance;
        _mainCamera = Camera.main;
        _animator = GetComponent<Animator>();

        for (int i = 0; i < 20; i++)
        {
            GameObject obj = Instantiate(bullet);
            obj.SetActive(false);
            _bulletPool.Enqueue(obj);
        }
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
        if (_bulletPool.Count == 0)
        {
            GameObject obj = Instantiate(bullet);
            _bulletPool.Enqueue(obj);
        }

        GameObject bulletObj = _bulletPool.Dequeue();
        bulletObj.transform.position = shootPoint.position;
        bulletObj.transform.forward = _mainCamera.transform.forward;
        bulletObj.SetActive(true);
    }
}
