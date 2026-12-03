using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFloorItemInteract : MonoBehaviour
{
    bool active = false;
    public float playerActivateDistance;
    public Transform cam;
    public PlayerListAndCart cartList;

    void Start()
    {
        cartList = GetComponent<PlayerListAndCart>();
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
                MouseInteractableItem item = hit.transform.GetComponent<MouseInteractableItem>();
                if (item)
                {
                    item.PickUp();
                    cartList.AddToCart(item);
                }
            }
        } else if (active == true && hit.transform.CompareTag("Checkout") == true && Input.GetKeyDown(KeyCode.E) == true)
        {
            cartList.CheckOutTest();
        }
    }
}
