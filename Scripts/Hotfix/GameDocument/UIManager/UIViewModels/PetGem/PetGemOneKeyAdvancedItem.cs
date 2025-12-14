using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class PetGemOnekeyData
    {
        public List<PetGemInfo> PetGemInfos;
        public bool Selected;
    }
    public class PetGemOneKeyAdvancedItem : UIControllerBase, ILoopListItem<PetGemOnekeyData>
    {

        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("petGemItem")]
        public List<ETHotfix.PetGemItem> petGemItem;
        [UIFieldInit("targetPetGem")]
        public ETHotfix.PetGemItem targetPetGem_PetGemItem;
        [UIFieldInit("targetPetGem")]
        public UnityEngine.UI.LayoutElement targetPetGem_LayoutElement;
        [UIFieldInit("Tip")]
        public GameClass.UI.LocalizationTextEx Tip;

        public Action action;

        public Action<PetGemInfo> CurAction;

        private PetGemOnekeyData curData;
        public void SetData(PetGemOnekeyData data)
        {
            curData = data;
            if (data != null)
            {
                petGemItem[0].SetData(data.PetGemInfos[0]);
                petGemItem[1].SetData(data.PetGemInfos[1]);
                Toggle.isOn = data.Selected;
                var nextInfo = GameDocument.Instance.PetGemManager.FindPetGemConfigByRarityStarNext(data.PetGemInfos[0].Rarity, data.PetGemInfos[0].Star, data.PetGemInfos[0].GemType, data.PetGemInfos[0].Level);
                if (nextInfo != null)
                {
                    var temp = new PetGemInfo(new Gem() { Id = data.PetGemInfos[0].Id, GemConfigId = nextInfo.id });
                    temp.SetInscriptionSlots(data.PetGemInfos[0].InscriptionSlots);
                    targetPetGem_PetGemItem.SetData(temp);
                }
                var needLv = data.PetGemInfos[0].petGemConfig.advanceneedplayerlv;
                Toggle.gameObject.SetActive(GameDocument.Instance.PlayerManager.PlayerLv >= needLv);
                Tip.gameObject.SetActive(GameDocument.Instance.PlayerManager.PlayerLv < needLv);
                Tip.text = string.Format(GameDocument.Instance.StrLib[1379], needLv);
            }

        }

        protected override void OnAwake()
        {
            Toggle.onValueChanged.Add((it) =>
            {
                if (curData != null)
                {
                    curData.Selected = it;
                }
                action?.Invoke();
            });

            petGemItem[0].clickAction = (it) =>
            {
                CurAction?.Invoke(it);
            };
            petGemItem[1].clickAction = (it) =>
            {
                CurAction?.Invoke(it);
            };
            targetPetGem_PetGemItem.clickAction = (it) =>
            {
                CurAction?.Invoke(it);
            };

        }

        protected override void OnShow()
        {

        }
    }
}
