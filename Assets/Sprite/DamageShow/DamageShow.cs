using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
public interface IPoolable
{
    /// <summary>
    /// 启用时所执行函数
    /// </summary>
    void OnSpawn();
    /// <summary>
    /// 归还时执行函数
    /// </summary>
    void OnDespawn();
    /// <summary>
    /// 要注入的方法
    /// </summary>
    /// <param name="returnAction"></param>
    void SetReturnAction(Action returnAction);
}

public class DamageShow : MonoBehaviour, IPoolable
{
    public TextMeshPro text;
    private Action returnAction;
    private DG.Tweening.Sequence sep;
    public void Show(DamangShow health)
    {
        transform.position = health .character.transform.position+new Vector3 (
            UnityEngine.Random.Range(-1.3f, 1.3f),
            UnityEngine.Random.Range(-1.3f, 1.3f),0f);
        var baseScale = DamageScale(health);
        transform.localScale = Vector3.one * baseScale;
        text.text = health.date.ToString();
        sep = DOTween.Sequence();
        sep.Append(transform.DOScale(baseScale*1.15f,0.8f).SetEase(Ease.OutQuad));
        sep.Append(transform.DOScale(baseScale,0.2f).SetEase(Ease.OutQuad));
        sep.Insert(0.15f, transform.DOMoveY(transform.position.y + 1.5f, 0.9f).SetEase(Ease.OutCubic));
        sep.Insert(0.70f, text.DOFade(0f, 1.5f));
        sep.OnComplete(() => { sep = null; returnAction?.Invoke(); });
    }

    public void OnSpawn()
    {
        sep?.Kill();
        sep= null;
        transform.localScale = Vector3.one;
        text.alpha = 1.0f;
        transform.DOKill();
        text.DOKill();
    }

    public void OnDespawn()
    {
        sep?.Kill();
        sep = null;
        transform.DOKill();
        text.DOKill();
    }
    public void SetReturnAction(Action returnAction)
    {
        this.returnAction=returnAction;
    }
    private float DamageScale(DamangShow health)
    {
        float t = Mathf.InverseLerp(10, 1000, health.date); 
        t = Mathf.Pow(t, Mathf.Max(0.01f, 0.5f));                 
        return Mathf.Lerp(1, 2.2f, t);
    }
}
