using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        // Scene surfaces register their baked data before Start runs.
        agent.enabled = true;
    }

    private void Update()
    {
        if (player != null && agent.isOnNavMesh)
            agent.SetDestination(player.position);
        else if (agent.isOnNavMesh && agent.hasPath)
            agent.ResetPath();
    }
}
