/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/2 15:42:39
* 文件名：SimpleToggle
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
    /// 一个简单的toggle 
    /// </summary>
    public class SimpleToggle : UIControllerBase, IUIPool<CommToggleData>
    {
        [UIFieldInit("Label")]
        public GameClass.UI.LocalizationText Label;
        [UIFieldInit("toggle")]
        public UnityEngine.UI.Toggle toggle_Toggle;
        [UIFieldInit("toggle")]
        public SimpleRaycast toggle_SimpleRaycast;
        [UIFieldInit("toggle")]
        public ToggleAudioPlayer toggle_ToggleAudioPlayer;
        [UIFieldInit("Background")]
        public CImage Background;
        [UIFieldInit("Checkmark")]
        public CImage Checkmark;


        private ToggleGroup toggleGroup;
        [UISerializable]
        public bool needHideBackGround = false;
        public System.Action<object, bool> ChoesAction;
        public object parameter;
        public bool IsOn
        {
            get
            {
                return toggle_Toggle.isOn;
            }
        }
        protected override void OnAwake()
        {
            toggle_Toggle.onValueChanged.Add(OnValueChange);
        }
        public void ChoesIt()
        {

            if (toggleGroup != null)
            {
                toggleGroup.SetAllTogglesOff();
                toggle_Toggle.isOn = true;
            }
            else
            {
                toggleGroup = gameObject.transform.GetComponentInParent<ToggleGroup>();
                if (toggleGroup != null)
                {
                    toggleGroup.SetAllTogglesOff();
                }
                toggle_Toggle.isOn = true;
            }
            UpdateView();
        }

        public void NotChoesIt()
        {
            toggle_Toggle.isOn = false;
            UpdateView();
        }

        private void UpdateView()
        {
            if (needHideBackGround)
            {
                Background.gameObject.SetActive(!IsOn);
            }
            Checkmark.gameObject.SetActive(IsOn);
        }

        private void OnValueChange(bool obj)
        {
            if (gameObject.activeInHierarchy)
            {
                ChoesAction?.Invoke(parameter == null ? gameObject.transform.GetSiblingIndex() : parameter, obj);
                UpdateView();

            }
        }

        public void PoolSetData(CommToggleData data)
        {
            Label.text = data.Name;
            toggleGroup = data.ToggleGroup;
            parameter = data.parameter;
        }
    }
}