using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BarChang : MonoBehaviour
{
    public Image green;
    public Image read;
    private void Awake()
    {
        read.fillAmount=green.fillAmount;
    }
    private void Update()
    {
        if (read.fillAmount > green.fillAmount)
        {
            read.DOFillAmount(green.fillAmount,0.3f).SetEase(Ease.InOutQuad);
        }
        if(read.fillAmount < green.fillAmount)
        {
            read.fillAmount = green.fillAmount;
        }
    }
    public void OnBarChange(float precent)
    {
        green.fillAmount = precent;
    }
}
