using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass.UI;
using UnityEngine.UI;
using DG.Tweening;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using System;
using ETModel;

namespace ETHotfix
{
    public class PetPropertyItem : UIControllerBase,IUIPool<List<int>>,IUIPool<Vector2Int>
    {
        [UIFieldInit("icon")]
        Image icon;

        [UIFieldInit("addText")]
        LocalizationText addText;
        [UIFieldInit("reduceText")]
        LocalizationText reduceText;

        [UIFieldInit("number")]
        RollNumberText numberText;
        [UIFieldInit("name")]
        Text nameText;
        [UIFieldInit("btn")]
        ButtonEx btn;
        PetPropertyData info;

        public float changeNumber;
        PetViewManager manager;
        private string targetId;
        TextAnchor anchor = TextAnchor.MiddleLeft;
        Vector2 offset = new Vector2(-20,0);
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            btn.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            PetPropertyTipView.Pop(Input.mousePosition, anchor, offset, GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig((int)info.PropertyType).namedetails]);
        }

        public void InitInfo(int type, double number, string target = "")
        {
            PetPropertyData propertyData = new PetPropertyData((PetProperty)type, number);
            InitInfo(propertyData);
        }
        public void InitInfo(PetPropertyData data, string target = "")
        {
            numberText.IsPlayRoll = false;
            targetId = target;
            info = data;
            numberText.numberChange = OnNumberChange;
            nameText.text = PetTools.GetPropertyNameByType((int)info.PropertyType);
            numberText.IsPlayRoll = false;
            icon?.SetSprite(PropertyUtil.GetPropertyConfig((int)info.PropertyType).icon);
            RefreshView();
        }

        double lastValue = 0;

        private void ShowIntText()
        {
            if (changeNumber > 0)
            {
                addText.text = changeNumber.ToString();
            }
            else
            {
                reduceText.text = Mathf.Abs(changeNumber).ToString();
            }
        }

        private void ShowFlotText()
        {
            if (changeNumber > 0)
            {
                addText.text = string.Format("{0}", changeNumber.ToFloat2Str());
            }
            else
            {
                reduceText.text = string.Format("{0}", Mathf.Abs(changeNumber).ToFloat2Str());
            }
        }


        private void OnNumberChange(long obj)
        {
            switch ((PetProperty)info.PropertyType)
            {
                case PetProperty.Attack:
                case PetProperty.Defensive:
                case PetProperty.Health:
                    numberText.text = GetNumber(obj).ToKMString();
                    break;
                case PetProperty.CriticalRate:
                case PetProperty.CriticalDamage:
                case PetProperty.Accuracy:
                case PetProperty.Miss:
                    //if (info.PropertyType == PetProperty.CriticalRate)
                    //{
                    //    Debug.Log("   OnNumberChange  " + obj);
                    //}
                    numberText.text = string.Format("{0}%", GetPercent(obj).ToFloat2Str());
                    break;
            }
            numberText.text = info.GetNumberString();
        }
        /// <summary>
        /// 属性变化
        /// </summary>
        public void ModifyProperty(double newNumber)
        {
            lastValue = info.Number;
            info.Number = newNumber;
            numberText.IsPlayRoll = true;
            switch ((PetProperty)info.PropertyType)
            {
                case PetProperty.Attack:
                case PetProperty.Defensive:
                case PetProperty.Health:
                    changeNumber = (GetNumber(info.Number) - GetNumber(lastValue));
                    //numberText.text =GetNumber(info.Number).ToKMString();
                    break;
                case PetProperty.CriticalRate:
                case PetProperty.CriticalDamage:
                case PetProperty.Accuracy:
                case PetProperty.Miss:
                    changeNumber = (float)(GetPercent(info.Number) - GetPercent(lastValue));
                    //numberText.text = string.Format("{0}%", GetPercent(info.Number).ToDouble1Str());
                    break;
                case PetProperty.Speed:
                    numberText.text = string.Format("{0}", GetNumber(info.Number));
                    changeNumber = 0;
                    return;
                case PetProperty.Range:
                    numberText.text = string.Format("{0}", GameDocument.Instance.StrLib[(int)info.Number]);
                    changeNumber = 0;
                    return;
                    //case PetProperty.Target:
                    //    numberText.text = GameDocument.Instance.StrLib[(int)info.Number];
                    //    changeNumber = 0;
                    //    return;

            }
            ShowIntText();
            numberText.SetNumber((long)info.Number, (s) => s.ToKMString(), targetId);
            DoModifyEffect();
        }
        public void RefreshView()
        {
            switch ((PetProperty)info.PropertyType)
            {
                case PetProperty.Range:
                    numberText.text = string.Format("{0}", GameDocument.Instance.StrLib[(int)info.Number]);
                    return;
                    //case PetProperty.Target:
                    //    numberText.text = GameDocument.Instance.StrLib[(int)info.Number];
                    //    return;
            }
            numberText.SetNumber((long)info.Number, (s) => s.ToKMString(), targetId);
        }

        public void SetNumber(double number)
        {
            numberText.IsPlayRoll = false;
            info.Number = number;
            RefreshView();
        }
        public int GetNumber(double number)
        {
            return ((int)number).ToRealAttributeNumber();
        }
        /// <summary>
        /// 万分比转成了百分比（x%）
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public double GetPercent(double number)
        {
            return PetTools.GetPrecentValue(number);
        }
        List<float> upParameters = new List<float> { 50f, 0.5f, 0.1f, 0.5f, 0.2f };
        List<float> downParameters = new List<float> { -50f, 0.5f, 0.1f, 0.5f, 0.2f };
        /// <summary>
        /// 属性变化特效
        /// </summary>
        void DoModifyEffect()
        {
            if (addText == null || addText.gameObject.activeSelf)
            {
                //Debug.Log("DoLeveUpEffect==>>" + changeNumber);
                if (changeNumber > 0)
                {
                    //Debug.Log("+++");
                    FlyTextUtils.StartFly(addText.gameObject, addText.text, upParameters);
                }
                else if (changeNumber < 0)
                {
                    //Debug.Log("---");
                    FlyTextUtils.StartFly(reduceText.gameObject, reduceText.text, downParameters);
                }
            }
        }
        void StopEffect()
        {
            FlyTextUtils.Stop(addText.gameObject);
            FlyTextUtils.Stop(reduceText.gameObject);
        }
        void DisposEffect()
        {
            FlyTextUtils.Dispose(addText.gameObject);
            FlyTextUtils.Dispose(reduceText.gameObject);
        }

        protected override void OnHide()
        {
            StopEffect();
        }
        protected override void OnDispose()
        {
            base.OnDispose();
            DisposEffect();
        }

        public void PoolSetData(List<int> data)
        {
            InitInfo(data[0],data[1]);
        }

        public void PoolSetData(Vector2Int data)
        {
            InitInfo(data.x, data.y);
        }
    }
}