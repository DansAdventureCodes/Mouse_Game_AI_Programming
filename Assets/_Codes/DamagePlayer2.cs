using UnityEngine;
using Unity.VisualScripting;
using UnityEngine;

public class DamagePlayer2 : MonoBehaviour
{

    public int damage;
    public float pushback;
   private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision detected with: " + other.gameObject.name);
        //if(other.gameObject.tag == "Player")
        if (other.gameObject.tag == "Player")
        {
            Vector3 push = transform.position - other.transform.position;
            push = push.normalized * pushback;
            other.GetComponent<PlayerHealthHandler>().LoseHealth(damage, push);
        }
    }

}