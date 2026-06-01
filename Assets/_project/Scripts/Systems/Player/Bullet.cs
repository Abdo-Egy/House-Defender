using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    bool isActive;
    [SerializeField] float speed = 20f;
    [SerializeField] AudioSource _audioSource;
    Camera _mainCamera;

    private void Start()
    {
    }

    private void Update()
    {
        if (isActive)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }

    private void OnEnable()
    {
        isActive = true;

        _mainCamera = Camera.main;
        _audioSource.Play();

        StartCoroutine(DisableAfterTime());
    }

    private void OnDisable()
    {
        isActive = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (other.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(25);
                PlayerShoot.Instance.ReturnBulletToPool(gameObject);
            }
        }
    }

    IEnumerator DisableAfterTime()
    {
        WaitForSeconds waitForSeconds = new WaitForSeconds(3f);
        yield return waitForSeconds;
        PlayerShoot.Instance.ReturnBulletToPool(gameObject);
    }
}
