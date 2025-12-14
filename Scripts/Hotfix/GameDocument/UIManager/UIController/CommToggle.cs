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
using GameClass.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class CommToggleData
    {
        public string Name;
        public (string, string, string) Sprite;
        public ToggleGroup ToggleGroup;
        public object parameter;
    }
    public partial class CommToggle : UIControllerBase, IUIPool<CommToggleData>
    {
        [UIFieldInit("DisableTitleIcon")]
        private Image DisableTitleIcon;
        [UIFieldInit("ChoesTitleIcon")]
        private Image ChoesTitleIcon;
        [UIFieldInit("NotChoesTitleIcon")]
        private Image NotChoesTitleIcon;

        [UIFieldInit("DisableTitle")]
        private Text DisableTitle;
        [UIFieldInit("ChoesTitle")]
        private Text ChoesTitle;
        [UIFieldInit("NotChoesTitle")]
        private Text NotChoesTitle;
        [UIFieldInit("ToggleItem")]
        public Toggle ToggleItem;
        [UIFieldInit("Disable")]
        public Image Disable;
        [UIFieldInit("Choes")]
        private GameObject Choes;
        [UIFieldInit("NotChoes")]
        private GameObject NotChoes;
        [UIFieldInit("ToggleGroup")]
        private ToggleGroup toggleGroup;
        public System.Action<object, bool> ChoesAction;
        public Action<object> clickDisable;
        public Func<bool> EnableFunc;
        public object parameter;
        public bool IsOn
        {
            get
            {
                return ToggleItem.isOn;
            }
        }
        bool lastIsOn;
        ToggleAudioPlayer ToggleAudio;

        protected override void OnAwake()
        {
            ToggleItem.onValueChanged.Add(OnValueChange);
            ToggleAudio = gameObject.GetComponent<ToggleAudioPlayer>();
            if (Disable != null)
            {
                Disable.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnClickDisable);
            }
        }
        protected override void OnShow()
        {
            UpdateView();
        }
        private void OnClickDisable(BaseEventData obj)
        {
            clickDisable?.Invoke(parameter == null ? gameObject.transform.GetSiblingIndex() : parameter);
        }


        /// <summary>
        /// 通用接口即可以传名字也可以传图片
        /// </summary>
        /// <param name="name"></param>
        /// <param name="sprite"></param>
        /// <param name="parameter"></param>
        /// <param name="action"></param>
        /// <param name="group"></param>
        /// <param name="enableFunc"></param>
        public void SetInfo(string name, (string, string, string) sprite, object parameter, System.Action<object, bool> action, ToggleGroup group = null, Func<bool> enableFunc = null)
        {
            SetName(name);
            SetIcon(sprite);
            SetView(parameter, action, group, enableFunc);
        }
        /// <summary>
        /// 通过设置图片的方式设置toggle的信息
        /// </summary>
        /// <param name="sprite">toggle的名字（图片） (选中icon图标，取消icon图标，禁用icon图标) 没用禁用，传null</param>
        /// <param name="parameter"></param>
        /// <param name="action"></param>
        /// <param name="group"></param>
        /// <param name="enableFunc">设置toggle是否启动的回调</param>
        public void SetInfoByImage((string, string, string) sprite, object parameter, System.Action<object, bool> action, ToggleGroup group = null, Func<bool> enableFunc = null)
        {
            SetIcon(sprite);
            SetView(parameter, action, group, enableFunc);
        }
        /// <summary>
        /// 通过设置文本的方式设置toggle的信息
        /// </summary>
        /// <param name="name">toggle的名字（文字）</param>
        /// <param name="parameter"></param>
        /// <param name="action"></param>
        /// <param name="group"></param>
        /// <param name="enableFunc">设置toggle是否启动的回调</param>
        public void SetInfoByText(string name, object parameter, System.Action<object, bool> action, ToggleGroup group = null, Func<bool> enableFunc = null)
        {
            SetName(name);
            SetView(parameter, action, group, enableFunc);
        }




        private void OnValueChange(bool obj)
        {
            if (gameObject.activeInHierarchy)
            {
                if (toggleGroup != null)
                {
                    if (!toggleGroup.allowSwitchOff && lastIsOn == IsOn)
                    {
                        return;
                    }
                }
                ChoesAction?.Invoke(parameter == null ? gameObject.transform.GetSiblingIndex() : parameter, obj);
            }
            UpdateView();
        }

        private void SetIcon((string, string, string) sprite)
        {
            if (!string.IsNullOrEmpty(sprite.Item1))
            {
                if (ChoesTitleIcon is LocalizationImage)
                {
                    ((LocalizationImage)ChoesTitleIcon).SetSprite(sprite.Item1);
                }
                else
                {
                    ChoesTitleIcon.SetSprite(sprite.Item1);
                }
            }
            if (!string.IsNullOrEmpty(sprite.Item2))
            {
                if (NotChoesTitleIcon is LocalizationImage)
                {
                    ((LocalizationImage)NotChoesTitleIcon).SetSprite(sprite.Item2);
                }
                else
                {
                    NotChoesTitleIcon.SetSprite(sprite.Item2);
                }
            }
            if (!string.IsNullOrEmpty(sprite.Item3))
            {
                if (DisableTitleIcon is LocalizationImage)
                {
                    ((LocalizationImage)DisableTitleIcon).SetSprite(sprite.Item3);
                }
                else
                {
                    DisableTitleIcon.SetSprite(sprite.Item3);
                }
            }
        }

        public void SetName(string name)
        {
            DisableTitle.text = name;
            ChoesTitle.text = name;
            NotChoesTitle.text = name;
        }
        private void SetView(object parameter, System.Action<object, bool> action, ToggleGroup group = null, Func<bool> enableFunc = null)
        {
            toggleGroup = group;
            ChoesAction = action;
            EnableFunc = enableFunc;
            this.parameter = parameter;
            ToggleItem.isOn = false;


            if (group != null)
            {
                ToggleItem.group = group;
            }
            else//如果group没有默认为父物体
            {
                group = gameObject.transform.parent.GetComponent<ToggleGroup>();
                if (group != null)
                {
                    ToggleItem.group = group;
                }
            }
            UpdateView();
        }
        public void UpdateView()
        {
            bool enable = true;
            if (EnableFunc != null)
            {
                enable = EnableFunc.Invoke();
            }
            if (Disable != null)
                Disable.gameObject.SetActive(!enable);
            ToggleItem.interactable = enable;

            Choes.SetActive(IsOn);
            lastIsOn = IsOn;
            NotChoes.SetActive((!IsOn) && enable);
        }
        public void SetEnable(Func<bool> enableFunc)
        {
            EnableFunc = enableFunc;
            UpdateView();
        }
        public void ChoesIt(bool isCallBack = false)
        {
            if (ToggleAudio != null)
            {
                ToggleAudio.disableAudio = true;
            }

            if (toggleGroup != null)
            {
                toggleGroup.SetAllTogglesOff();
                ToggleItem.isOn = true;
            }
            else
            {
                toggleGroup = gameObject.transform.GetComponentInParent<ToggleGroup>();
                if (toggleGroup != null)
                {
                    toggleGroup.SetAllTogglesOff();
                }
                ToggleItem.isOn = true;
            }
            if (isCallBack)
                ChoesAction?.Invoke(parameter == null ? gameObject.transform.GetSiblingIndex() : parameter, true);
        }
        public void NotChoesIt()
        {
            ToggleItem.isOn = false;
        }

        public void PoolSetData(CommToggleData data)
        {
            SetIcon(data.Sprite);
            SetName(data.Name);
            SetView(data.parameter, null, data.ToggleGroup, null);
        }
        public void SetGroup(ToggleGroup group)
        {
            toggleGroup = group;
            ToggleItem.group = group;

        }
    }
}