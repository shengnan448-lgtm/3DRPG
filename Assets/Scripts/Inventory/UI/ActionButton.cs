using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionButton : MonoBehaviour
{
    public KeyCode keyCode;
    private void Update()
    {
        if(Input.GetKeyDown(keyCode))
        {
            GetComponentInParent<SlotHolder>().UseItem();
        }
    }
}
