using UnityEngine;
using UnityEngine.AI;
public class AgentMovement : MonoBehaviour
{
    public GameObject goal;
    NavMeshAgent _agent;

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();  
    }

    private void Update()
    {
        _agent.destination = goal.transform.position;
    }
}
