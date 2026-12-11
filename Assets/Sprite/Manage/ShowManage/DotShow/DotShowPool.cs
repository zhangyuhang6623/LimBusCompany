using System;
using TMPro;
using DG.Tweening;
using UnityEngine;

public class DotShowPool : MonoBehaviour,IPoolable
{
    public TextMeshPro text;
    private Action returnAction;
    private DG.Tweening.Sequence sep;

    public void Show(DotApplyShow show)
    {
        transform.position = show.character.transform.position;
        text.text=$"{show.dotKind.ToString()}+{show.dotIndex}";
        sep = DOTween.Sequence();
        sep.Insert(0.1f, transform.DOMoveY(transform.position.y + 1.5f, 0.8f).SetEase(Ease.OutCubic));
        sep.Insert(0.60f, text.DOFade(0f, 0.9f));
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
        this.returnAction = returnAction;
    }
}
