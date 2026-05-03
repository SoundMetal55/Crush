using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    public float health;
    public float maxHealth;

    public TMP_Text healthText;

    public float overhealth;
    public TMP_Text overhealthText;

    public void OnEnable()
    {
        EventSystem.onEnemyRoundEnded += RemoveOverhealth;
    }

    public void OnDisable()
    {
        EventSystem.onEnemyRoundEnded -= RemoveOverhealth;
    }

    // Start is called before the first frame update
    void Awake()
    {
        foreach (var textbox in gameObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (textbox.name == "healthText")
            {
                healthText = textbox;
            }
            if (textbox.name == "overhealthText")
            {
                overhealthText = textbox;
            }
        }
        health = maxHealth;
        overhealth = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        healthText.text = health.ToString();
        healthText.transform.position = Camera.main.WorldToScreenPoint(transform.position);

        if (overhealth > 0)
        {
            overhealthText.text = overhealth.ToString();
        }
        else
        {
            overhealthText.text = "";
        }
        
        overhealthText.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3 (-1f, 0f, 0f));
    }
    public void RemoveOverhealth()
    {
        overhealth = 0f;
    }

    public float AddOverhealth(int overhealthType, float newOverhealth, GameObject source)// , GameObject source) // add damage type, source of damage
    {
        overhealth += newOverhealth;
        return newOverhealth;
    }

    public float TakeDamage(int damageType, float damage, GameObject source)// , GameObject source) // add damage type, source of damage
    {
        float unblockedDamage = damage;

        unblockedDamage -= overhealth;
        overhealth -= damage;

        if (unblockedDamage < 0f)
        {
            unblockedDamage = 0f;
        }

        if (overhealth < 0f)
        {
            overhealth = 0f;
        }

        health -= unblockedDamage;
        return unblockedDamage;

        if (health < 0f)
        {
            health = 0f;
        }

        if (health == 0f)
        {
            ApplyDeathBehavior();
        }

        //Debug.Log(this.transform.GetComponent<Puck>().puckType.ToString() + " took " + damage + " damage from " + source.transform.GetComponent<Puck>().puckType.ToString() + "! (" + health + "/" + maxHealth + ")");
        //Debug.Log(this.transform.gameObject.name + " took " + damage + "! (" + health + "/" + maxHealth + ")");

    }

    public void ApplyDeathBehavior()
    {
        //GameObject.Find("CombatSystem").GetComponent<CombatSystem>.RemoveEnemyFromCurrentInitiative();
    }
}
