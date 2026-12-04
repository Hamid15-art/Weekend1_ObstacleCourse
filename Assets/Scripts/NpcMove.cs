
using UnityEngine;
using UnityEngine.AI;

public class NpcMove : MonoBehaviour
{
    [SerializeField] private Transform[] destinations;

    private NavMeshAgent agent;
    private int currentDestination = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (destinations.Length > 0)
        {
            agent.SetDestination(destinations[currentDestination].position);
        }
    }

    void Update()
    {
        if (agent.pathPending)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            if (currentDestination < destinations.Length - 1)
            {
                currentDestination++;

                agent.SetDestination(
                    destinations[currentDestination].position
                );
            }
        }
    }
}
