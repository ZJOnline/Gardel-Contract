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
    public partial class ResonancePetItem : UIControllerBase, IUIPool<ResonanceNeedPet>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem_CommPetItem;
        [UIFieldInit("CommPetItem")]
        public SimpleUIBehaviour CommPetItem_SimpleUIBehaviour;
        [UIFieldInit("Self")]
        public UnityEngine.UI.Image Self;
        [UIFieldInit("ResonancePetItem")]
        public ButtonEx ResonancePetItem_ButtonEx;
        [UIFieldInit("ResonancePetItem")]
        public SimpleRaycast ResonancePetItem_SimpleRaycast;


        ResonanceNeedPet data;
        PetViewManager manager;
        bool isSelf = false;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            ResonancePetItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            PetInfo petInfo = null;
            if (string.IsNullOrEmpty(data.InsId))
            {
                GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(data.PetId);
            }
            else if (data.IsMap)
            {
                petInfo = GameDocument.Instance.PetMapManager.FindPetMapByBookId(data.PetId);
                if (petInfo == null)
                {
                    Debug.LogError("共鸣羁绊中配置了个图鉴中没有的宠物");
                }
                else
                {
                    if (!isSelf)
                        GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(data.PetId);
                    //GameDocument.Instance.PetViewManager.SetShowMapViewInfo(data.PetId, PetInfoPageType.Resonance);
                }
            }
            else
            {
                if (!isSelf)
                {
                    petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(data.InsId);
                    GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(data.PetId);
                    //GameDocument.Instance.PetViewManager.ShowPetViewInfo(petInfo, PetInfoPageType.Resonance);
                }
            }
        }

        public void PoolSetData(ResonanceNeedPet data)
        {
            this.data = data;
            if (string.IsNullOrEmpty(data.InsId))
            {
                PetBaseProperties cfg = manager.FindPetCfgByBookId(data.PetId);
                CommPetItem_CommPetItem.SetPetConfig(cfg, 0, data.Rarrity);
                CommPetItem_CommPetItem.SetUIGray();
            }
            else
            {
                PetInfo petInfo = null;
                if (data.IsMap)
                {
                    petInfo = GameDocument.Instance.PetMapManager.PetMapDic[data.InsId];
                }
                else
                {
                    petInfo = manager.FindPetInfoByIdx(data.InsId);
                }
                if (petInfo != null)
                {
                    CommPetItem_CommPetItem.PoolSetData(petInfo);
                }
                CommPetItem_CommPetItem.Recovery();
            }

        }
        public void SetSelf(string petid)
        {
            isSelf = (petid == data.InsId);
            Self.gameObject.SetActive(isSelf);
        }
    }
}