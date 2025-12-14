using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_BadgeCombine : MistUnitHudItem
{
    public Image boxImage;
    public GameObject effect;
    public float effectDuration;

    private Action _endAction;
    public void Show(int rewardId, Action endAction)
    {
        StopAllCoroutines();
        _endAction = endAction;

        effect.SetActive(false);
        effect.SetActive(true);
        StartCoroutine(End());
    }

    private IEnumerator End()
    {
        yield return new WaitForSeconds(effectDuration);
        _endAction?.Invoke();
    }
}
