using UnityEngine;
using UnityEngine.AI;

public class MeleeAI : MonoBehaviour

{   
    [SerializeField]
    private float MaxDis;
    private Transform playerTransform;
    Vector3 StartPos;
    [SerializeField]
    private float meleeRange = 3;

    [SerializeField]
    private NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartPos = transform.position;
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }


    // Update is called once per frame
    void Update()
    {
        float currentDis = Vector3.Distance(transform.position, playerTransform.position);
        
        if(currentDis <= MaxDis && currentDis > meleeRange)
        {
            transform.LookAt(playerTransform.position);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            //Go To Player
            agent.SetDestination(playerTransform.position);
            // When In Melee Range - Attack!
    
        }
        else if(currentDis <= meleeRange)
        {
            lookatPlayer();
        }
        else
        {
            agent.SetDestination(StartPos);
        }
    }
    void lookatPlayer()
    {
        Vector3 targetToLookAt = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
            transform.LookAt(targetToLookAt);
    }

}





