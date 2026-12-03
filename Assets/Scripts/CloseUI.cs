using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseUI : MonoBehaviour
{
    // Start is called before the first frame update

    // Update is called once per frame
    public GameObject Panel;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.R))
        {
            Panel.gameObject.SetActive(false);
        }
    }
}
