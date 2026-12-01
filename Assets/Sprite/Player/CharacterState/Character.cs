using System;
using UnityEngine;
using UnityEngine.Events;

public class Character : MonoBehaviour
{
    [Header("生命属性")]
    public float maxHealth;
    public float nowHealth;
    public float chaosLine;
    private float healthChange;
    [Header("物理属性")]
    public float slashResistance;//斩击抗性
    public float strikeResistance;//打击抗性
    public float spikeResistance;//突刺抗性
    [Header("罪孽属性")]
    public float furyResistance;//暴怒抗性
    public float GluttonyResistance;//暴食抗性
    public float jealousyResistance;//嫉妒抗性
    public float lustResistance;//色欲抗性
    public float arroganceResistance;//傲慢抗性
    public float slothResistance;//怠惰抗性
    public float MelancholyResistance;//忧郁抗性
    [Header("混乱设置")]
    public float waitTime;
    public bool isChaos=false;
    private float nowChaosTime;
    private CharacterState characterState;
    private Chaos chaos;
    private Normal normal;
    [Header("暴击倍率")]
    public float critMultiplier=1.5f;
    [Header("事件设置")]
    public UnityEvent<Character> HealthChange;
    [Header("组件获取")]
    public DotManage dotManage;
    private DamangShow damageShow;
    private void Awake()
    {
        dotManage = GetComponent<DotManage>();
        nowHealth = maxHealth;
        healthChange = maxHealth;
        chaos=new Chaos();
        normal = new Normal();
        characterState = normal;
    }
    private void OnEnable()
    {
        damageShow = new DamangShow();
        HealthChange?.Invoke(this);
        nowChaosTime = waitTime;
    }
    private void OnDisable()
    {

    }

    private void Update()
    {
        HealthChange?.Invoke(this);
        characterState?.LogicUpdate();
        ChaosTime();
        if (dotManage != null)
        {
            dotManage.burns.DotAchive(this);
        }
    }
    public void TakeDamage(in DamageRequest req)
    {
        if (req.target!=this) return;
        if (nowHealth <= 0) return;
        var r=DamageCalculator.Calculator(req);
        if (nowHealth - r.total > 0)
        {
            nowHealth -= r.total;
        }
        else
        {
            nowHealth = 0;
        }
        EnterChoas();
        HealthChange?.Invoke(this);
        damageShow.date=r.total;
        damageShow.character=this;
        EventBus.Publish(damageShow);
    }
    public void EnterChoas()
    {
        if (nowHealth < chaosLine && !isChaos)
        {
            characterState?.Exit();
            characterState = chaos;
            characterState?.Enter(this);
        }
    }
    //混乱时间计时器
    public void ChaosTime()
    {
        if (isChaos) {
            nowChaosTime-=Time.deltaTime;
            if (nowChaosTime <= 0)
            {
                characterState?.Exit();
                characterState=normal;
                characterState?.Enter(this);
                nowChaosTime = waitTime;
                return;
            }
        }
    }
    //抗性计算函数
   public float AttributsFactor(Attributs attributs)
    {
        var num = attributs switch
        {
            Attributs.slash=> slashResistance,
            Attributs.strike=> strikeResistance,
            Attributs.spike=> spikeResistance,
            Attributs.fury=> furyResistance,
            Attributs.gluttony=> GluttonyResistance,
            Attributs.jealousy=> jealousyResistance,
            Attributs.lust=> lustResistance,
            Attributs.arrogance=> arroganceResistance,
            Attributs.sloth=> slothResistance,
            Attributs.melancholy=> MelancholyResistance,
            Attributs.normal=>1f,
            _ => 1f
        };
        if (isChaos) return 1;
        if (num >= 1)
        {
            return num - 1;
        }
        else { 
            return (num-1)/2;
        }
    }
}
