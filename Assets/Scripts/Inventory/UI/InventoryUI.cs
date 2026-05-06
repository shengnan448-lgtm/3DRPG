using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    private bool isActive;
    public GameObject BagGameObject;
    public GameObject characterStatsGameObject;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isActive = !isActive;
            BagGameObject.SetActive(isActive);
            characterStatsGameObject.SetActive(isActive);
        }
    } 
}
