
using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public Transform player;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError("NavMesh Agent missing!");
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Enemy is NOT on NavMesh!");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player is NOT assigned!");
            return;
        }

        Debug.Log("Enemy AI Started!");
    }

    void Update()
    {
        if (agent != null && agent.isOnNavMesh && player != null)
        {
            agent.SetDestination(player.position);
        }
    }
}
