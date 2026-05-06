 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class PlayerController : MonoBehaviour 
{
    private NavMeshAgent agent;
    private Animator animator;
    private GameObject currentTargetObject;
    private float lastTime;
    private Character characterData;
    private bool isDead;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        characterData = GetComponent<Character>(); 
    } 
    private void OnEnable()
    {
        GameManager.Instance.RegisterCharacter(characterData); 
        MouseManager.Instance.eventCursorOnClicked += OnEventCursorOnClicked;
        MouseManager.Instance.eventAttackEnemyClicked += OnEventAttackEnemyClicked; 

    }
    private void OnDisable()
    { 
        MouseManager.Instance.eventCursorOnClicked -= OnEventCursorOnClicked;
        MouseManager.Instance.eventAttackEnemyClicked -= OnEventAttackEnemyClicked; 
    }

    private void PlayerDie()
    {
        MouseManager.Instance.eventCursorOnClicked -= OnEventCursorOnClicked;
        MouseManager.Instance.eventAttackEnemyClicked -= OnEventAttackEnemyClicked;
    }
    private void Update()
    {
        if (characterData.CurrentHealth <= 0)
            isDead = true; 
        if(isDead)
        {
            PlayerDie();
            GameManager.Instance.AllEndNotify();
        }
        SwitchAnimations();
        lastTime -= Time.deltaTime;
        InventoryManager.Instance.SetUpHealth_Attack(characterData.characterAttack_SO, characterData.characterData_SO);
    }

    private void OnEventAttackEnemyClicked(GameObject targetGameObject)
    {
         if(targetGameObject!=null)
        {
            currentTargetObject = targetGameObject;
            StartCoroutine(MoveToAttackTarget(targetGameObject));
        }
    }
    IEnumerator MoveToAttackTarget(GameObject target)
    {
        agent.isStopped = false;
        transform.LookAt(target.transform);
        while (Vector3.Distance(transform.position, target.transform.position)>characterData.characterAttack_SO.attackRange+agent.radius)
        {
            agent.destination = target.transform.position;
            yield return null;
        }
        agent.isStopped = true;
        if(lastTime<0)
        {
            animator.SetTrigger("Attack");
            characterData.isCritical = Random.value < characterData.characterAttack_SO.criticalChance;
            lastTime = characterData.characterAttack_SO.coolDown;
        }
    }
    private void SwitchAnimations()
    {
        animator.SetFloat("Speed", agent.velocity.magnitude);
        animator.SetBool("Critical", characterData.isCritical);
        animator.SetBool("Death", isDead); 
    }
    private void OnEventCursorOnClicked(Vector3 vector)
    { 
        StopAllCoroutines();
        agent.isStopped = false;
        agent.destination = vector;
    }
    public void Hit()
    {
        if (currentTargetObject.tag == "Rock"&&currentTargetObject.GetComponent<Rock>().rockStates==RockStates.HitNothing)
        {
            currentTargetObject.GetComponent<Rock>().rb.velocity = Vector3.one;
            var dir = (currentTargetObject.transform.position - transform.position).normalized;
            currentTargetObject.GetComponent<Rock>().rb.AddForce(dir * 10f, ForceMode.Impulse);
            currentTargetObject.GetComponent<Rock>().rockStates = RockStates.HitEnemy;
        }
        else if(currentTargetObject.tag =="Enemy")
        {
            characterData.TakeDamage(characterData, currentTargetObject.GetComponent<Character>());
        }
            
    }

}
