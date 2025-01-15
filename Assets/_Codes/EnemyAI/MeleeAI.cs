using UnityEngine;
using UnityEngine.AI;

public class MeleeAI : MonoBehaviour

{   
    [SerializeField]
    private float MaxDis;
    private Transform playerTransform;

    [SerializeField]
    private NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }


    // Update is called once per frame
    void Update()
    {
        float currectDis = Vector3.Distance(transform.position, playerTransform.position);
        
        if(currectDis <= MaxDis)
        {
            transform.LookAt(playerTransform.position);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            //Go To Player
            agent.SetDestination(playerTransform.position);
            // When In Melee Range - Attack!
            
        }
    }
}





