using UnityEngine;
using UnityEngine.InputSystem;
using AttackState;
using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

public class Attack : MonoBehaviour
{
    public AttackFSM fsm;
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
    private Dictionary<InputAction, Action<InputAction.CallbackContext>> action = new();
    private void Awake()
    {
        character = GetComponent<Character>();
        dotManage = GetComponent<DotManage>();
    }
    private void OnEnable()
    {
        fsm = new();
        var player=InputDetection.inputDetection.Player;
        Blnd(player.Attack1,AttackEnum.attack1);
        Blnd(player.Attack2,AttackEnum.attack2);
        Blnd (player.Attack3,AttackEnum.attack3);
    }
    private void Blnd(InputAction action,AttackEnum attack)
    {
        Action<InputAction.CallbackContext> callback = ctx => fsm.AttackChange(attack, this);
        this.action.Add(action, callback);
        action.started += callback;
    }
    private void OnDisable()
    {
        var player = InputDetection.inputDetection.Player;
        player.Attack1.started -= action[player.Attack1];
        player.Attack2.started -= action[player.Attack2];
        player.Attack3.started -= action[player.Attack3];  
        action.Clear();
    }
  
    
    public float IsCritical()
    {
        if (character == null||character.dotManage==null) return 1.0f;
        character.dotManage.breath.DotAchive(character);
        if (character.dotManage.breath.isBreath) return character.critMultiplier;
        return 1.0f;
    }
}
