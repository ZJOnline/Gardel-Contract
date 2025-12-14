using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class CommonTipInfo
    {
        public float RemainHandleTime;
        public int OperatingBeforeStringResId;
        public int OperatingAfterStringResId;

        public Action<bool> action;

        public bool IsTimeout => RemainHandleTime <= 0;

        public bool IsHanded;

        public DateTime EndTime;

        public void UpdateTime()
        {
            RemainHandleTime = Mathf.Clamp(RemainHandleTime - Time.deltaTime, 0, RemainHandleTime);
        }
    }
}
