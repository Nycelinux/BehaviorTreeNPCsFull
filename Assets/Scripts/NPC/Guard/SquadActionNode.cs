using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SquadActionNode : Node
{
    private NPC_Guard guard;
    private float attackRange = 2.5f;
    private NavMeshAgent agent; 
    private float lastAttackTime;
    private float healTime;
    private float attackCooldown = 1f;
    private float healCooldown = 2f;
    public SquadActionNode(Blackboard blackboard, NPC_Guard guard, NavMeshAgent agent) : base(blackboard)
    {
        this.guard = guard;
        this.agent = agent;
    }

    public override NodeState Evaluate()
    {
        
        if (blackboard.currentTarget == null)
            return NodeState.FAILURE;
        Debug.Log(agent.name + "SquadActionNode");
        float distance = Vector3.Distance(agent.transform.position, blackboard.currentTarget.position);
        switch (blackboard.role)
        {
            case squadRole.DPS:
                return HandleAttack(distance);
                break;
            case squadRole.Support:
                return HandleSupport();
            case squadRole.Tank:
                return NodeState.RUNNING;
            default:
                return NodeState.FAILURE;
        }

    }

    private NodeState HandleAttack(float distance)
    {
        if (distance <= attackRange)
        {
            TryAttack();
        }
           
        return NodeState.RUNNING;
    }
   
    private void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown)
            return;
        lastAttackTime = Time.time;
        Attack();
    }
    private void Attack()
    {
        Debug.Log(agent.name + " greift an");

        Animator animator = agent.GetComponent<Animator>();
        if (animator != null)
            animator.SetTrigger("Attack");

        if (blackboard.currentTarget == null)
        {
            Debug.LogWarning("Kein Target");
            return;
        }

        Health hp = DamageUtil.GetHealth(
            blackboard.currentTarget.gameObject);

        if (hp == null)
        {
            Debug.LogWarning("Enemy hat keine Health");
            return;
        }

        if (hp.isDead)
        {
            Debug.LogWarning("Enemy bereits tot");
            return;
        }

        Debug.Log("Damage applied: " + guard.attackDamage +" -> " +hp.gameObject.name);

        hp.TakeDamage(guard.attackDamage);

        ThreatSystem.AddThreat(
            hp.transform.root,
            agent.transform.root,
            guard.attackDamage);
    }

    private NodeState HandleSupport()
    {
        Blackboard targetMember = SquadManager.instance.GetLowestHealthMember();
        if (targetMember == null)
            return NodeState.FAILURE;
        if (targetMember.health >= 80)
            return NodeState.SUCCESS;
        float distance = Vector3.Distance(agent.transform.position, targetMember.navAgent.transform.position);
        if(distance > 4f)
        {
            agent.SetDestination(targetMember.navAgent.transform.position);
            return NodeState.RUNNING;
        }
        

        Health hp = targetMember.navAgent.GetComponent<Health>();
        if(hp != null)
        {
            if (Time.time < healTime + healCooldown)
                return NodeState.RUNNING;
            healTime = Time.time;
            hp.Heal(1);
            Debug.Log(agent.name + " heilt " + targetMember.navAgent.name);
        }
        return NodeState.RUNNING;
    }

}