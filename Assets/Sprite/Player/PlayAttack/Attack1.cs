using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AttackState;

public class Attack1 : ISkill
{
    public override void Enter(Attack attack)
    {
        nowAttack= attack;
        nowAttack.timeLineManage.TimeLineChange(attack.attack1);
    }
    public override void Stay()
    {
        
    }
    public override void Exit()
    {
        
    }
}