using Unity.VisualScripting;
using UnityEngine;

public class DamagePlayer : MonoBehaviour
{

   private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("fire");
        //if(other.gameObject.tag == "Player")
        if (other.gameObject.GetComponent<PlayerController>()!=null)
        {
            print ("ouch");
        }
    }

}
