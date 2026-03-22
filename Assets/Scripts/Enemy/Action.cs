using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Action : MonoBehaviour
{

    public TMP_Text actionText;
    public GameObject intentText;
    public GameObject intentDisplay;
    public GameObject intentDisplayPrefab;
    public Material intentDisplayMaterialActive;
    public Material intentDisplayMaterialInactive;



    public bool intended;

    public GameObject player;
    public GameObject source;
    public Selector selector;

    public List<GameObject> targets;
    public int actionPointCost;

    public float startingInitiative;
    public float initiative; // the weight determining whether or not an ability is selected to be used or not

    public float speed; // the weight determining the order in which the ability is used when queued with other abilities. speed is static

    

    // Start is called before the first frame update
    void Awake()
    {
        foreach (var textbox in gameObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (textbox.name == "actionText")
            {
                actionText = textbox;
            }
        }
        player = GameObject.Find("Player");
        selector = FindObjectOfType<Selector>();
        source = this.gameObject.transform.parent.gameObject;
        initiative = startingInitiative;
        intentDisplayPrefab = gameObject.transform.parent.gameObject.transform.Find("intentDisplayPrefab").gameObject;
        intentDisplayMaterialActive = intentDisplayPrefab.GetComponent<MaterialContainer>().intentDisplayMaterialActive;
        intentDisplayMaterialInactive = intentDisplayPrefab.GetComponent<MaterialContainer>().intentDisplayMaterialInactive;
        //intentDisplayMaterialInactive;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RemoveAction()
    {
        Destroy(intentDisplay);
        Destroy(this); // need to reevaluate initiative after destroying
    }

    public void DisableIntentDisplay()
    {
        intended = false;
        if (intentDisplay != null)
        {
            intentDisplay.SetActive(false);
            intentText.SetActive(false);
        }
        
    }

    public void EnableIntentDisplay()
    {
        intended = true;
        if (intentDisplay != null)
        {
            intentDisplay.SetActive(true);
            intentText.SetActive(true);
        }
        else
        {
            intentDisplay = Instantiate(intentDisplayPrefab, new Vector3(0, 0, 0), Quaternion.identity);
            intentText = intentDisplay.transform.Find("Canvas").transform.gameObject;
            intentText = intentText.transform.GetChild(0).gameObject;
            intentDisplay.SetActive(true);
            intentText.SetActive(true);
        }
        intentDisplayPrefab.GetComponent<Renderer>().material = intentDisplayMaterialInactive;
    }

    public virtual void UpdateIntentDisplay()
    {
        if (intended)
        {
            EnableIntentDisplay();
            UpdateIntentText();
        }
        else
        {
            DisableIntentDisplay();
        }
    }

    public virtual void UpdateIntentText()
    {
        intentText.GetComponent<TMP_Text>().text = "xxx";
    }

    public virtual IEnumerator PerformAction()
    {
        intentDisplayPrefab.GetComponent<Renderer>().material = intentDisplayMaterialActive;
        AcquireTargets();
        //do the action until finished
        FinishAction();
        yield return null;
    }

    public virtual void AcquireTargets()
    {
        targets.Clear();
        if (source.tag == "Enemy")
        {
            Debug.Log("Enemy activated ability: empty target selection");
        }
        if (source.tag == "Ally")
        {
            Debug.Log("Ally activated ability: empty target selection");
        }
        if (source.tag == "Player")
        {
            Debug.Log("Player activated ability: empty target selection");
        }
    }

    // initiative of the action is set when ordering them
    public virtual float UpdateActionInitiative()
    {
        return startingInitiative;
    }

    public void FinishAction()
    {
        gameObject.transform.parent.gameObject.GetComponent<Enemy>().performingIntendedAction = false;
        //GetComponent<Enemy>().intendedActions.RemoveAt(0);
        gameObject.transform.parent.gameObject.GetComponent<Enemy>().intendedActions.Remove(this);
        intentDisplayPrefab.GetComponent<Renderer>().material = intentDisplayMaterialInactive;
        DisableIntentDisplay();
    }
}
