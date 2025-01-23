using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.AI;

public class RangeAI : MonoBehaviour
{
    [SerializeField]
    private float MaxDis;
    private Transform playerTransform;
    private NavMeshAgent agent;
    Vector3 StartingPos;
    public GameObject bomb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartingPos = transform.position;
        agent = GetComponent<NavMeshAgent>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float currentDis = Vector3.Distance(transform.position, playerTransform.position);
        
        if(currentDis <= MaxDis)
        {
            Vector3 targetToLookAt = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
            transform.LookAt(targetToLookAt);
            Shoot();
        }
        else if(currentDis > MaxDis && currentDis < MaxDis + 8 )
        {
         
        }
        else
        {
                //Return
                agent.SetDestination(StartingPos);
        }
    }

    void Shoot ()
    {
        Instantiate(bomb, transform.position, transform.rotation);
    }
}
