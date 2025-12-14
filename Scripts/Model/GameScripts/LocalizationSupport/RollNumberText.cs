using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class RollNumberText : TextEx
{
    RollNumber rollNumber = new RollNumber();
    public System.Action<long> numberChange;
    Func<long, string> formatFunc;
    protected override void Awake()
    {
        rollNumber.numberChange = OnChangeNumber;
    }
    /// <summary>
    /// 是否播放滚动
    /// </summary>
    public bool IsPlayRoll
    {
        set
        {
            rollNumber.isPlayRoll = value;
        }
    }
    /// <summary>
    /// id 相同并且值不同才滚动，其他不滚动
    /// </summary>
    /// <param name="newValue"></param>
    /// <param name="insId">实例id</param>
    public RollNumberText SetNumber(long newValue, Func<long, string> formatFunc, string insId = null)
    {
        this.formatFunc = formatFunc;
        rollNumber.numberChange = OnChangeNumber;
        rollNumber.SetNumber(newValue, insId);
        return this;
    }

    protected override void OnDisable()
    {
        rollNumber.Rest();
        base.OnDisable();
    }
    private void OnChangeNumber(long value)
    {
        SetText(value);
    }
    public void SetText(long value)
    {
        if (numberChange == null)
        {
            if (formatFunc != null)
            {
                text = formatFunc(value);
            }
            else
            {
                text = value.ToString();
            }
        }
        else
        {
            numberChange?.Invoke(value);
        }
    }
    public void Rest()
    {
        rollNumber.Rest();
    }
}
public class RollNumber
{
    public float duration = 1f;
    private string insId;
    long lastValue = -1;
    long value = 0;

    Tweener to;
    public System.Action<long> numberChange;
    /// <summary>
    /// 是否播放滚动特效
    /// </summary>
    public bool isPlayRoll = true;
    /// <summary>
    /// insId 相同并且值不同才滚动，其他不滚动
    /// </summary>
    /// <param name="newValue"></param>
    /// <param name="insId">实例id</param>
    public void SetNumber(long newValue, string insId = null)
    {
        if ((insId == this.insId) && (lastValue >= 0) && isPlayRoll)
        {
            Rolling(newValue);
        }
        else
        {
            lastValue = newValue;
            numberChange?.Invoke(lastValue);
            to.Complete();
        }
        this.insId = insId;
    }
    private void Rolling(long newValue)
    {
        numberChange?.Invoke(lastValue);
        if (newValue == lastValue)
            return;
        value = lastValue;
        lastValue = newValue;
        if (to != null)
        {
            to.Complete();
            to.ChangeStartValue(value);
            to.ChangeEndValue(newValue);
            to.Restart();
        }
        else
        {
            to = DOTween.To(() => value, (number) => numberChange?.Invoke(number), newValue, duration).SetAutoKill(false).OnComplete(() =>
            {
                if (value < lastValue)
                {

                }
            });
        }
    }
    public void Rest()
    {
        lastValue = -1;
        if (to != null)
        {
            to.Kill();
            to = null;
        }
        numberChange = null;
    }
}