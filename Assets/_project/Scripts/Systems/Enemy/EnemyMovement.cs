using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float damage = 20;
    [SerializeField] private float speed = 5;
    [SerializeField] private float jumpDistance;
    [SerializeField] Transform particle;

    HouseManager _target;
    NavMeshAgent _agent;
    Animator _animator;

    void Start()
    {
        _target = HouseManager.Instance;
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _agent.SamplePathPosition(NavMesh.AllAreas, 10, out NavMeshHit hit);
        transform.position = hit.position;
    }
    void Update()
    {
        if ((transform.position - _target.transform.position).sqrMagnitude > jumpDistance * jumpDistance)
        {
            if (!_agent.hasPath)
            {
                _agent.SetDestination(_target.transform.position);
            }
        }
        else
        {
            _animator.SetTrigger("Jump");
        }
    }
    public void Bomb()
    {
        _target.HouseHealth.TakeDamage(damage);
        Damage();
    }

    public void Damage()
    {
        particle.transform.parent = null;
        particle.gameObject.SetActive(true);
        WaveManager.Instance.RemoveEnemyFromList(gameObject);
        Destroy(gameObject);
    }
}
