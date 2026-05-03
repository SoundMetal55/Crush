using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Selector : MonoBehaviour
{
    public Vector3 cursorPosition;
    public GameObject hoveredObject;
    public GameObject selectedObject;
    public GameObject targettedObject;

    public GameObject target;


    public RaycastHit hit;
    public Camera cam;

    
    public GameObject infoPanel;
    public TMP_Text infoPanelHeader;
    public TMP_Text infoPanelBody;
    public Canvas canvas;
    // Start is called before the first frame update
    void Start()
    {
        infoPanel = GameObject.Find("InfoPanel");
        infoPanelHeader = GameObject.Find("InfoPanelHeader").GetComponent<TMP_Text>();
        infoPanelBody = GameObject.Find("InfoPanelBody").GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        hoveredObject = null;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, 100))
        {
            hoveredObject = hit.transform.gameObject;
        }

        // display infopanel on right click hold
        if (Input.GetMouseButton(1))
        {
            selectedObject = hoveredObject;
            if (selectedObject == null)
            {
                infoPanel.SetActive(false);
            }
            else
            {
                UpdateInfoPanel();
            }
        }
        else
        {
            infoPanel.SetActive(false);
        }


        //cursorPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //hoveredObject = 
        //Debug.Log(Input.mousePosition);

        if (Input.GetMouseButtonDown(0) && hoveredObject != null)
        {
            if (hoveredObject.GetComponent<Health>() != null)
            {
                targettedObject = hoveredObject;
            }
            
            
            if (targettedObject != null)
            {
                if (targettedObject.GetComponent<Health>())
                {
                    Debug.Log("targetting enemy:" + targettedObject.name);
                }
            }
            else
            {
                
            }
        }

        MoveTarget();
    }

    public void MoveTarget()
    {
        if (targettedObject != null)
        {
            target.gameObject.SetActive(true);
            Vector3 targetPosition = targettedObject.transform.position + new Vector3(0f, targettedObject.transform.localScale.y / 2f, 0f);
            target.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            if (Mathf.Abs(targetPosition.x - target.transform.position.x) > 0.1f || Mathf.Abs(targetPosition.y - target.transform.position.y) > 0.1f)
            {
                target.transform.position = Vector3.Lerp(target.transform.position, targetPosition, 0.6f);
            }
            else
            {
                target.transform.position = targetPosition;
            }
        }
        else
        {
            target.gameObject.SetActive(false);
        }
    }

    public void UpdateInfoPanel()
    {
        //infoPanel.GetComponent<RectTransform>().anchoredPosition = Input.mousePosition;

        // have infobox switch positon based on whether it if off the screen or not

        float w = infoPanel.GetComponent<RectTransform>().rect.width;
        float h = infoPanel.GetComponent<RectTransform>().rect.height;
        infoPanel.transform.position = Input.mousePosition + new Vector3((w / 2) + 1f, (h / 2) + 1f, 0f);

        // update infopanel properties
        // display the info panel of a tile
        infoPanel.SetActive(true);
        if (selectedObject.GetComponent<IntentDisplay>() != null)
        {
            infoPanelHeader.text = selectedObject.name.ToString(); ;
            infoPanelBody.text = selectedObject.name.ToString();
        }
        if (selectedObject.GetComponent<Tile>() != null)
        {
            infoPanelHeader.text = selectedObject.GetComponent<Tile>().name.ToString();
            infoPanelBody.text = selectedObject.GetComponent<Tile>().name.ToString();
        }
        if (selectedObject.GetComponent<Health>() != null)
        {
            infoPanelHeader.text = selectedObject.name.ToString();
            infoPanelBody.text = selectedObject.name.ToString();
        }
        
    }
}
