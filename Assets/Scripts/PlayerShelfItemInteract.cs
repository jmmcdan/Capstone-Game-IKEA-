using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShelfItemInteract : MonoBehaviour
{
    public Camera cam;
    public PlayerListAndCart cartList;
    public OpenShelfGUI shelfGUI;
    private Ray mouse;
    bool active = false;


    // Start is called before the first frame update
    void Start()
    {
        cartList = GetComponent<PlayerListAndCart>();
        shelfGUI = GetComponent<OpenShelfGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (shelfGUI.currentShelf)
        {
            RaycastHit hit;
            mouse = cam.ScreenPointToRay(Input.mousePosition);
            active = Physics.Raycast(mouse, out hit, 10);
            if (active == true && hit.transform.CompareTag("ShelfItem") == true)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    Debug.Log("Shelf Item");
                    MouseInteractableItem item = hit.transform.GetComponent<MouseInteractableItem>();
                    if (item)
                    {
                        item.PickUp();
                        cartList.AddToCart(item);
                    }
                }
            }
        }
    }
}
