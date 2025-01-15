using UnityEngine;

public class HealPlayer : MonoBehaviour
{
    [SerializeField]
    int GainAmount;
    public GameObject pickParticle;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            //smoke poof
            Instantiate(pickParticle,transform.position, transform.rotation);
            other.GetComponent<PlayerHealthHandler>().GainHealth(GainAmount);
             Destroy(gameObject);
        }
    }
}