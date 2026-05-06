using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SingleTon<T> : MonoBehaviour where T:SingleTon<T>//继承关系： T< SingleTon<T> < MonoBehaviour
{
    protected static T instance;
    public  static  T Instance
    {
        get
        {
            return instance;
        }
    }
    protected virtual void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
            instance = (T)this;

        DontDestroyOnLoad(this);
    }
}
