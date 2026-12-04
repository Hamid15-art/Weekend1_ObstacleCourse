
using UnityEngine;
using UnityEngine.AI;

public class MazePlayer : MonoBehaviour
{
    [SerializeField] private Transform[] destinations;

    private NavMeshAgent agent;
    private int currentDestination = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();


        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        agent.radius = 0.3f;
        agent.stoppingDistance = 0.5f;
        if (agent == null)
        {
            Debug.LogError("NavMeshAgent missing!");
            return;
        }

        if (destinations == null || destinations.Length == 0)
        {
            Debug.LogError("Destinations not assigned!");
            return;
        }

        MoveToDestination();
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        if (agent.pathPending || !agent.hasPath)
            return;

        if (agent.pathStatus != NavMeshPathStatus.PathComplete)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            if (currentDestination < destinations.Length - 1)
            {
                currentDestination++;
                MoveToDestination();
            }
            else
            {
                agent.isStopped = true;
                Debug.Log(gameObject.name + " reached Destination 5");
            }
        }
    }

    void MoveToDestination()
    {
        if (destinations[currentDestination] == null)
        {
            Debug.LogError("Destination is missing!");
            return;
        }

        agent.isStopped = false;

        agent.SetDestination(
            destinations[currentDestination].position
        );

        Debug.Log(gameObject.name +
                  " moving to Destination " +
                  (currentDestination + 1));
    }
}
