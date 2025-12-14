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
    public class CDButtonControl : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("Text")]
        Text Text;
        [UIFieldInit("CDText")]
        Text CDText;
        [UIFieldInit("button")]
        public Button button;
        /// <summary>
        /// 要想显示从几倒计时，需要设置几+（比如显示3秒，则可以设置为3.9作为倒计时 不能超过4）
        /// </summary>
        [UISerializable]
        public float cdTime;
        [UISerializable]
        public bool enableRest = true;
        /// <summary>
        /// 检测频率时间
        /// </summary>
        [UISerializable]
        public float checkTime = 0.2f;
        private float lastCheckTime;
        public System.Func<float, string> action;
        public Action ClickAction;
        private float lastTime;
        bool isCdIng = false;
        public bool EnableCd = true;
        public void OnUpdate()
        {
            if (isCdIng)
            {
                if (Time.time - lastCheckTime >= checkTime)
                {
                    lastCheckTime = Time.time;
                    if (Time.time - lastTime >= cdTime)
                    {
                        isCdIng = false;
                        button.interactable = true;
                        Text.gameObject.SetActive(true);
                        CDText.gameObject.SetActive(false);
                        if (action != null)
                        {
                            CDText.text = action(0);
                        }
                        else
                        {
                            CDText.text = Text.text + "(0)";
                        }
                    }
                    else
                    {
                        Text.gameObject.SetActive(false);
                        CDText.gameObject.SetActive(true);
                        if (action != null)
                        {
                            CDText.text = action(GetTime());
                        }
                        else
                        {
                            CDText.text = Text.text + "(" + GetTime() + ")";
                        }
                    }
                }
            }
        }
        public int GetTime()
        {
            float time = cdTime - (Time.time - lastTime);
            int intTime = (int)(time);
            return Mathf.Max(0, intTime);
        }

        protected override void OnAwake()
        {
            button.onClick.Add(OnClick);
            Text.gameObject.SetActive(true);
            CDText.gameObject.SetActive(false);
        }

        public void StartCd()
        {
            if (!isCdIng)//开始计时
            {
                isCdIng = true;
                button.interactable = false;
                lastTime = Time.time;
                lastCheckTime = Time.time;
                if (action != null)
                {
                    CDText.text = action(cdTime);
                }
                else
                {
                    CDText.text = Text.text + "(" + Mathf.Max(0, cdTime) + ")";
                }
                ClickAction?.Invoke();
            }
        }

        private void OnClick()
        {
            if (!EnableCd)
            {
                ClickAction?.Invoke();
                return;
            }
            StartCd();

        }

        public void RestCD()
        {
            isCdIng = false;
            button.interactable = true;
            Text.gameObject.SetActive(true);
            CDText.gameObject.SetActive(false);
        }
        protected override void OnShow()
        {
            if (enableRest)
                RestCD();
        }
    }

}