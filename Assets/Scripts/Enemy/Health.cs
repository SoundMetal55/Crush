using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    public float health;
    public float maxHealth;

    public TMP_Text healthText;

    // Start is called before the first frame update
    void Awake()
    {
        foreach (var textbox in gameObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (textbox.name == "healthText")
            {
                healthText = textbox;
            }
        }
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        healthText.text = health.ToString();
        healthText.transform.position = Camera.main.WorldToScreenPoint(transform.position);

        if (health < 0f)
        {
            health = 0f;
        }

        if (health == 0f)
        {
            ApplyDeathBehavior();
        }
    }

    public float TakeDamage(int damageType, float damage, GameObject source)// , GameObject source) // add damage type, source of damage
    {
        float damageTaken;
        damageTaken = damage;
        health -= damageTaken;
        return damageTaken;
        //Debug.Log(this.transform.GetComponent<Puck>().puckType.ToString() + " took " + damage + " damage from " + source.transform.GetComponent<Puck>().puckType.ToString() + "! (" + health + "/" + maxHealth + ")");
        //Debug.Log(this.transform.gameObject.name + " took " + damage + "! (" + health + "/" + maxHealth + ")");

    }

    public void ApplyDeathBehavior()
    {
        //GameObject.Find("CombatSystem").GetComponent<CombatSystem>.RemoveEnemyFromCurrentInitiative();
    }
}
