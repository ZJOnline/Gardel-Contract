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
    public partial class ChangeNumberItem : UIControllerBase
    {
        [UIFieldInit("number")]
        public UnityEngine.UI.Image number_Image;
        [UIFieldInit("number")]
        public UnityEngine.UI.InputField number_InputField;
        [UIFieldInit("btn_add")]
        public RepeatedButton btn_add_RepeatedButton;
        [UIFieldInit("btn_add")]
        public SimpleRaycast btn_add_SimpleRaycast;
        [UIFieldInit("btn_Subtraction")]
        public RepeatedButton btn_Subtraction_RepeatedButton;
        [UIFieldInit("btn_Subtraction")]
        public SimpleRaycast btn_Subtraction_SimpleRaycast;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;


        [UISerializable]
        public bool IsInput = true;
        private int maxCount = -1;
        private int minCount = 1;
        private int maxBuyOneTime = -1;
        public Func<int, string> NumberShowFunc;
        public Func<int, int> CheckNumberFunc;
        public System.Action MaxErrorTipAction;
        public System.Action OnceMaxErrorTipAction;
        private int count;
        protected override void OnAwake()
        {
            btn_add_RepeatedButton.onClick.Add(() =>
            {
                count++;
                if (maxBuyOneTime > 0 && count > maxBuyOneTime)
                {
                    count = maxBuyOneTime;
                    if (OnceMaxErrorTipAction != null)
                    {
                        OnceMaxErrorTipAction.Invoke();
                    }
                    else
                    {
                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1067], maxBuyOneTime));//已达单次最大上限
                    }
                }
                else if (maxCount >= 0 && count > maxCount)
                {
                    count = maxCount;
                    if (MaxErrorTipAction != null)
                    {
                        MaxErrorTipAction.Invoke();
                    }
                    else
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1069]);//已达最大上限
                    }
                }
                RefreshView();
            });
            btn_Subtraction_RepeatedButton.onClick.Add(() =>
            {
                if (count < minCount)
                {
                    return;
                }
                count--;
                RefreshView();
            });
            number_InputField.onValueChanged.Add(OnValueChangeed);
            number_InputField.interactable = IsInput;
        }

        private void OnValueChangeed(string obj)
        {
            if (IsInput)
            {
                int number = 0;
                if (int.TryParse(obj, out number))
                {
                    count = number;
                }
                else
                {
                    if (string.IsNullOrEmpty(obj))
                    {
                        count = 0;
                        return;
                    }
                }
                RefreshView();
            }
        }

        public void SetInfo(int max, int min = 0, int onceMax = -1, int startNumber = -1)
        {
            maxCount = max;
            minCount = min;
            maxBuyOneTime = onceMax;

            if (startNumber > 0)
            {
                count = startNumber;
            }
            else
            {
                count = min;
            }
            RefreshView();
        }
        private void RefreshView()
        {
            count = maxCount >= 0 ? Mathf.Min(maxCount, (maxBuyOneTime > 0 ? Mathf.Min(count, maxBuyOneTime) : count)) : (maxBuyOneTime > 0 ? Mathf.Min(count, maxBuyOneTime) : count);
            count = count >= minCount ? count : minCount;
            if (CheckNumberFunc != null)
            {
                count = CheckNumberFunc(count);
            }
            if (NumberShowFunc == null)
            {
                number_InputField.text = count.ToKMString();
            }
            else
            {
                number_InputField.text = NumberShowFunc.Invoke(count);
            }
        }
        public void SetColor(Color color)
        {
            Text.color = color;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
    }
}