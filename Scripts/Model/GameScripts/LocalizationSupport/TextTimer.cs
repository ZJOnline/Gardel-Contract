using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextTimer : MonoBehaviour
{
    [SerializeField]
    Text timeTxt;

    int lastSec;
    TimeSpan m_remainTime;
    Func<TimeSpan, string> getTimeFormat;

    public void SetTime(TimeSpan remainTime, Func<TimeSpan, string> timeFormat)
    {
        m_remainTime = remainTime;
        getTimeFormat = timeFormat;
        var currentSec = (int)m_remainTime.TotalSeconds;
        timeTxt.text = getTimeFormat.Invoke(m_remainTime);
        lastSec = currentSec;
    }

    private void Update()
    {
        m_remainTime = m_remainTime.Add(-TimeSpan.FromSeconds(Time.deltaTime));
        var currentSec = (int)m_remainTime.TotalSeconds;
        currentSec = Mathf.Clamp(currentSec, 0, int.MaxValue);

        if (lastSec != currentSec)
        {
            timeTxt.text = getTimeFormat.Invoke(m_remainTime);
            lastSec = currentSec;
        }
    }
}
