using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public enum States
    {
        Patrolling,
        Chasing,
        Attacking
    }

    public States currentState;

    private NavMeshAgent _agent;

    [SerializeField]private Transform[] _patrolPoints;
    [SerializeField]private int _patrolIndex; 
    [SerializeField]private Transform _patrolAreaCenter; 
    [SerializeField]private Vector2 _patrolAreaSize; 
    [SerializeField] private float _detectionRange = 5; 
    [SerializeField] private float _searchRadius = 5f;
    
    private float _searchTimer; 
    [SerializeField] private float _searchWaitTime = 15f; 

    private Vector3 _playerLastPositionKnown; 

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentState = States.Patrolling;

        SetRandomPatrolPoint();
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case States.Patrolling:
                Patrol();
                break;
            case States.Chasing:
                Chase();
                break;
            case States.Searching: 
                Search();
                break
            case States.Attacking:
                Attack();
                break;
        }
    }

    void Patrol()
    {
        if(_agent.remainingDistance < 0.5f)
        {
            //SetRandomPatrolPoint();
            SetRandomAreaPoint();
        }
    }

    void Chase()
    {  
        if(!PlayerOnRange())
        {
            currentState = States.Searching;         
        }
        _agent.SetDestination(_playerTransform.position);
    }
    
    void Search() 
    {
        _searchTimer +-Time.deltaTime
    }
    
    void Attack()
    {
        
    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    } 

      void SetRandomAreaPoint()
    {
        float RandomX = Random.Range(-_patrolAreaSize.x / 2, _patrolAreaSize.x / 2);
        float RandomY = Random.Range(-_patrolAreaSize.y / 2, _patrolAreaSize.y / 2); 

        Vector3 RandomPoint = new Vector3(_patrolAreaCenter.position.x + RandomX, _patrolAreaCenter.position.y, _patrolAreaCenter. position.z + RandomY);
        _agent.SetDestination(RandomPoint);
    } 

    void SetRandomSearchPoint(Vector3 center, float radius, out Vector3 point)
    {
        Vector3 random
        NavMeshHit hit; 
        if(NavMesh.SamplePosition(randomPoint, out hit, 4, NavMesh.AllAreas))

    }

       void OnDrawGizmos()
    {
        Gizmos.color = Color.blue; 
        Gizmos.DrawWireCube(_patrolAreaCenter.position, new Vector3(_patrolAreaSize.x, 2, _patrolAreaSize.y)); 
        Gizmos.color = color.green;
        Gizmos.DrawireSphere(transform.position, _detectionRange);
    }

}
