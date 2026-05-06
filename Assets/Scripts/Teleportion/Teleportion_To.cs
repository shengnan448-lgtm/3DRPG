using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Teleportion_Type
{
    SameScene,DifferectScene
} 
public class Teleportion_To : MonoBehaviour
{
    public Teleportion_Type teleportion_type;
    [Header("场景名")]
    public string stringName;
    public Teleportion_Enum teleportion_TO;
    private bool isTeleported;
    private void Update()
    {
        if(isTeleported&&Input.GetKeyDown(KeyCode.E))
        {
            SceneController.Instance.Transition(this);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isTeleported = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isTeleported = false;
        }
    }
}
