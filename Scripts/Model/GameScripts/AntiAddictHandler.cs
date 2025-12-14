using GPPlatform;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class AntiAddictHandler : IAntiAddictHandler
{
    public event Func<Task<BindIdCardResult>> OnInputCardResult;
    public event Func<AntiBindIdCard.Output, Task<AntiBindIdCard.Output>> ShowBindCardAction;
    public event Func<Task> OnShowAntiAddictEffectBox;
    public event Func<Task> OnShowAntiAddictTourist;
    public event Func<int, string, Task> OnShowAntiAddictTips;
    public async Task ShowAntiAddictEffectBox()
    {
        await OnShowAntiAddictEffectBox.Invoke();
    }

    public async Task ShowAntiAddictTouristBox()
    {
        await OnShowAntiAddictTourist.Invoke();
    }

    public async Task ShowBindCardTip(AntiBindIdCard.Output result)
    {
        await ShowBindCardAction.Invoke(result);
    }

    public async Task<BindIdCardResult> StartBindIdCard()
    {

        BindIdCardResult ret = await OnInputCardResult.Invoke();

        return ret;
    }

    public async Task ShowAntiAddictTipst(int code, string tips)
    {
        await OnShowAntiAddictTips.Invoke(code, tips);
    }
}
