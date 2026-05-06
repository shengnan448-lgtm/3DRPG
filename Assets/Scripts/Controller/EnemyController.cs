 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;
public enum EnemyStates {GUARD,PATROL,CHASE,DEAD }
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Character))]
public class EnemyController : MonoBehaviour,IEndGameObserver
{
    private Character characterData;
    protected NavMeshAgent agent;
    private Animator ani;
    private Collider coll;
    private EnemyStates enemyStates;
    public float sightRadius;
    protected GameObject attackGameObject;
    public bool isChase;
    public bool isWalk;
    public bool isFollow;
    public bool isDead; 
    [Header("停顿时间")]
    private float remainLookAtTime;
    public float lookTime;
    [Header("技能冷却时间")]
    private float lastAttackTime;
    [Header("巡视半径")]
    public float patrolRadius;
    private Vector3 guardPos;
    private Vector3 firstPos;
    private Quaternion firstRotation;
    [Header("是否是巡逻状态")]
    public bool isPatrol;
    private void Awake()
    { 
        agent = GetComponent<NavMeshAgent>();
        ani = GetComponent<Animator>();
        characterData = GetComponent<Character>();
        coll = GetComponent<Collider>();
        remainLookAtTime = lookTime;
        guardPos = transform.position;
        firstRotation = transform.rotation;
        firstPos = guardPos;
    }

    //private void OnEnable()
    //{
    //    GameManager.Instance.AddGameObserver(this);
    //}
    private void OnDisable()
    {
        GameManager.Instance.RemoveGameObserver(this);
        if(isDead)
        {
             GetComponent<LootItem>()?.SpawnLoot();
            QuestController.Instance.UpdateTaskProgress(this.name, 1);
        }
    }
    private void Start()
    {

        if (isPatrol)
        {
            enemyStates = EnemyStates.PATROL;
            GetRandomPosition();
        }
        else
        {
            enemyStates = EnemyStates.GUARD;
        }
        GameManager.Instance.AddGameObserver(this);
    }
    private void Update()
    {
        if (characterData.CurrentHealth <= 0)
            isDead =true;

        lastAttackTime -= Time.deltaTime;
        SwitchStates();
        SwitchAnimations();
    }

    private void SwitchAnimations()
    {
        ani.SetBool("Chase", isChase);
        ani.SetBool("Walk", isWalk);
        ani.SetBool("Follow", isFollow);
        ani.SetBool("Critical", characterData.isCritical);
        ani.SetBool("Death", isDead);
    }
    private void SwitchStates()
    {
        if (isDead)
            enemyStates = EnemyStates.DEAD;
         else if (IsFindPlayer())
        {
            enemyStates = EnemyStates.CHASE;
        }
        switch (enemyStates)
        {
            case EnemyStates.GUARD:
                GUARD();
                break;
            case EnemyStates.PATROL:
                PATROL();
                break;
            case EnemyStates.CHASE:
                CHASE();
                break;
            case EnemyStates.DEAD:
                DEAD();
                break;
            default:
                break;
        }
    }

    private void DEAD()
    {
        coll.enabled = false;
        agent.radius = 0;
        Destroy(gameObject, 2f);
    }

    private void GUARD()
    {
        var currentPos = firstPos;
        if(Vector3.Distance(transform.position,currentPos)>agent.stoppingDistance)
        {
            if(remainLookAtTime>0)
            {
                agent.destination = currentPos;
                remainLookAtTime -= Time.deltaTime;
            }
            else
                 remainLookAtTime = lookTime;
            isWalk = true;
            isChase = false;
        }
        else
        {
            isWalk = false;
            isChase = false;
            transform.rotation = Quaternion.Lerp(transform.rotation, firstRotation,0.01f);
        }
    }

    private void PATROL()
    {
        isChase = false;
        if(Vector3.Distance(transform.position,guardPos)<agent.stoppingDistance)//特殊情况，停顿
        {
            isWalk = false;
            if(remainLookAtTime>0)
            { 
                agent.destination = transform.position;
                remainLookAtTime -= Time.deltaTime;
            }
            else
            { 
                GetRandomPosition(); 
            }
        }
        else//先写一步
        {
            agent.isStopped = false;
            isWalk = true;
            agent.destination = guardPos; 
        }
    }

    private void CHASE()
    {
        isWalk = false;
        isChase = true;
        if (!IsFindPlayer())
        {
            //返回原有的状态  先原地停顿3秒 再返回原来状态
            isFollow = false;
            agent.isStopped = false;
            if(remainLookAtTime>0)
            {
                remainLookAtTime -= Time.deltaTime;
                agent.destination = transform.position;
            }else
                remainLookAtTime = lookTime;

            if(isPatrol)
            {
                enemyStates = EnemyStates.PATROL;
            }
            else
            {
                enemyStates = EnemyStates.GUARD;
            }
        }
        else
        {
            isFollow = true;
            agent.isStopped = false;
            if (Vector3.Distance(transform.position, attackGameObject.transform.position) < agent.stoppingDistance)
            {
                isFollow = false;
                agent.destination = transform.position;
            }else
                agent.destination = attackGameObject.transform.position;

            if(TargetAnimation())
            {
                isFollow = false;
                agent.isStopped = true;
                transform.LookAt(attackGameObject.transform);
                if(lastAttackTime<0)
                {
                    characterData.isCritical = Random.value < characterData.characterAttack_SO.criticalChance;
                    lastAttackTime = characterData.characterAttack_SO.coolDown;
                }
            }
        }
    }

    private bool TargetAnimation()
    {
        if(TargetInSkillRange())
        {
            ani.SetTrigger("SkillAttack"); 
            return true;
        }
        else if(TargetInAttackRange())
        {
            ani.SetTrigger("Attack");
            return true;
        }
        else
        {
            return false;
        }

    }
    private bool TargetInAttackRange()
    {
        if (Vector3.Distance(transform.position, attackGameObject.transform.position) < characterData.characterAttack_SO.attackRange)
        {
           
            return true;
        }
        else
            return false;
    }
    /// <summary>
    /// 石头人 、牛头怪
    /// </summary>
    /// <returns></returns>
    private bool TargetInSkillRange()
    {
        if (Vector3.Distance(transform.position, attackGameObject.transform.position) < characterData.characterAttack_SO.skillRange)
        {
           
            return true;
        }
        else
            return false;
    }
    private void GetRandomPosition()
    {
        remainLookAtTime = lookTime;
        float x = Random.Range(-patrolRadius,patrolRadius);
        float z = Random.Range(-patrolRadius, patrolRadius); 
        guardPos = new Vector3(x + transform.position.x, transform.position.y, transform.position.z + z);
    }
    private bool IsFindPlayer()
    {
        var cols = Physics.OverlapSphere(transform.position, sightRadius);
        foreach (var item in cols)
        {
            if(item.CompareTag("Player"))
            {
                attackGameObject = item.gameObject;
                return true;
            }
        }
            return false;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, sightRadius);
    }

    public void Hit()
    {
        if(attackGameObject!=null&&transform.IsFacingAttackTarget(attackGameObject.transform))
        {
            transform.LookAt(attackGameObject.transform);
            characterData.TakeDamage(characterData, attackGameObject.GetComponent<Character>());
        } 
    }

    public void EndNotify()
    { 
        isWalk = false;
        isChase = false;
        isFollow = false; 
        ani.SetTrigger("Win");
    }
}
