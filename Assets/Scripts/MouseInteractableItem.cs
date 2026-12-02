using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseInteractableItem : MonoBehaviour
{
    public static bool mouseOver;
    bool active = false;
    MeshRenderer mr;
    public float playerActivateDistance;
    public Transform cam;

    void Start()
    {
        mouseOver = false;
        mr = GetComponent<MeshRenderer>();
    }
    
    void Update()
    {
        RaycastHit hit;
        active = Physics.Raycast(cam.position, cam.TransformDirection(Vector3.forward), out hit, playerActivateDistance);
        if (active == true && hit.transform.CompareTag("Item") == true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                    Debug.Log("Floor Item");
                    Destroy(hit.transform.gameObject);
                    //this.gameObject.SetActive(false);
            }
        }
        if (Cursor.visible == true)
        {
            //
        }
    }
    //For this to work item needs a material with emission color selected, but starting as disabled
    void OnMouseOver()
    {
        mr.material.EnableKeyword("_EMISSION");
        mouseOver = true;
    }

    void OnMouseExit()
    {
        mr.material.DisableKeyword("_EMISSION");
        mouseOver = false;
    }
}
