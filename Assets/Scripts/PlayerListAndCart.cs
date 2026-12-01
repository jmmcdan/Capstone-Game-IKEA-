using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerListAndCart : MonoBehaviour
{
    public GameObject list;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            list.gameObject.SetActive(true);
        }
    }
}
