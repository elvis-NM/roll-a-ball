using UnityEngine;
using UnityEngine.AI;

public class PirateMovement : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            navMeshAgent.SetDestination(player.position);
            // Bounce 
            navMeshAgent.baseOffset = Mathf.Sin(Time.time * 5f) * 0.5f;
        }
    }
}
