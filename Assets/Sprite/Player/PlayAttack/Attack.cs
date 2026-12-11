using UnityEngine;
using UnityEngine.InputSystem;
using AttackState;
using System;
using System.Collections.Generic;
using UnityEngine.Serialization;
using CollisionDetection;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(Character))]
public class Attack : MonoBehaviour
{
    private AttackFSM fsm;
    [Header("技能属性")]
    public Attributs physicalAttributs;
    public Attributs sinsAttributs;
    [Header("技能基础攻击力")]
    public float nowAttackDamage;
    [FormerlySerializedAs("AttackDamage1")]
    public float attackDamage1;
    public float attackDamage2;
    public float attackDamage3;
    [Header("组件")] 
    public DotManage dotManage;
    public Character character;
    public TimeLineManage timeLineManage;
    public PolygonCollider2D polygonCollider2D;
    [Header("TimeLineAsset")]
    public TimelineAsset attack1;
    public TimelineAsset attack2;
    private Dictionary<InputAction, Action<InputAction.CallbackContext>> action = new();
    private List<Character> characters = new(); // [FIX] 初始化列表，修复 NullReferenceException
    private StruckDetection<Character> struckDetection;
    private void Awake()
    {
        character = GetComponent<Character>();
        dotManage = GetComponent<DotManage>();
        timeLineManage = GetComponent<TimeLineManage>();
    }
    private void OnEnable()
    {
        struckDetection = new StruckDetection<Character>(character);
        fsm = new();
        var player=InputDetection.inputDetection.Player;
        Blnd(player.Attack1,AttackEnum.attack1);
        Blnd(player.Attack2,AttackEnum.attack2);
        Blnd (player.Attack3,AttackEnum.attack3);
    }
    private void OnDisable()
    {
        var player = InputDetection.inputDetection.Player;
        player.Attack1.started -= action[player.Attack1];
        player.Attack2.started -= action[player.Attack2];
        player.Attack3.started -= action[player.Attack3];  
        action.Clear();
    }

    public void Hit()
    {
        int count=struckDetection.StruckerList(characters,polygonCollider2D);
        DamageRequest req=new DamageRequest
        {
            soucre = character,
            damage = nowAttackDamage,
            physical = physicalAttributs,
            sins= sinsAttributs,
            isDot = false,
            crit = IsCritical()
        };
        for (int i = count - 1; i >= 0; i--)
        {
            if (characters[i] == null) continue;
            req.target = characters[i];
            characters[i].TakeDamage(req);
        }
    }

    public void DotApply(BuffTarget buffTarget, DotKind dotKind, int dotLevel)
    {
        int count=struckDetection.StruckerList(characters,polygonCollider2D);
        DotApplyShow dot = new();
        dot.dotKind = dotKind;
        dot.dotIndex = dotLevel;
        switch (buffTarget)
        {
            case BuffTarget.self :
                character.dotManage.Apply(dotKind,dotLevel);
                EventBus.Publish(dot);
                break;
            case BuffTarget.other:
                for (int i = count - 1; i >= 0; i--)
                {
                    if (characters[i] == null) continue;
                    characters[i].dotManage.Apply(dotKind,dotLevel);
                    dot.character=characters[i];
                    EventBus.Publish(dot); // [FIX] 原来发布 int，订阅 DotApplyShow 收不到
                } 
                break;
        }
    }
    private void Blnd(InputAction action,AttackEnum attack)
    {
        Action<InputAction.CallbackContext> callback = ctx => fsm.AttackChange(attack, this);
        this.action.Add(action, callback);
        action.started += callback;
    }
    public float IsCritical()
    {
        if (character == null||character.dotManage==null) return 1.0f;
        character.dotManage.breath.DotAchive(character);
        if (character.dotManage.breath.isBreath) return character.critMultiplier;
        return 1.0f;
    }

    public void PolygonCollider2DChange(PolygonCollider2D polygonCollider2D)
    {
        this.polygonCollider2D = polygonCollider2D;
    }
}
