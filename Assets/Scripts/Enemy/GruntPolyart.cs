using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GruntPolyart : EnemyController
{
    public float pushForce;
    /// <summary>
    /// 推力  人物不动
    /// </summary>
    public void TakeDizzy()
    {
        if(attackGameObject!=null)
        {
            transform.LookAt(attackGameObject.transform);
            var dir = -(transform.position - attackGameObject.transform.position);
            dir.Normalize();
            attackGameObject.GetComponent<NavMeshAgent>().isStopped = true;
            attackGameObject.GetComponent<NavMeshAgent>().velocity = pushForce * dir;
            attackGameObject.GetComponent<Animator>().SetTrigger("Dizzy");
        }
    }
}
