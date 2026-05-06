using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SingleTon_NO<T> : MonoBehaviour where T : SingleTon_NO<T>//继承关系： T< SingleTon<T> < MonoBehaviour
{
    protected static T instance2;
    public static T Instance
    {
        get
        {
            return instance2;
        }
    }
    protected virtual void Awake()
    {
        if (instance2 != null)
        {
            Destroy(gameObject);
            return;
        } 
            instance2 = (T)this;
         
    }
}
