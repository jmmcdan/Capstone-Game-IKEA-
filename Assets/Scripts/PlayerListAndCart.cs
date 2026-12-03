using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerListAndCart : MonoBehaviour
{
    public GameObject list;
    public GameObject cartUI;
    public List<MouseInteractableItem> cart = new List<MouseInteractableItem>();
    public List<string> shoppingList = new List<string>();
    public TextMeshProUGUI inCart;
    public TextMeshProUGUI onList;

    void Start()
    {
        string onListText = "";
        foreach (string listItem in shoppingList)
        {
            onListText += listItem;
            onListText += "\n";
        }
        onList.text = onListText;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            list.gameObject.SetActive(true);
        } else if (Input.GetKeyDown(KeyCode.R))
        {
            cartUI.gameObject.SetActive(true);
        }
    }

    public void AddToCart(MouseInteractableItem item)
    {
        string inCartText = "";
        cart.Add(item);
        Debug.Log(item.itemName + " added, cart count: " + cart.Count);

        foreach(MouseInteractableItem cartItem in cart)
        {
            inCartText += cartItem.itemName;
            inCartText += "\n";
        }
        inCart.text = inCartText;
    }
}
