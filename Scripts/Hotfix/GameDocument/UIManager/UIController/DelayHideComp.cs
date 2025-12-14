using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// 延迟隐藏组件
    /// </summary>
    public partial class DelayHideComp : UIControllerBase, IUIUpdator
    {
        /// <summary>
        /// 延迟关闭时间
        /// </summary>
        float delayTimeHide;
        float startTime;
        public void StartDelay(float delayTimeHide)
        {
            this.delayTimeHide = delayTimeHide;
            startTime = Time.time;
            if (delayTimeHide <= 0)
            {
                Hide();
            }
            else
            {
                Show();
            }

        }
        protected override void OnHide()
        {
            startTime = 0;
        }
        public void OnUpdate()
        {
            if (startTime > 0)
            {
                if (Time.time - startTime >= delayTimeHide)//到达延迟时间关闭
                {
                    Hide();
                }
            }
        }
    }
}