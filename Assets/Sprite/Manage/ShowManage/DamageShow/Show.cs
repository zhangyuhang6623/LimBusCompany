using UnityEngine;
using ObjectPool;

public class Show : MonoBehaviour
{
    public DamageShow damagePopupPrefab;// 拖入刚刚做的预制体
    public DotShowPool dotApplyShowPrefab;
    public Transform popupParent;  // 飘字生成的父节点（防止Hierarchy乱掉）
    private Pool<DamageShow> DamagePopupPool { get; set; }
    private Pool<DotShowPool> DotPool { get; set; }

    private void Awake()
    {
        DamagePopupPool = new Pool<DamageShow>(damagePopupPrefab, popupParent, 60);
        DotPool=new Pool<DotShowPool>(dotApplyShowPrefab, popupParent, 60);
    }
    private void OnEnable()
    {
        EventBus.Subscribe<HurtDisplay>(HealthChange);
        EventBus.Subscribe<DotApplyShow>(ShowDot);
    }

    private void HealthChange(HurtDisplay health)
    {
        var item = DamagePopupPool.GetItem();
        item.Show(health);
    }

    private void ShowDot(DotApplyShow dot)
    {
        var item = DotPool.GetItem();
        item.Show(dot);
    }
}
