using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShelfItems : MonoBehaviour
{
    public List<Collider> hitboxes = new List<Collider> ();
    // Start is called before the first frame update
    void Start()
    {
        DisableItems();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnableItems()
    {
        foreach (Collider item in hitboxes)
        {
            item.enabled = true;
        }
    }

    public void DisableItems()
    {
        foreach (Collider item in hitboxes)
        {
            item.enabled = false;
        }
    }
}
