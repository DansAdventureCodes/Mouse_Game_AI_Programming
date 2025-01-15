using System.Data;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthHandler : MonoBehaviour
    
{
    [SerializeField]
    private int PlayerMaxHealth;
    [SerializeField]
    private int PlayerCurrentHealth;
    private PlayerController _PlayerController;

    public GameObject pickParticle;
    public Transform topPlayerHead;
    public Image HeartIcon;
    public Transform HeartPanel;
    public Color FillColor, EmptyColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        
        _PlayerController = GetComponent<PlayerController>();
        
        for (int i = 0; i < PlayerMaxHealth; i++)
        {
            Image icon = Instantiate(HeartIcon, HeartPanel);
            icon.color = FillColor;
        }

        PlayerCurrentHealth = PlayerMaxHealth;
        
    }

    // Update is called once per frame
    void Update()
    {
        if(PlayerCurrentHealth <= 0)
        {
            print("Player Is Dead");
        }
        UpdateHeart();
    }

    public void GainMaxHealth()
    {
        PlayerMaxHealth += 1;
        ResetHealth();
    }


    public void GainHealth(int amount)
    {
        PlayerCurrentHealth += amount;
        GameObject clone = Instantiate(pickParticle,topPlayerHead.position, topPlayerHead.rotation);
        clone.transform.SetParent(topPlayerHead);
        if(PlayerCurrentHealth > PlayerMaxHealth)
        {
            PlayerCurrentHealth = PlayerMaxHealth;
        }
        //UpdateHeart();
    }
    public void LoseHealth(int amount, Vector3 push)
    {
        Debug.Log("amount to lose:" + amount);
        PlayerCurrentHealth -= amount;
        if(PlayerCurrentHealth < 0)
        {
            PlayerCurrentHealth = 0;
        }
        _PlayerController.controller.Move(- push);
        _PlayerController.flashRed();
        //UpdateHeart();

        //======================This part was moved from Update function=============================
        if (PlayerCurrentHealth <= 0)
        {
            print("Player Is Dead"); //disable movement & kill player
        }
        //===========================================================================================

        UpdateHeart();
    }

    public void ResetHealth()
    {
        PlayerCurrentHealth = PlayerMaxHealth;
        Image icon = Instantiate(HeartIcon, HeartPanel);
            icon.color = FillColor;
            //UpdateHeart();
    }

    void UpdateHeart()
    {
        //=======================this is the old code=========================
        /*Image[] icons = HeartPanel.GetComponentsInChildren<Image>();
        for (int n = 0; n < PlayerMaxHealth; n++)
        {
            if (n < PlayerCurrentHealth)
            {
                icons[n].color = FillColor;
            }
            else
            {
                icons[n].color = EmptyColor;
            }
        }*/
        //====================================================================

        //=================This is new code=================================== 
        int counter = 0;
        foreach (Transform child in HeartPanel)
        {
            var img = child.GetComponent<Image>();
            if (counter < PlayerCurrentHealth)
            {
                img.color = FillColor;
            }
            else
            {
                img.color = EmptyColor;
            }
            counter++;
        }
        //====================================================================
    }
}
