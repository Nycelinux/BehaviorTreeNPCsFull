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
        Debug.Log(
    agent.name +
    " ACTION NODE"
);
        if (blackboard.currentTarget == null)
            return NodeState.FAILURE;

        Health targetHealth = DamageUtil.GetHealth(blackboard.currentTarget.gameObject);

        if (targetHealth == null || targetHealth.isDead)
        {
            Debug.LogWarning("INVALID TARGET FOR GUARD: " + blackboard.currentTarget.name);
            return NodeState.FAILURE;
        }
            

        float distance = Vector3.Distance(agent.transform.position, blackboard.currentTarget.position);

        switch (blackboard.role)
        {
            case squadRole.DPS:
                return HandleDPS();
            case squadRole.Support:
                return HandleSupport();
            case squadRole.Tank:
                return NodeState.RUNNING;
            default:
                return NodeState.FAILURE;
        }

        return NodeState.RUNNING;
    }

    private NodeState HandleAttack(float distance, Health targetHealth)
    {
        agent.SetDestination(blackboard.currentTarget.position);

        if (distance > attackRange)
            return NodeState.RUNNING;

        if (Time.time < lastAttackTime + attackCooldown)
            return NodeState.RUNNING;

        lastAttackTime = Time.time;

        Attack(targetHealth);

        return NodeState.RUNNING;
    }
    private void Attack(Health targetHealth)
    {
        if (blackboard.currentTarget == null)
            return;

        Health hp = DamageUtil.GetHealth(blackboard.currentTarget.gameObject);

        if (hp == null)
        {
            Debug.LogWarning("GUARD HIT FAIL - no health on: "
                + blackboard.currentTarget.name);
            return;
        }

        if (hp.isDead)
            return;

        Debug.Log($"{agent.name} HITS {hp.name} for {guard.attackDamage}");

        Animator anim = agent.GetComponent<Animator>();
        if (anim != null)
            anim.SetTrigger("Attack");

        hp.TakeDamage(guard.attackDamage);

        ThreatSystem.AddThreat(
            hp.transform.root,
            agent.transform.root,
            guard.attackDamage
        );
    }
    private NodeState HandleDPS()
    {
        if (blackboard.currentTarget == null)
            return NodeState.FAILURE;

        Health targetHealth = DamageUtil.GetHealth(blackboard.currentTarget.gameObject);
        if (targetHealth == null || targetHealth.isDead)
            return NodeState.FAILURE;

        float distance = Vector3.Distance(agent.transform.position, blackboard.currentTarget.position);

        if (distance > attackRange)
        {
            agent.SetDestination(blackboard.currentTarget.position);
            return NodeState.RUNNING;
        }

        agent.ResetPath(); // WICHTIG gegen Kreiseln

        if (Time.time < lastAttackTime + attackCooldown)
            return NodeState.RUNNING;

        lastAttackTime = Time.time;
        Attack(targetHealth);

        return NodeState.RUNNING;
    }
    private NodeState HandleSupport()
    {
        Blackboard targetMember = SquadManager.instance.GetLowestHealthMember();

        if (targetMember == null)
            return NodeState.FAILURE;

        Health hp = targetMember.navAgent.GetComponent<Health>();

        if (hp == null || hp.isDead)
            return NodeState.FAILURE;

        if (hp.currentHealth >= 80)
            return NodeState.SUCCESS;

        float distance = Vector3.Distance(agent.transform.position, targetMember.navAgent.transform.position);

        if (distance > 4f)
        {
            agent.SetDestination(targetMember.navAgent.transform.position);
            return NodeState.RUNNING;
        }

        if (Time.time < healTime + healCooldown)
            return NodeState.RUNNING;

        healTime = Time.time;

        hp.Heal(1);

        Debug.Log(agent.name + " heilt " + targetMember.navAgent.name);

        return NodeState.RUNNING;
    }   

}