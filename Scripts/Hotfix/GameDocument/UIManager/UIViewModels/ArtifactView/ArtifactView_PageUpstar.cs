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
using FightLogic_Hotfix.Scripts.Data;

namespace ETHotfix
{
    public class ArtifactView_PageUpstar : UIControllerBase, IMapModeView
    {
        [UIFieldInit("NameTxt")]
        public Text NameTxt;
        [UIFieldInit("StarLockedNode")]
        public GameObject StarLockedNode;
        [UIFieldInit("StarBar_Locked")]
        public ArtifactView_StarBar StarBar_Locked;
        [UIFieldInit("StarChangeNode")]
        public GameObject StarChangeNode;
        [UIFieldInit("StarNode_Left")]
        public ArtifactView_StarBar StarBar_Left;
        [UIFieldInit("StarNode_Right")]
        public ArtifactView_StarBar StarBar_Right;
        [UIFieldInit("PropertyTitle")]
        public Text PropertyTitleTxt;
        [UIFieldInit("OpBtnText")]
        public Text OpBtnText;
        [UIFieldInit("propertyItemList")]
        public List<ArtifactView_PropertyItem> PropertyUIList;
        [UIFieldInit("skillIcon")]
        public Image SkillIcon;
        [UIFieldInit("SkillName")]
        public Text SkillName;
        [UIFieldInit("skillDetail")]
        public Text SkillDetail;
        [UIFieldInit("consumeBar")]
        public ConsumeBar UpStarCostBar;
        [UIFieldInit("Btn_UpStar")]
        public Button BtnUpStar;
        [UIFieldInit("Btn_Property")]
        public Button BtnProperty;
        [UIFieldInit("Btn_Check")]
        public Button BtnSkillCheck;
        [UIFieldInit("StarLimitFlag")]
        public GameObject StarLimitFlag;
        [UIFieldInit("itemNameConsum")]
        public Text ConsumName;
        [UIFieldInit("CommItemConsum")]
        public CommItem CommItemConsum;
        [UIFieldInit("comRedPoint_star")]
        public RedPoint RP_Star;

        public ArtifactObject DataContext { get; private set; }

        protected override void OnAwake()
        {
            BtnUpStar.onClick.Add(OnClickUpStar);
            BtnProperty.onClick.Add(OnClickCheckProperty);
            BtnSkillCheck.onClick.Add(OnClickSkillCheck);
        }

        private void OnClickSkillCheck()
        {
            GameDocument.Instance.UIManager.ShowUI<ArtifactSkillIntroView>().SetData(DataContext);
        }

        private void OnClickCheckProperty()
        {
            GameDocument.Instance.UIManager.ShowUI<ArtifactPropertyIntroView>().ShowStarProperty();
        }

        private async void OnClickUpStar()
        {
            if (DataContext.StarLimited) return;

            BtnUpStar.interactable = false;

            var cost = ArtifactObject.GetStarUpCost(DataContext);
            if (ResUtil.TryUseResNotShowTip((int)cost.Type, cost.Id, cost.Num))
            {
                if (await DataContext.BeginStarLevel())
                {
                    GameDocument.Instance.UIManager.GetUIViewModel<ArtifactView>().ArtifactTotalView.PlayStarUpEffect();
                    SetData(DataContext);//刷新界面
                }
            }

            BtnUpStar.interactable = true;
        }

        public void SetData(ArtifactObject selectArtifact)
        {
            DataContext = selectArtifact;

            NameTxt.text = GameDocument.Instance.StrLib[DataContext.Conf.name];

            UpdateArtifactUIState();
            UpdatePropertyUINode();
            UpdateSkillUI();
            UpdateCostUI();

            RP_Star.SetPoint(RedTreeNodeName.ARTIFACTUPSTAR_LEAF, selectArtifact.Id.ToString());
        }

        private void UpdateCostUI()
        {
            var cost = ArtifactObject.GetStarUpCost(DataContext);
            if (cost == null)
            {
                UpStarCostBar.gameObject.SetActiveEx(false);
                CommItemConsum.gameObject.transform.parent.gameObject.SetActiveEx(false);
                BtnUpStar.gameObject.SetActiveEx(false);
                StarLimitFlag.SetActiveEx(true);
            }
            else
            {
                CommItemConsum.gameObject.transform.parent.gameObject.SetActiveEx(true);
                StarLimitFlag.SetActiveEx(false);
                BtnUpStar.gameObject.SetActiveEx(true);
                UpStarCostBar.gameObject.SetActiveEx(true);
                UpStarCostBar.SetRewardView(cost, true, true);

                CommItemConsum.SetData(new RewardView(cost.Type, cost.Id, 0));
                ConsumName.text = cost.Name.SetNameByQuality(cost.Quality);
            }
        }

        private void UpdateSkillUI()
        {
            SkillIcon.SetSprite(DataContext.SkillInfo.SkillConf.skillres);
            SkillName.text = $"{GameDocument.Instance.StrLib[DataContext.SkillInfo.SkillConf.name]} {CommonTools.GetLvlString(DataContext.SkillInfo.SkillLevel)}";
            SkillDetail.text = DataContext.SkillInfo.SkillDetail_Total;
        }

        private void UpdatePropertyUINode()
        {
            Dictionary<PetProperty, ArtifactProperty> propertieDict = new Dictionary<PetProperty, ArtifactProperty>();
            if (DataContext.IsLocked) //激活时只显示一星属性
            {
                ArtifactObject.GetStarLevelProperties(DataContext, 1, ref propertieDict);
                var properties = propertieDict.Values.ToList();
                for (int i = 0; i < PropertyUIList.Count; i++)
                {
                    var itemUI = PropertyUIList[i];
                    if (properties.Count - 1 >= i)
                    {
                        itemUI.gameObject.SetActiveEx(true);
                        itemUI.SetData(properties[i]);
                    }
                    else
                    {
                        itemUI.gameObject.SetActiveEx(false);
                    }
                }
            }
            else if (DataContext.StarLimited) //满星时只显示满星属性
            {
                var properties = DataContext.StarProperty.Values.ToList();
                for (int i = 0; i < PropertyUIList.Count; i++)
                {
                    var itemUI = PropertyUIList[i];
                    if (properties.Count - 1 >= i)
                    {
                        itemUI.gameObject.SetActiveEx(true);
                        itemUI.SetData(properties[i]);
                    }
                    else
                    {
                        itemUI.gameObject.SetActiveEx(false);
                    }
                }
            }
            else
            {
                var leftProperties = DataContext.StarProperty;
                ArtifactObject.GetStarLevelProperties(DataContext, DataContext.StarLevel + 1, ref propertieDict);

                var properties = leftProperties.Values.ToList();
                for (int i = 0; i < PropertyUIList.Count; i++)
                {
                    var itemUI = PropertyUIList[i];
                    if (properties.Count - 1 >= i)
                    {
                        itemUI.gameObject.SetActiveEx(true);
                        var leftProperty = properties[i];
                        propertieDict.TryGetValue((PetProperty)leftProperty.PropertyType, out ArtifactProperty rightProperty);
                        rightProperty = rightProperty.Add(leftProperty);
                        itemUI.SetData(leftProperty, rightProperty);
                    }
                    else
                    {
                        itemUI.gameObject.SetActiveEx(false);
                    }
                }
            }
        }

        private void UpdateArtifactUIState()
        {
            BtnProperty.gameObject.SetActiveEx(false);
            StarLockedNode.gameObject.SetActiveEx(false);
            StarChangeNode.gameObject.SetActiveEx(false);
            if (DataContext.IsLocked)
            {
                StarLockedNode.gameObject.SetActiveEx(true);
                StarBar_Locked.SetStar(0, DataContext.MaxStarLevel - 1);
                PropertyTitleTxt.text = GameDocument.Instance.StrLib[3519];
                OpBtnText.text = GameDocument.Instance.StrLib[3520];
            }
            else
            {
                BtnProperty.gameObject.SetActiveEx(!m_IsMap);
                if (DataContext.StarLimited)
                {
                    StarLockedNode.gameObject.SetActiveEx(true);
                    StarBar_Locked.SetStar(DataContext.MaxStarLevel - 1, DataContext.MaxStarLevel - 1);
                    PropertyTitleTxt.text = GameDocument.Instance.StrLib[3515];
                    OpBtnText.text = GameDocument.Instance.StrLib[1440];
                }
                else
                {
                    StarChangeNode.gameObject.SetActiveEx(true);
                    StarBar_Left.SetStar(DataContext.StarLevel, DataContext.StarLevel);
                    StarBar_Right.SetStar(DataContext.StarLevel + 1, DataContext.StarLevel + 1);
                    PropertyTitleTxt.text = GameDocument.Instance.StrLib[3515];
                    OpBtnText.text = GameDocument.Instance.StrLib[3510];
                }
            }
        }
        bool m_IsMap = false;
        public void SetMap(bool isMap)
        {
            BtnProperty.gameObject.SetActive(!isMap);
            m_IsMap = isMap;
        }
    }
}
