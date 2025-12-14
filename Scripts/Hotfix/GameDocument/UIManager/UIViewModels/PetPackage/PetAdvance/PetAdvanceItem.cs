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
using ETHotfix.PetUtils;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class PetAdvanceItemData
    {
        public PetAdvanceResources PetResources;
        public List<List<int>> Conditon;
        public PetAdvanceItemData(string petId, List<List<int>> conditon)
        {
            PetResources = new PetAdvanceResources(petId);
            Conditon = conditon;
        }
        public PetAdvanceItemData(int ItemId, List<List<int>> conditon)
        {
            PetResources = new PetAdvanceResources(ItemId);
            Conditon = conditon;
        }
    }
    public partial class PetAdvanceItem : UIControllerBase, ILoopListItem<PetAdvanceItemData>, IHeedCallUI
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("pitchOn1")]
        public UnityEngine.GameObject pitchOn1;
        [UIFieldInit("pitchOn2")]
        public UnityEngine.GameObject pitchOn2;
        [UIFieldInit("lockItem")]
        public CImage lockItem;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("tipEffect")]
        public UnityEngine.GameObject tipEffect;
        [UIFieldInit("PetAdvanceItem")]
        public ButtonEx PetAdvanceItem_ButtonEx;
        [UIFieldInit("PetAdvanceItem")]
        public SimpleRaycast PetAdvanceItem_SimpleRaycast;
        [UIFieldInit("materialRedPoint")]
        public UnityEngine.GameObject materialRedPoint;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("reduceBtn")]
        public CImage reduceBtn_Image;
        [UIFieldInit("reduceBtn")]
        public ButtonEx reduceBtn_ButtonEx;
        [UIFieldInit("itemNum")]
        public GameClass.UI.LocalizationText itemNum_LocalizationText;
        [UIFieldInit("itemNum")]
        public UnityEngine.UI.Outline itemNum_Outline;
        [UIFieldInit("stateIcon")]
        public GameClass.UI.LocalizationImage stateIcon;
        [UIFieldInit("stateMask")]
        public CImage stateMask;

        int selectItemNum;

        PetViewManager manager;
        public System.Action<PetAdvanceResources> SelectAction;
        public System.Action<PetAdvanceResources> ReduceItemAction;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            PetAdvanceItem_ButtonEx.onClick.Add(OnClick);
            reduceBtn_ButtonEx.onClick.Add(OnReduce);
        }

        private void OnReduce()
        {
            ReduceItemAction?.Invoke(m_data.PetResources);
        }

        private void OnClick()
        {
            //if (selectItemNum <= 0)
            SelectAction?.Invoke(m_data.PetResources);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.TipAdvanceMatrialsPet, OnTipAdvanceMatrialsPet);
        }

        private void HideEffect()
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
            tipEffect.SetActive(false);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.TipAdvanceMatrialsPet, OnTipAdvanceMatrialsPet);
            HideEffect();

        }
        PetAdvanceItemData m_data;

        private void RefreshView()
        {
            bool isMaterialsPet = false;
            bool isAdvancePet = false;
            PetInfo pet = null;
            selectItemNum = 0;
            bool isCanNUse = false;
            if (!m_data.PetResources.IsPet)
            { //使用的进阶之魂物品
                CommItem.Show();
                CommPetItem.Hide();
                long num = GameDocument.Instance.BagManager.GetItemNumber(m_data.PetResources.ItemId);
                RewardView rewardView = new RewardView(RewardTypeEnum.RteItem, m_data.PetResources.ItemId, num);
                CommItem.SetData(rewardView);
                isMaterialsPet = manager.currentSetting.PetAdvance.AdvanceResourcesList.Contains(m_data.PetResources);

                pitchOn1.SetActive(false);
                pitchOn2.SetActive(false);
                itemNum_LocalizationText.gameObject.SetActive(true);
                RefreshItemSelectNum();
            }
            else
            {

                itemNum_LocalizationText.gameObject.SetActive(false);
                CommItem.Hide();
                CommPetItem.Show();
                isAdvancePet = m_data.PetResources.PetId == manager.currentSetting.PetAdvance.AdvancedPetId;
                isMaterialsPet = manager.currentSetting.PetAdvance.AdvanceResourcesList.Contains(m_data.PetResources);
                pitchOn1.SetActive(isAdvancePet);
                pitchOn2.SetActive(isMaterialsPet);
                reduceBtn_ButtonEx.gameObject.SetActive(false);
                pet = manager.FindPetInfoByIdx(m_data.PetResources.PetId);
                if (pet == null)//需要判空，宠物删除会报错
                    return;
                CommPetItem.SetPet(pet);
                isCanNUse = !pet.petProto.CanUse();
            }

            stateMask.gameObject.SetActive(isCanNUse);
            if (isCanNUse)
            {
                if (pet.petProto.PetLockStatus > 0)
                {
                    stateIcon.SetSprite(UISpriteLoader.UIBase2._cw_suodingzhong_mz);
                }
                else if (pet.petProto.PetChangeStatus > 0)
                {
                    stateIcon.SetSprite(UISpriteLoader.UIBase2._cw_mz_zhuanhuanzhong);
                }
            }
            if (manager.currentSetting.PetAdvance.IsInit)
            {
                comRedPoint.gameObject.SetActive(false);
                bool ifMaterial = manager.currentSetting.PetAdvance.IfMaterials(m_data.PetResources);
                if (isAdvancePet || isMaterialsPet || isCanNUse)
                {
                    lockItem.gameObject.SetActive(false);
                    materialRedPoint.SetActive(false);
                }
                else
                {
                    lockItem.gameObject.SetActive(!ifMaterial);
                    materialRedPoint.gameObject.SetActive(ifMaterial);
                }
            }
            else
            {
                lockItem.gameObject.SetActive(false);
                materialRedPoint.gameObject.SetActive(false);
                if (pet != null && (pet.Rarity >= GameDocument.Instance.GameConfig.petadvancerarity[0]
                    && pet.Rarity <= GameDocument.Instance.GameConfig.petadvancerarity[1]))
                {
                    comRedPoint.gameObject.SetActive(true);
                    comRedPoint.SetPoint(RedTreeNodeName.PETADVANCEDINS_LEAF, m_data.PetResources.PetId);
                }
                else
                {
                    comRedPoint.gameObject.SetActive(false);
                }
            }
        }

        private void RefreshItemSelectNum()
        {
            int number = 0;
            foreach (var item in manager.currentSetting.PetAdvance.AdvanceResourcesList)
            {
                if (item == m_data.PetResources)
                {
                    number++;
                }
            }
            var itemNumber = GameDocument.Instance.BagManager.GetItemNumber(m_data.PetResources.ItemId);
            reduceBtn_ButtonEx.gameObject.SetActive(number > 0);
            if (number > 0)
            {
                itemNum_LocalizationText.text = string.Format(ColorStringUtil.numberFormat1, number, itemNumber.ToKMString());
            }
            else
            {
                itemNum_LocalizationText.text = itemNumber.ToKMString();
            }
            selectItemNum = number;
        }

        public void SetData(PetAdvanceItemData data)
        {
            m_data = data;
            RefreshView();
            HideEffect();
        }


        private void OnTipAdvanceMatrialsPet(object obj)
        {
            if (obj is List<PetAdvanceResources> pets)
            {
                if (pets.Contains(m_data.PetResources))
                {
                    PlayEffectTip();
                }
            }

        }
        Coroutine coroutine;
        public void PlayEffectTip()
        {
            if (gameObject.activeInHierarchy)
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                coroutine = StartCoroutine(PlayeEffectIE());
            }
        }
        float effectTime = 0.3f;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetAdvancedItembyNightGirl, EnumHeedCallTypeFlag.PetAdvancedItembyNightGirlonTeam };

        public IPointerClickHandler InterableUI => PetAdvanceItem_ButtonEx;

        IEnumerator PlayeEffectIE()
        {
            tipEffect.SetActive(true);
            yield return new WaitForSeconds(effectTime);
            tipEffect.SetActive(false);
            coroutine = null;
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PetAdvancedItembyNightGirl)
            {
                if (m_data != null && m_data.PetResources.IsPet)
                {
                    PetInfo pet = manager.FindPetInfoByIdx(m_data.PetResources.PetId);
                    if (pet != null)
                    {
                        return pet.IsPrepare((int)TeamNumEnum.TneTeam1) == false && pitchOn1.activeSelf == false && pitchOn2.activeSelf == false && pet.Id == 3010;
                    }
                }
            }
            if (heedCallType == EnumHeedCallTypeFlag.PetAdvancedItembyNightGirlonTeam)
            {
                if (m_data != null && m_data.PetResources.IsPet)
                {
                    PetInfo pet = manager.FindPetInfoByIdx(m_data.PetResources.PetId);
                    if (pet != null)
                    {
                        return (pet.Id == 3010 && pet.IsPrepare((int)TeamNumEnum.TneTeam1));
                    }
                }
            }
            return false;
        }
    }
}