
using UnityEngine;

public class Breath : Dot
{
    public bool isBreath;
    public Breath()
    {
        dotLevel = 0;
        maxDotLenel = 4;
        dotDuration = 10;
        dotHurt = 0.2f;
        isBreath = false;
    }
    public override void DotAchive(Character character)
    {
        if (character == null || dotLevel == 0) { isBreath = false; return; }
        if (Random.value < dotLevel * dotHurt)
        {
            isBreath = true;
        }
        else
        {
            isBreath = false;
        }
    }

    public override void DotApply(int level)
    {
        dotLevel = Mathf.Min(maxDotLenel, dotLevel + level);
        dotDuration = 10;
    }

    public override void Timer()
    {
        dotDuration -= Time.deltaTime;
        if (dotDuration <= 0)
        {
            dotDuration = 10;
            dotLevel = 0;
        };
    }
}
