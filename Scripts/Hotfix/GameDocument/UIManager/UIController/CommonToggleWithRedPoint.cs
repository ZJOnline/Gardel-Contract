/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 14:43:31
* 文件名：CommonToggleWithRedPoint
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 带有红点的commonToggle
    /// </summary>
    public class CommonToggleWithRedPoint : UIControllerBase, IUIPool<CommToggleData>, IUIPool<string>
    {
        [UIFieldInit("toggle")]
        public UnityEngine.UI.Toggle toggle_Toggle;
        [UIFieldInit("toggle")]
        public ETHotfix.CommToggle toggle_CommToggle;
        [UIFieldInit("toggle")]
        public ToggleAudioPlayer toggle_ToggleAudioPlayer;
        [UIFieldInit("toggle")]
        public SimpleRaycast toggle_SimpleRaycast;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetRedPointName(string redPoint,ToggleGroup group,object parameter ,System.Action<object, bool> ChoesShop)
        {
            comRedPoint.gameObject.SetActive(!string.IsNullOrEmpty(redPoint));
            comRedPoint.SetPoint(redPoint);
            toggle_CommToggle.ChoesAction = ChoesShop;
            toggle_CommToggle.SetGroup(group);
            toggle_CommToggle.parameter = parameter;
        }
        internal void ChoesIt()
        {
            toggle_CommToggle.ChoesIt();
        }

        public void PoolSetData(CommToggleData data)
        {
            toggle_CommToggle.PoolSetData(data);
        }

        public void PoolSetData(string data)
        {
            toggle_CommToggle.SetName(data);
        }
    }
}