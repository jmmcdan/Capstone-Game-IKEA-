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

    public TextMeshProUGUI checkingOut;

    void Start()
    {
        string onListText = "";
        foreach (string listItem in shoppingList)
        {
            onListText += listItem;
            onListText += "\n";
        }
        onList.text = onListText;
        //string checkingOutText = "";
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

    public bool CheckOutTest()
    {
        if (cart.Count < shoppingList.Count) {
            //Debug.Log("You did not get all of the items on your shopping list!");
            checkingOut.text = "You did not get all of the items on your shopping list!";
            checkingOut.gameObject.SetActive(true);
            Invoke(nameof(Pause), 2.0f);
            return false;
        } else if (cart.Count > shoppingList.Count)
        {
            //Debug.Log("You have more items in your cart than on your shopping list!");
            checkingOut.text = "You have more items in your cart than on your shopping list!";
            checkingOut.gameObject.SetActive(true);
            Invoke(nameof(Pause), 2.0f);
            return false;
        } else
        {
            List<string> namesOfItemsInCart = new List<string>();
            foreach (MouseInteractableItem cartItem in cart)
            {
                namesOfItemsInCart.Add(cartItem.itemName);
            }

            foreach (string listItem in shoppingList)
            {
                if (!namesOfItemsInCart.Contains(listItem))
                {
                    //Debug.Log("You have the wrong items in your cart!");
                    checkingOut.text = "You have the wrong items in your cart!";
                    checkingOut.gameObject.SetActive(true);
                    Invoke(nameof(Pause), 2.0f);
                    return false;
                }
            }
        }
        Debug.Log("You found all of the items on your shopping list!");
        checkingOut.text = "You found all of the items on your shopping list!";
        checkingOut.gameObject.SetActive(true);
        Invoke(nameof(Pause), 2.0f);
        return true;
    }

    void Pause()
    {
        checkingOut.gameObject.SetActive(false);
    }
}
