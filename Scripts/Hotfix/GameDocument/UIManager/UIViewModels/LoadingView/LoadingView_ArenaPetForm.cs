using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
using System.Collections;
using FightLogic_Hotfix.Scripts.Data;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class LoadingView_ArenaPetForm : UIControllerBase
    {
        [UISerializable]
        public bool IsSelf;

        [UIFieldInit("CellList")]
        public List<RectTransform> CellList;

        private List<CommPetItem> runtime_PetItems = new List<CommPetItem>();

        protected override void OnShow()
        {
            SetData(IsSelf ? GameDocument.Instance.FightManager.SelfPlayerInfo : GameDocument.Instance.FightManager.EnemyPlayerInfo);
        }

        private void SetData(C_BattlePlayerInfo playerInfo)
        {
            if (playerInfo == null) return;

            foreach (var petUI in runtime_PetItems)
            {
                petUI.gameObject.SetActive(false);
            }

            for (int i = 0; i < playerInfo.petList.Count; i++)
            {
                if (i >= CellList.Count) return;

                CommPetItem petItemUI = null;
                if (runtime_PetItems.Count - 1 < i)
                {
                    petItemUI = CreateChildController<CommPetItem>(CommPetItem.AssetList.CommPetItem, CellList[i]);
                    runtime_PetItems.Add(petItemUI);
                }
                else
                {
                    petItemUI = runtime_PetItems[i];
                }

                petItemUI.gameObject.SetActive(true);
                petItemUI.SetPet(playerInfo.petList[i]);
                petItemUI.gameObject.transform.SetParent(CellList[i]);

                var rect = petItemUI.gameObject.transform as RectTransform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.anchoredPosition3D = Vector3.zero;
                rect.offsetMax = Vector2.zero;
                rect.offsetMin = Vector2.zero;
                rect.localScale = Vector3.one;
            }
        }
    }
}
