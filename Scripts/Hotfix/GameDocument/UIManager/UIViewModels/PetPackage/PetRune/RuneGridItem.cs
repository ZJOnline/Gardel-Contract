using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using System;
using ETHotfix.PetUtils;
using Excel;

namespace ETHotfix
{
    public class RuneGridData
    {
        /// <summary>
        /// 选中数量
        /// </summary>
        public int selectCount;
        public Rune rune;
        public RewardView rewardView;
        public PetRuneProperties runeCfg { get; private set; }
        public RuneGridData(Rune rune, RewardView reward)
        {
            if (rune != null)
            {
                runeCfg = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId);
            }
            this.rune = rune;
            this.rewardView = reward;
        }
    }
    public class RuneGridItem : UIControllerBase, ILoopListItem<RuneGridData>
    {
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon_Image;
        [UIFieldInit("Icon")]
        public ButtonEx Icon_ButtonEx;
        [UIFieldInit("petRuneItem")]
        public ETHotfix.PetRuneItem petRuneItem;
        [UIFieldInit("reduceBtn")]
        public UnityEngine.UI.Image reduceBtn_Image;
        [UIFieldInit("reduceBtn")]
        public ButtonEx reduceBtn_ButtonEx;
        [UIFieldInit("num")]
        public GameClass.UI.LocalizationText num_LocalizationText;
        [UIFieldInit("num")]
        public UnityEngine.UI.Outline num_Outline;
        [UIFieldInit("hideEffect")]
        public UnityEngine.GameObject hideEffect;
        [UIFieldInit("nullItem")]
        public UnityEngine.UI.Image nullItem;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;





        public Func<RuneGridData, bool> SelectRuneFunc;
        public Action<RuneGridData> CancleRuneActin;
        public RuneGridData data;
        public int Number
        {
            get => number;
            set
            {
                number = Mathf.Clamp(value, 0, maxNumber);
                reduceBtn_ButtonEx.gameObject.SetActive(number > 0);
                if (data != null && data.rewardView != null)
                {
                    if (number > 0)
                    {
                        num_LocalizationText.text = number.ToKMString() + "/" + maxNumber.ToKMString();
                    }
                    else
                    {
                        num_LocalizationText.text = maxNumber.ToKMString();
                    }
                }
                else
                {
                    num_LocalizationText.text = string.Empty;
                }
                data.selectCount = number;
            }
        }
        int number;
        int maxNumber;
        protected override void OnAwake()
        {
            Icon_ButtonEx.onClick.Add(OnClick);
            reduceBtn_ButtonEx.onClick.Add(OnReduce);
        }

        private void OnReduce()
        {
            Number--;
            CancleRuneActin?.Invoke(data);
        }

        private void OnClick()
        {
            if (SelectRuneFunc != null)
            {
                if (SelectRuneFunc.Invoke(data))
                    Number++;
            }
        }

        public void SetData(RuneGridData data)
        {
            hideEffect.SetActive(false);
            this.data = data;
            if (data == null)
            {
                Icon_ButtonEx.gameObject.SetActive(false);
                return;
            }
            Icon_ButtonEx.gameObject.SetActive(true);
            if (data.rune != null)
            {
                QualityItem.Hide();
                petRuneItem.Show();
                petRuneItem.SetData(data.rune);
                var petRuneInfo = GameDocument.Instance.RuneManager.PetRuneBaseFindId(data.rune.RuneBookId);
                maxNumber = 1;
            }
            else if (data.rewardView != null)
            {//符文经验                
                QualityItem.Show();
                petRuneItem.Hide();
                PetRarity petRarity = data.rewardView.Quality.GetRarityInfo();
                QualityItem.SetInfo(data.rewardView.Icon, petRarity);
                maxNumber = (int)data.rewardView.Num;
            }

            Number = data.selectCount;
        }
        public void HideEffect(List<RuneGridData> list)
        {
            if (data != null && list.Contains(data))
            {
                if (data.rewardView == null || (data.rewardView.Num <= data.selectCount))
                {
                    Icon_ButtonEx.gameObject.SetActive(false);
                }
                else
                {
                    if (data.rewardView != null)
                    {//刷新数量
                        maxNumber = (int)GameDocument.Instance.BagManager.GetItemNumber(data.rewardView.Id);
                        num_LocalizationText.text = maxNumber.ToString();
                        reduceBtn_ButtonEx.gameObject.SetActive(false);
                        data.selectCount = 0;
                    }
                }
                hideEffect.SetActive(true);
                data = null;
            }
        }
        protected override void OnHide()
        {
            hideEffect.SetActive(false);
        }
    }
}