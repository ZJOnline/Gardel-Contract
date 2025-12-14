using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.UI;
using System.Linq;
using ETHotfix.PetUtils;
using System;

namespace ETHotfix
{
    /// <summary>
    /// 宠物item
    /// </summary>
    public class PetItem : UIControllerBase, ILoopListItem<PetCommonData>, IHeedCallUI
    {

        [UIFieldInit("PetItem")]
        public Button PetItem_ButtonEx;
        [UIFieldInit("debris")]
        public PitchOnItem debris_PitchOnBgCurrecy;
        [UIFieldInit("debrisSlider")]
        public Slider debrisSlider_Slider;
        [UIFieldInit("debrisSlider")]
        public DebrisLoadItem debrisSlider_DebrisLoadItem;
        [UIFieldInit("CommPetItem")]
        public CommPetItem commPetItem;
        [UIFieldInit("debrisNumber")]
        public Text debrisNumber;
        [UIFieldInit("lvlUpRedPoint")]
        public RedPoint lvlUpRedPoint;
        [UIFieldInit("lookTeamBtn")]
        public UnityEngine.UI.Image lookTeamBtn_Image;
        [UIFieldInit("lookTeamBtn")]
        public ButtonEx lookTeamBtn_ButtonEx;
        //[UIFieldInit("teamItem")]
        //public PetTeamItem teamItem;
        [UIFieldInit("petGemRedPoint")]
        public RedPoint petGemRedPoint;
        [UIFieldInit("PetRedPoint")]
        public RedPoint PetRedPoint;
        [UIFieldInit("LookRunePoint")]
        public RedPoint LookRunePoint;



        PetCommonData commonData;
        private string strLvl;

        private PetBagPage pageType;

        private string insId;
        private int petDebrisIdx;
        private PetViewManager manager;
        //bool isLookTeam = false;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            if (commPetItem == null)
            {
                Debug.Log("commPetItem is null");
            }
            else if (commPetItem.petLevel == null)
            {
                Debug.Log("commPetItem.petLevel is null");
            }
            else
            {
                strLvl = commPetItem.petLevel.text;
            }
            if (PetItem_ButtonEx == null)
            {
                Debug.Log("petItem_Button is null");
            }
            else
            {
                PetItem_ButtonEx.onClick.Add(() =>
                {
                    switch (pageType)
                    {
                        case PetBagPage.PetBag:
                            EnterPetInfoBtn();
                            break;
                        case PetBagPage.Debris:
                            DebrisCompound();
                            break;
                        case PetBagPage.Map:
                            EnterPetInfoBtn();
                            break;
                    }
                });
            }
            lookTeamBtn_ButtonEx.onClick.Add(OnLookTeam);
        }

        private void OnLookTeam()
        {
            PetInfo petInfo = commonData.GetPetInfo();
            GameDocument.Instance.UIManager.ShowUI<PetTeamsView>().SetInfo(petInfo);
            //isLookTeam = !isLookTeam;
            //teamItem.gameObject.SetActive(isLookTeam);
            //commPetItem.gameObject.SetActive(!isLookTeam);
        }

        protected override void OnHide()
        {
            //isLookTeam = false;
            //teamItem.Hide();
        }
        public void SetData(PetCommonData data)
        {
            //isLookTeam = false;
            commonData = data;
            commPetItem.SetBalck(false);
            commPetItem.RestRedPtState();
            insId = data.insId;
            //teamItem.Hide();
            //commPetItem.gameObject.SetActive(true);
            lookTeamBtn_ButtonEx.gameObject.SetActive(false);
            switch (data.BagPageType)
            {
                case PetBagPage.PetBag:
                    SetAllPet();
                    break;
                case PetBagPage.Debris:
                    SetDebris();
                    break;
                case PetBagPage.Leave:
                    break;
                case PetBagPage.Map:
                    SetMap();
                    break;
            }
        }

        public void SetAllPet()
        {
            pageType = PetBagPage.PetBag;
            debris_PitchOnBgCurrecy.Hide();
            debrisSlider_DebrisLoadItem.Hide();
            debrisNumber.gameObject.SetActive(false);

            PetInfo petInfo1 = commonData.GetPetInfo();
            if (petInfo1 != null)
            {
                commPetItem.SetPet(petInfo1);
            }
            else
            {
                Debug.LogError("SetAllpet=>>commonData.GetPetInfo() is null");
            }
            PetInfo petInfo = manager.FindPetInfoByIdx(insId);
            commPetItem.SetRedPoint(RedTreeNodeName.RUNE_LEAF, insId);
            lvlUpRedPoint.SetPoint(RedTreeNodeName.PETLVLUP_LEAF, insId);
            petGemRedPoint.SetPoint(RedTreeNodeName.PETVIEWPETGEM_LEAF, insId);
            PetRedPoint.SetPoint(RedTreeNodeName.PETINS, insId);
            LookRunePoint.SetPoint(RedTreeNodeName.LOOKRUNE_LEAF, RedNoticeManager.LookRunePetStr + insId);
            if (petInfo != null)
            {
                lookTeamBtn_ButtonEx.gameObject.SetActive(petInfo.petProto.IsInTeam());
                commPetItem.petName.text = petInfo.NameWithEvolveLvl;
                //teamItem.gameObject.SetActive(isLookTeam);
                //teamItem.SetPetInfo(petInfo);

            }
            else
            {
                Debug.LogError("SetAllpet=>>manager.FindPetInfoByIdx(insId) is null insId=>" + insId);
            }
        }
        public void SetDebris()
        {
            PetDebrisInfo petDebrisInfo = commonData.GetPetDebrisInfo();
            pageType = PetBagPage.Debris;
            debris_PitchOnBgCurrecy.Show();
            debrisSlider_DebrisLoadItem.Hide();//不需要进度条了，隐藏
            debrisNumber.gameObject.SetActive(true);
            commPetItem.SetPetDebrisIcon(petDebrisInfo);
            debrisSlider_Slider.value = (float)petDebrisInfo.petDebrisProto.Number / (float)petDebrisInfo.petDebrisConfig.amount;
            debrisNumber.text = petDebrisInfo.petDebrisConfig.amount.TargetColorByConCom(petDebrisInfo.petDebrisProto.Number);
            commPetItem.SetRedPoint(RedTreeNodeName.FRAGMENTLIST_LEAF, petDebrisInfo.petDebrisProto.Id);
            commPetItem.petName.text = GameDocument.Instance.StrLib[petDebrisInfo.petDebrisConfig.name].SetPetNameByQuality(petDebrisInfo.petDebrisConfig.debrisrarity);
            lvlUpRedPoint.SetPoint(string.Empty);
            petGemRedPoint.SetPoint(string.Empty);
            PetRedPoint.SetPoint(string.Empty);
            LookRunePoint.SetPoint(string.Empty);
        }
        public void SetMap()
        {
            pageType = PetBagPage.Map;
            if (!GameDocument.Instance.PetMapManager.CollectedPets.Contains(commonData.GetPetInfo().PetConfig.petid))
            {
                commPetItem.SetBalck(true);
            }
            debris_PitchOnBgCurrecy.Hide();
            debrisSlider_DebrisLoadItem.Hide();
            debrisNumber.gameObject.SetActive(false);
            commPetItem.SetPet(commonData.GetPetInfo());

            //commPetItem.petLevelStar.gameObject.SetActive(true);
            //commPetItem.SetPetConfig(commonData.GetPetInfo().PetConfig, 0, 0);
            //strLvl = commonData.GetPetInfo().PetConfig.maxlvl.ToString();
            //commPetItem.petLevel.text = CommonTools.GetLvlString(strLvl);

            commPetItem.petName.text = commonData.GetPetInfo().Name.AddEvolveLvString(commonData.GetPetInfo().EvolveLv).SetPetNameByQuality(commonData.GetPetInfo().Rarity);
            lvlUpRedPoint.SetPoint(string.Empty);
            petGemRedPoint.SetPoint(string.Empty);
            PetRedPoint.SetPoint(string.Empty);
            LookRunePoint.SetPoint(string.Empty);
        }
        private void EnterPetInfoBtn()
        {
            switch (pageType)
            {
                case PetBagPage.PetBag:
                    manager.ShowPetViewInfo(commonData.GetPetInfo());
                    break;
                case PetBagPage.Map:
                    manager.SetShowMapViewInfo(commonData.GetPetInfo().Id);
                    break;
            }
        }

        private void DebrisCompound()
        {
            if (manager.PetDebrisInfoDic.ContainsKey(commonData.insId))
            {
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.FRAGMENTLIST_LEAF, manager.PetDebrisInfoDic[commonData.insId].petDebrisProto.Id);
                GameDocument.Instance.UIManager.ShowUI<PetDebrisCompoundView>().PetIdx(insId);
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetFragmentIsEnough, EnumHeedCallTypeFlag.PetPackageMainUIFirstItem, EnumHeedCallTypeFlag.PetPackageMainUITreeItem };

        public IPointerClickHandler InterableUI => PetItem_ButtonEx;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PetFragmentIsEnough)
            {
                if (pageType == PetBagPage.Debris)
                {
                    PetDebrisInfo debrisInfo = GameDocument.Instance.PetViewManager.GetPetbrisInfo(insId);
                    if (debrisInfo != null)
                    {
                        return debrisInfo.petDebrisProto.Number >= debrisInfo.petDebrisConfig.amount;
                    }
                }
            }
            else if (heedCallType == EnumHeedCallTypeFlag.PetPackageMainUIFirstItem)
            {
                if (pageType == PetBagPage.PetBag)
                {
                    var hostUI = GameDocument.Instance.UIManager.GetUIViewModel<PetPackageMainUI>();
                    if (hostUI != null)
                        return hostUI.petItems.IndexOf(commonData) == 0;
                }
            }
            else if (heedCallType == EnumHeedCallTypeFlag.PetPackageMainUITreeItem)
            {
                if (pageType == PetBagPage.PetBag)
                {
                    return commonData.GetPetInfo().Id == 3015;
                }
            }

            return false;
        }
    }
}