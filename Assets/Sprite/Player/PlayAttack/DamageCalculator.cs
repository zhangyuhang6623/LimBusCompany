using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public static class DamageCalculator
{
    public static DamageReust Calculator(in DamageRequest req)
    {
        var r=new DamageReust();
        if (req.target == null) return r;                 // 无目标 → 0
        r.crit = req.crit <= 0f ? 1f : req.crit;          // 未填 crit 按 1
        r.factor = 1f;
        if (!req.isDot)
        {
            r.factor += req.target.AttributsFactor(req.physical) +
                req.target.AttributsFactor(req.sins);
        }    
        r.total = Mathf.Max(0f, req.damage * r.factor * r.crit);
        return r;
    }
}
