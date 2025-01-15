using UnityEngine;

public class Heart : MonoBehaviour
{
    public GameObject heartPickupFx;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Instantiate(heartPickupFx,transform.position, transform.rotation);
            other.GetComponent<PlayerHealthHandler>().GainMaxHealth();
             Destroy(gameObject);
        }
    }
}
