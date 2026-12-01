using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Burns : Dot
{
    public Burns()
    {
        maxDotLenel = 3;
        dotLevel = 2;
        dotDuration = 10;
        dotHurt = 10;
        dotTimeInterval = 1;
    } 
    public override void DotAchive(Character character)
    {
        if(character==null||dotLevel==0)return;
        if (dotTimeInterval <= 0)
        {
            var req = new DamageRequest
            {
                soucre = character,
                target = character,
                damage = dotHurt * dotLevel,
                physical = Attributs.normal,
                sins = Attributs.normal,
                isDot = true,
            };
            character.TakeDamage(req);
            dotTimeInterval = 1;
        }
    }

    public override void DotApply(int level)
    {
        dotLevel = Mathf.Min(maxDotLenel,dotLevel+level);
        dotDuration = 10;
    }
    public override void Timer()
    {
        dotTimeInterval-=Time.deltaTime;
        dotDuration -= Time.deltaTime;
        if(dotDuration <= 0)
        {
            dotDuration = 10;
            dotLevel=0;
        }
    }
}
