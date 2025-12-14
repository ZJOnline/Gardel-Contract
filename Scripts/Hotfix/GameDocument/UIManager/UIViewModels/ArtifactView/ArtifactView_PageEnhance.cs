using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    public class ArtifactView_PageEnhance : UIControllerBase, IMapModeView
    {
        [UIFieldInit("Btn_Property")]
        public Button BtnCheckProperty;
        [UIFieldInit("EnhancePointItemList")]
        public List<ArtifactView_EnhancePoint> EnhancePointItemList;
        [UIFieldInit("Btn_Enhance")]
        public Button BtnEnhance;
        [UIFieldInit("EnhanceConsumeBar")]
        public ConsumeBar EnhanceConsumeBar;
        [UIFieldInit("Btn_Enhance_OneKey")]
        public Button BtnEnhanceOneKey;
        [UIFieldInit("EnhanceConsumeBarOneKey")]
        public ConsumeBar EnhanceConsumeBarOneKey;
        [UIFieldInit("propertyItem")]
        public ArtifactView_PropertyItem NextTalentProperty;
        [UIFieldInit("Btn_Check")]
        public Button BtnTalentCheck;
        [UIFieldInit("enhanceEffect")]
        public GameObject enhanceEffect;
        [UIFieldInit("enhanceEffect_oneKey")]
        public GameObject enhanceEffect_oneKey;
        [UIFieldInit("effectNode_getTalent")]
        public GameObject effectNode_getTalent;
        [UIFieldInit("NameTxt")]
        public Text NameTxt;
        [UIFieldInit("EnhanceLimitFlag")]
        public GameObject EnhanceLimitFlag;
        [UIFieldInit("TalentTitle")]
        public Text TalentTitle;
        [UIFieldInit("comRedPoint_enhance")]
        public RedPoint RP_Enhance;

        public ArtifactObject DataContext { get; private set; }

        bool CanOnekeyEnhance;

        protected override void OnAwake()
        {
            BtnEnhance.onClick.Add(OnClickEnhance);
            BtnCheckProperty.onClick.Add(OnClickPropertyCheck);
            BtnTalentCheck.onClick.Add(OnClickCheckTalent);
            BtnEnhanceOneKey.onClick.Add(OnClickOneKeyEnhance);
        }

        private void OnClickCheckTalent()
        {
            GameDocument.Instance.UIManager.ShowUI<ArtifactTalentIntroView>().SetData(DataContext);
        }

        private void OnClickPropertyCheck()
        {
            GameDocument.Instance.UIManager.ShowUI<ArtifactPropertyIntroView>().ShowEnhanceProperty();
        }

        public async void OnClickEnhance()
        {
            var cost = DataContext.GetEnhanceCost();
            if (ResUtil.TryUseResNotShowTip((int)cost.Type, cost.Id, cost.Num))
            {
                if (!DataContext.GetLastEnableLevelUpPoint(out ArtifactObject.EnhancePoint ep)) return;

                int lastEnhanceLevel = DataContext.EnhanceLevel;
                DataContext.GetNextTalent(out ArtifactObject.Talent nextTalent, out int index);
                if (await DataContext.BeginEnhance())
                {
                    AudioManager.PlaySound(36);

                    if (lastEnhanceLevel < DataContext.EnhanceLevel)//强化等级发生变化,播放升级特效
                    {
                        if (DataContext.GetTalentByIndex(index).IsActived)
                        {
                            if (nextTalent.IsActived) //天赋激活,播放天赋激活特效
                            {
                                effectNode_getTalent.SetActiveEx(false);
                                effectNode_getTalent.SetActiveEx(true);
                            }
                        }

                        var itemUI = GetItemUIByEpId(ep.Id);
                        if (itemUI == null) return;
                        enhanceEffect.SetActiveEx(false);
                        enhanceEffect.SetActiveEx(true);
                        await 2f;
                    }
                    SetData(DataContext);//刷新界面
                }
            }
        }

        private async void OnClickOneKeyEnhance()
        {
            if (!CanOnekeyEnhance)
            {
                OnClickEnhance();
                return;
            }

            if (await DataContext.BeginOneKeyEnhance())
            {
                enhanceEffect_oneKey.SetActiveEx(false);
                enhanceEffect_oneKey.SetActiveEx(true);
                await 2f;

                SetData(DataContext);//刷新界面
            }
        }

        public ArtifactView_EnhancePoint GetItemUIByEpId(int epId)
        {
            foreach (var itemUI in EnhancePointItemList)
            {
                if (itemUI.DataContext.Id == epId)
                    return itemUI;
            }

            return null;
        }

        public void SetData(ArtifactObject selectArtifact)
        {
            DataContext = selectArtifact;
            enhanceEffect.SetActiveEx(false);
            enhanceEffect_oneKey.SetActiveEx(false);
            effectNode_getTalent.SetActiveEx(false);

            UpdateCostUINode();
            UpdateEnhancePointUI();
            UpdateNextTalentUI();
            NameTxt.text = GameDocument.Instance.StrLib[selectArtifact.Conf.name] + $"{CommonTools.GetLvlString(DataContext.EnhanceLevel)}";
            RP_Enhance.SetPoint(RedTreeNodeName.ARTIFACTENHANCLE_LEAF, selectArtifact.Id.ToString());
        }

        private void UpdateNextTalentUI()
        {
            var leftproperty = DataContext.TalentProperty.Values.FirstOrDefault();
            if (!DataContext.GetNextTalent(out ArtifactObject.Talent talent, out int index))
            {
                NextTalentProperty.SetData(leftproperty);
                TalentTitle.text = GameDocument.Instance.StrLib[3621];
            }
            else
            {
                TalentTitle.text = GameDocument.Instance.StrLib[3518];
                var rightProperty = talent.Properties[0];

                if ((PetProperty)leftproperty.PropertyType == PetProperty.Null)
                    leftproperty.PropertyType = rightProperty.PropertyType;

                rightProperty.Add(leftproperty);

                NextTalentProperty.SetData(leftproperty, rightProperty);
            }
        }

        private void UpdateEnhancePointUI()
        {
            var dataList = DataContext.GetEnhancePointData().ToList();
            var uiList = EnhancePointItemList;

            for (int i = 0; i < dataList.Count; i++)
            {
                uiList[i].SetData(dataList[i], this);
            }
        }

        private void UpdateCostUINode()
        {
            if (DataContext.EnhanceLimited)
            {
                EnhanceLimitFlag.SetActiveEx(true);
                BtnEnhance.gameObject.SetActiveEx(false);
                BtnEnhanceOneKey.gameObject.SetActiveEx(false);
            }
            else
            {
                EnhanceLimitFlag.SetActiveEx(false);
                BtnEnhance.gameObject.SetActiveEx(true);
                BtnEnhanceOneKey.gameObject.SetActiveEx(true);

                RewardView cost = DataContext.GetEnhanceCost();
                if (cost == null)
                    EnhanceConsumeBar.gameObject.SetActiveEx(false);
                else
                {
                    EnhanceConsumeBar.gameObject.SetActiveEx(true);
                    EnhanceConsumeBar.SetRewardView(cost, true, true);
                }

                RewardView costOneKey = DataContext.GetEnhanceCostOneKey();
                if (costOneKey == null)
                {
                    CanOnekeyEnhance = false;
                    EnhanceConsumeBarOneKey.gameObject.SetActiveEx(false);
                }
                else
                {
                    CanOnekeyEnhance = costOneKey.IsCostEnough();

                    EnhanceConsumeBarOneKey.gameObject.SetActiveEx(true);
                    EnhanceConsumeBarOneKey.SetRewardView(costOneKey, true, true);
                }
            }

        }

        public void SetMap(bool isMap)
        {
            BtnCheckProperty.gameObject.SetActive(!isMap);
        }
    }
}
