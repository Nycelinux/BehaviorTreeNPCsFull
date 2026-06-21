using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadManager : MonoBehaviour
{
    public static SquadManager instance;  
    private SqaudBlackboard squad = new SqaudBlackboard();
    public bool IsInCombat => squad.isInCombat;

    public Transform SharedTarget => squad.sharedTarget;
    void Awake()
    {
        instance = this;
    }

    public void Register(Blackboard blackboard)
    {
        if (!squad.members.Contains(blackboard))
        {
            squad.members.Add(blackboard);

            if (squad.members.Count == 1)
            {
                blackboard.isLeader = true;

                Debug.Log(
                    blackboard.navAgent.name +
                    " assigned as LEADER"
                );
            }
        }
    }
    public void AssignRoles()
    {
        foreach (var member in squad.members)
        {
            if (member == null)
                continue;

            if (member.isLeader)
                member.role = squadRole.Tank;

            else if (member.health < 3)
                member.role = squadRole.Support;
            else if (member.fear > 7)
                member.role = squadRole.Scout;

            else
                member.role = squadRole.DPS;

            Debug.Log(
                member.navAgent.name +
                " assigned role = " +
                member.role
            );
        }
    }

    public void SetCombat(Transform target)
    {
        if (target == null) return;
        squad.sharedTarget = target;
        squad.isInCombat= true;
        AssignRoles();
        foreach (var member in squad.members)
        {
            if (member == null) continue;

            member.currentTarget = target;
            member.isAlerted = true;
        }
            
   
    }

    public void UpdateSquadVectors()
    {
        Vector3 avgPos = Vector3.zero;
        foreach (var member in squad.members)
            avgPos += member.navAgent.transform.position;
        avgPos /= squad.members.Count;
        foreach (var member in squad.members)
        {
            Vector3 dir = (member.navAgent.transform.position - avgPos).normalized;
            member.forward = dir;
            member.right = Vector3.Cross(Vector3.up, dir);
        }
    }

    public void RequestHelp(Blackboard requester, Transform enemy)
    {
        squad.sharedTarget = enemy;
        squad.isInCombat = true;

        foreach (var member in squad.members)
        {
            member.currentTarget = enemy;
            member.isAlerted = true;
        }
    }

    public Blackboard GetLowestHealthMember()
    {
        Blackboard lowest = null;
        float lowestHealth = float.MaxValue;
        foreach( var member in squad.members)
        {
            if (member == null)
                continue;
            if(member.health  < lowestHealth)
            {
                lowestHealth = member.health;
                lowest = member;
            }
        }
        return lowest;
    }

}
