using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static  class ExtensionMethod  
{
    private const float dotTreshold = 0.5f;
    public static bool IsFacingAttackTarget(this Transform transform,Transform targetTransform)
    {
        var dir = targetTransform.position - transform.position;
        dir.Normalize();
        float dot = Vector3.Dot(transform.forward, dir);
        if(dot>dotTreshold)
        {
           return true;
        }
        else
        {
          return  false;
        }
    }
}
