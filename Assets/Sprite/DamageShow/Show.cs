using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ObjectPool;

public class Show : MonoBehaviour
{
    public DamageShow damagePopupPrefab; // 拖入刚刚做的预制体
    public Transform popupParent;  // 飘字生成的父节点（防止Hierarchy乱掉）
    public Pool<DamageShow> DamagePopupPool { get; private set; }

    private void Awake()
    {
        DamagePopupPool = new Pool<DamageShow>(damagePopupPrefab, popupParent, 60);
    }
    private void OnEnable()
    {
        EventBus.Subscribe<DamangShow>(HealthChange);
    }
    public void HealthChange(DamangShow health)
    {
        var item = DamagePopupPool.GetItem();
        item.Show(health);
    }
}
