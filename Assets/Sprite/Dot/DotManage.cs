using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DotManage : MonoBehaviour
{
    public Burns burns { get; private set; }
    public Bleed bleed { get; private set; }   
    public Rupture ruptur { get; private set; }
    public Tremor tremor { get; private set; }
    public Breath breath { get; private set; }
    private Dot[]dots;
    private void OnEnable()
    {
        burns = new Burns();
        bleed = new Bleed();
        ruptur = new Rupture();
        tremor= new Tremor();
        breath = new Breath();
        dots =new Dot[] {burns,bleed ,ruptur,tremor,breath};
    }
    private void OnDisable()
    {
        
    }

    private void Update()
    {
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i]?.Timer();
        }
    }

    public void Apply(DotKind kind,int stacks)
    {
        if(stacks <=0)return;
        switch (kind) // [FIX] 枚举成员统一小写，修复 CS0117
        {
            case DotKind.burns:   burns.DotApply(stacks); break;
            case DotKind.bleed:   bleed.DotApply(stacks); break;
            case DotKind.rupture: ruptur.DotApply(stacks);  break;
            case DotKind.tremor:  tremor.DotApply(stacks);  break;
            case DotKind.breath:  breath.DotApply(stacks);break;
        }
    }
}
