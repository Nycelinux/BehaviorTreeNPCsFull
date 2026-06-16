using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadRoleDecisionNode : Node
{
    public SquadRoleDecisionNode(Blackboard blackboard) : base(blackboard)
    {
    }

    public override NodeState Evaluate()
    {
        if(blackboard == null)
            return NodeState.FAILURE;
        float health = blackboard.health;
        float fear = blackboard.fear;

        if (blackboard.isLeader)
            blackboard.role = squadRole.Tank;
        else if (health < 50)
            blackboard.role = squadRole.Support;
        else
            blackboard.role = squadRole.DPS;

        /*
         squad.members[0].role= squadRole.Tank;
         squad.members[1].role= squadRole.Support;
         squad.members[2].role= squadRole.DPS;

         */

        return NodeState.SUCCESS;
    }
}
