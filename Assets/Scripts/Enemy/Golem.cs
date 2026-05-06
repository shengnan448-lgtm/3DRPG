using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Golem : EnemyController
{
    public Rock Rock;
    public Transform rockCreatTransform;
     public void ThrowRock()
    {
        attackGameObject = FindObjectOfType<PlayerController>().gameObject;
        if(attackGameObject!=null)
        {
            var rock = Instantiate(Rock, rockCreatTransform.position, Quaternion.identity);
            rock.Kick(attackGameObject);
        }
    }
}
