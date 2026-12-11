using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AttackState;

public class Attack2 : ISkill
{
    public override void Enter(Attack attack)
    {
        nowAttack = attack;
        nowAttack.timeLineManage.TimeLineChange(attack.attack2);
    }
    public override void Stay()
    {
        
    }
    public override void Exit()
    {
        
    }
}
