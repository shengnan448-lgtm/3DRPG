using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public enum RockStates { HitPlayer,HitEnemy,HitNothing}
public class Rock : MonoBehaviour
{
    [Header("发射的力")]
    public float kickForce;
    [Header("击退的力")]
    public float hitForce;
    [Header("方向")]
    public Vector3 dir;
    [Header("威力")]
    public int damage;
   [HideInInspector] public Rigidbody rb;
   [HideInInspector]public RockStates rockStates;
    private GameObject target;
    public GameObject destroyEffect;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {   
        //rb.velocity.sqrMagnitude<=1时，等于不动 
        if(rb.velocity.sqrMagnitude<1f)
        {
            rockStates = RockStates.HitNothing;
        }
    }
    public void Kick(GameObject targetObject)
    {
        target = targetObject;
        dir = -(transform.position - targetObject.transform.position+Vector3.up);
        dir.Normalize();
        rb.AddForce(dir * kickForce, ForceMode.Impulse);
        rb.velocity = new Vector3(1, 1, 1);
        rockStates = RockStates.HitPlayer; 
    }

    private void OnCollisionEnter(Collision other)
    {
        switch (rockStates)
        {
            case RockStates.HitPlayer:
                HitPlayer(other);
                break;
            case RockStates.HitNothing:
                HitNothing();
                break;
            case RockStates.HitEnemy:
                HitEnemy(other);
                break;
            default:
                break;
        }
    }

    private void HitEnemy(Collision other)
    {
        if(other.collider.tag=="Enemy")
        { 
            other.gameObject.GetComponent<Character>().TakeDamage(damage, other.gameObject.GetComponent<Character>());
             Instantiate(destroyEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void HitNothing()
    { 
    }

    private void HitPlayer(Collision other)
    {
        if(other.collider.tag=="Player")
        {
            target.GetComponent<NavMeshAgent>().isStopped = true;
            target.GetComponent<NavMeshAgent>().velocity = dir * hitForce;
            target.GetComponent<Animator>().SetTrigger("Dizzy");
            target.GetComponent<Character>().TakeDamage(damage, target.GetComponent<Character>());
            rockStates = RockStates.HitNothing;
        }
    }
}
