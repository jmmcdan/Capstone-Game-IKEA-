using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseInteractableItem : MonoBehaviour
{
    public static bool mouseOver;
    MeshRenderer mr;
    public string itemName;
    public bool inCart = false;

    void Start()
    {
        mouseOver = false;
        mr = GetComponent<MeshRenderer>();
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

    public void PickUp()
    {
        inCart = true;
        OnMouseExit();
        gameObject.SetActive(false);
        Debug.Log(itemName);
    }
}
