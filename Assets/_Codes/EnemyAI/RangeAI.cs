using UnityEngine;

public class RangeAI : MonoBehaviour
{
    [SerializeField]
    private float MaxDis;
    private Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float currectDis = Vector3.Distance(transform.position, playerTransform.position);
        
        if(currectDis <= MaxDis)
        {
            transform.LookAt(playerTransform.position);
        }
    }
}
