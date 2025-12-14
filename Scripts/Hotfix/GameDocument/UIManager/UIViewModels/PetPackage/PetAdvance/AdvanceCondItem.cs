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
    public partial class AdvanceCondItem : UIControllerBase, IUIPool<List<int>>, IUIPoolIndex
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("add")]
        public CImage add;
        [UIFieldInit("raycast")]
        public ButtonEx raycast_ButtonEx;
        [UIFieldInit("raycast")]
        public SimpleRaycast raycast_SimpleRaycast;
        [UIFieldInit("addImage")]
        public CImage addImage_Image;
        [UIFieldInit("addImage")]
        public DG.Tweening.DOTweenAnimation addImage_DOTweenAnimation;
        [UIFieldInit("addImage")]
        public ETHotfix.AddImage addImage_AddImage;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;



        public PetAdvanceResources petAdvanceRes;
        public List<PetAdvanceResources> MeetConditonPets { get; private set; }
        PetViewManager manager;
        public System.Action<AdvanceCondItem> ChoesAction;
        List<int> m_condtion;
        public int Index;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            MeetConditonPets = new List<PetAdvanceResources>();
            raycast_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            ChoesAction?.Invoke(this);
        }

        private Boolean HasResoureces(string petId)
        {
            var res = manager.currentSetting.PetAdvance.AdvanceResourcesList.FirstOrDefault((s) => s.PetId == petId);
            return res != null;
        }

        public void SetPet(PetAdvanceResources petAdvanceRes, System.Action<AdvanceCondItem> choesAction)
        {
            ChoesAction = choesAction;
            MeetConditonPets.Clear();
            this.petAdvanceRes = petAdvanceRes;
            var hasPet = !petAdvanceRes.IsEmpty;
            //符合条件的宠物
            if (hasPet)
            {
                if (petAdvanceRes.IsPet)
                {
                    var currentPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petAdvanceRes.PetId);
                    if (currentPetInfo != null)
                    {
                        CommPetItem.SetPet(currentPetInfo);
                        CommPetItem.Show();
                        CommItem.Hide();
                    }
                }
                else
                {
                    CommPetItem.Hide();
                    CommItem.Show();
                    CommItem.SetData(new RewardView(RewardTypeEnum.RteItem, petAdvanceRes.ItemId, 1));
                }
            }
            else
            {
                CommPetItem.Show();
                CommItem.Hide();
                int type = m_condtion[0];
                int petBookId = 0;
                if (type == (int)RarityUpConditionType.FixedPetId)//id指定宠物
                {
                    petBookId = m_condtion[1];
                    int rarity = m_condtion[2];
                    CommPetItem.SetPreviewPet(manager.FindPetCfgByBookId(petBookId), rarity);
                    foreach (var it in manager.PetDataInfoDic)
                    {
                        if ((it.Key != manager.currentSetting.PetAdvance.AdvancedPetId) && (!HasResoureces(it.Key)))//排除已选材料
                        {
                            if (it.Value.Id == petBookId && it.Value.Rarity == rarity)
                            {
                                MeetConditonPets.Add(new PetAdvanceResources(it.Value.InsId));
                            }
                        }
                    }
                }
                else if (type == (int)RarityUpConditionType.FixedRarity)
                {
                    int rarity = m_condtion[1];
                    int petType = m_condtion[3];
                    //符合条件宠物
                    CommPetItem.SetUnknownPet(rarity, petType);
                    foreach (var it in manager.PetDataInfoDic)
                    {
                        if ((it.Key != manager.currentSetting.PetAdvance.AdvancedPetId) && (!HasResoureces(it.Key)))//排除已选材料
                        {
                            if (it.Value.Rarity == rarity && it.Value.PetType == petType)
                            {
                                MeetConditonPets.Add(new PetAdvanceResources(it.Value.InsId));
                            }
                        }
                    }
                    var soulId = GameDocument.Instance.PetAdvanceManager.GetBagAdvancedSoulId(rarity, petType);
                    if (soulId > 0)
                    {
                        MeetConditonPets.Add(new PetAdvanceResources(soulId));
                    }
                    else
                    {
                        soulId = GameDocument.Instance.PetAdvanceManager.GetBagAdvancedSoulId(rarity, 0);
                        if (soulId > 0)
                        {
                            MeetConditonPets.Add(new PetAdvanceResources(soulId));
                        }
                    }
                }
                if (MeetConditonPets.Count > 0)
                {
                    addImage_AddImage.Show();
                }
                else
                {
                    addImage_AddImage.Hide();
                }
            }
            add.gameObject.SetActive(!hasPet);
        }

        public void PoolSetData(List<int> data)
        {
            m_condtion = data;
        }

        public void SetIndex(int index)
        {
            Index = index;
        }
    }
}