using ETHotfix.GameManager;
using ETHotfix.PetUtils;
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
    /// 符文祝福
    /// </summary>
    [UIViewModel("RuneBlessLvlUpView", EnumUIType.Window)]
    public partial class RuneBlessLvlUpView : UIViewModelBase/*, IUIUpdator*/
    {
        RuneManager manager;
        List<RuneExPropertyData> runeExDatas = new List<RuneExPropertyData>();
        List<RuneBasePropertyData> baseRuneDatas = new List<RuneBasePropertyData>();
        /// <summary>
        /// 额外属性item字典 key为属性索引
        /// </summary>
        Dictionary<int, RuneBlessLvlPropertyItem> runeBlessLvlExPropertyItemDic = new Dictionary<int, RuneBlessLvlPropertyItem>();
        List<RuneBlessBaseUpItem> runeBasePropertyItems = new List<RuneBlessBaseUpItem>();
        Rune runeData;
        /// <summary>
        /// 属性变化特效时间
        /// </summary>
        float propertyChangeEffectTime = 0.5f;
        /// <summary>
        /// 总祝福评级升级动画时间
        /// </summary>
        float totalLvlUpTime = 0.8f;
        float eachProprtyLvlUpTime = 0.3f;//每个属性升级特效时间
        List<List<int>> blessconsume = null;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            blessBtn_ButtonEx.onClick.Add(OnBless);
            lockToggle_Toggle.onValueChanged.Add(OnLockToggle);
            copyBtn_ButtonEx.onClick.Add(OnCopy);
        }
        private void OnCopy()
        {
            GameDocument.Instance.ChatManager.SetCopy(1, runeData.GetRuneNameCopyStr(), manager.PetRuneBaseFindId(runeData.RuneBookId).runerarity.GetQualityColorStr(), runeData.ToRuneString());
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[922]);
        }

        private void OnLockToggle(bool arg0)
        {
            manager.PetRuneLock(runeData.Id, arg0 ? 1 : 0);
        }

        private void OnBless()
        {
            if (blessconsume != null)
            {
                if (ResUtil.TryUseResNotShowTips(blessconsume))
                {
                    if (runeData.GetRuneBlessLvl() > 0)
                    {
                        if (runeData.IsMaxBless())
                        {
                            TipsView.ShowTipsView(GameDocument.Instance.StrLib[8887]);
                        }
                        else
                        {
                            manager.PetRuneBless(runeData.Id);
                        }
                    }
                    else
                    {
                        manager.PetRuneBless(runeData.Id);
                    }
                }
            }
            else
            {
                Debug.LogError("未找到消耗");
            }
        }

        protected override void OnShow()
        {
            manager.BlessUpAction += Manager_BlessUpAction;
            manager.PetRuneLockChange += OnLockChange;
        }


        protected override void OnHide()
        {
            mask_SimpleRaycast.gameObject.SetActive(false);
            manager.BlessUpAction -= Manager_BlessUpAction;
            manager.PetRuneLockChange -= OnLockChange;
            RuneIntensifyView.CloseViewAction?.Invoke();
        }

        private void OnLockChange(int obj)
        {
            lockToggle_Toggle.isOn = obj == 1;
        }

        private async void Manager_BlessUpAction(Rune rune)
        {
            if (rune.Id == runeData.Id)
            {
                mask_SimpleRaycast.gameObject.SetActive(true);
                runeData = rune;
                SetRuneExDatas(rune);//额外属性变化
                int index = 0;
                foreach (var item in rune.RuneExProperty.Property)
                {
                    if (manager.RuneBlessUpData.BlessRating.TryGetValue(index, out int value))
                    {
                        await eachProprtyLvlUpTime;
                        Manager_ExBlessUpAction(index, value, runeExDatas[index]);
                    }
                    index++;
                }
                Manager_TotalBlessLvlUpAction(rune);
            }
        }

        private void RestAniamtion()
        {
            mask_SimpleRaycast.gameObject.SetActive(false);
            if (runeData != null && runeData.GetRuneBlessLvl() > 0)
            {
                BlessLvlItem.Show();
            }
            else
            {
                BlessLvlItem.Hide();
            }

            BlessLvlChangeEffect_Animation.gameObject.SetActive(false);
            mask_SimpleRaycast.gameObject.SetActive(false);
        }

        private async void Manager_TotalBlessLvlUpAction(Rune rune)
        {
            mask_SimpleRaycast.gameObject.SetActive(true);
            await propertyChangeEffectTime;
            if (manager.RuneBlessUpData.OldBlessLvl < rune.GetRuneBlessLvl())
            {
                BlessLvlChangeEffect_Animation.gameObject.SetActive(true);
                BlessLvlItem.SetLvl(rune.GetRuneBlessLvl());
                BlessLvlItem.Hide();
                RuneBlessLvlItem.SetLvl(rune.GetRuneBlessLvl());
                SetBaseProperties(rune);
                SimpleRuneItem.SetRuneData(rune);
                SetTotalBlessRating(rune);
                await totalLvlUpTime;
            }
            RestAniamtion();
        }

        private void Manager_ExBlessUpAction(int index, int rate, RuneExPropertyData data)
        {
            if (runeBlessLvlExPropertyItemDic.ContainsKey(index))
            {
                var item = runeBlessLvlExPropertyItemDic[index];
                item.PlayAnimation(rate, data);
            }
        }

        public void InitRuneInfo(Rune rune)
        {
            runeData = rune;
            lockToggle_Toggle.isOn = rune.RuneLockStatus == 1;
            RestAniamtion();
            SimpleRuneItem.SetRuneData(rune);
            SetTotalBlessRating(rune);


            var runeProperty = manager.PetRuneBaseFindId(rune.RuneBookId);
            if (runeProperty != null)
            {
                runeName.text = GameDocument.Instance.StrLib[runeProperty.runename].SetPetNameByQuality(runeProperty.runerarity);
                var cfg = GameDocument.Instance.RuneManager.GetPetRuneBlessPropertyCfg(runeProperty.runerarity);
                blessconsume = cfg.blessconsume;
                consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(blessconsume);
            }
            SetRuneLvl(rune);
            SetBaseProperties(rune);
            SetExProperty(rune);
            EquipPetItem_EquipPetItem.SetPetIdx(rune.RunePet);
        }

        public void SetRuneLvl(Rune rune)
        {
            intensifyLv_LocalizationText.text = rune.GetRuneLvlUpStr();
            lv.text = rune.GetRuneLvlStrWithMax();
        }
        private void SetBaseProperties(ETHotfix.Proto.Rune rune)
        {
            baseRuneDatas.Clear();
            runeBasePropertyItems.Clear();
            int baseAddtion = rune.GetBlessBasePermillageAddition();

            for (int i = 0; i < rune.RuneBaseProperty.Property.count; i++)
            {
                baseRuneDatas.Add(new RuneBasePropertyData(rune, i, baseAddtion));
            }
            basePropertys_UIControlPool.UpdateList<RuneBasePropertyData, RuneBlessBaseUpItem>(baseRuneDatas, (s) =>
            {
                runeBasePropertyItems.Add(s);
            });
        }

        private void SetRuneExDatas(ETHotfix.Proto.Rune rune)
        {
            runeExDatas.Clear();

            if (rune.RuneExProperty != null)
            {
                if (rune.RuneExProperty.Property.Count > 0)
                {
                    for (int i = 0; i < rune.RuneExProperty.Property.Count; i++)
                    {
                        runeExDatas.Add(new RuneExPropertyData(rune, i));
                    }
                }
            }
        }

        private void SetExProperty(ETHotfix.Proto.Rune rune)
        {
            SetRuneExDatas(rune);
            runeBlessLvlExPropertyItemDic.Clear();
            int index = 0;
            AdditionalAttributes_UIControlPool.UpdateList<RuneExPropertyData, RuneBlessLvlPropertyItem>(runeExDatas);
            AdditionalAttributes_UIControlPool.Forech<RuneBlessLvlPropertyItem>((s) =>
            {
                runeBlessLvlExPropertyItemDic.Add(index++, s);
            });
        }

        private void SetTotalBlessRating(Rune rune)
        {
            if (totalRating == null)
                return;
            string tip = rune.GetTotalBlessRatingTip();
            if (!string.IsNullOrEmpty(tip))
            {
                totalRating.text = tip;
                totalRating.gameObject.SetActive(true);
            }
            else
            {
                totalRating.gameObject.SetActive(false);
            }
        }

        public void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                manager.OnRuneBlessUp(new SC_PetRuneBless()
                {
                    NewRune = runeData,
                    PropertyRating = new Google.Protobuf.Collections.RepeatedField<int>() { 0, 0, 1, 0 }
                });
            }
        }
    }
}