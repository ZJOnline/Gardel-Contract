using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using System;

namespace ETHotfix
{
    /// <summary>
    /// 符文显示
    /// </summary>
    public class PetRuneItem : UIControllerBase
    {
        [UIFieldInit("lvl")]
        public UnityEngine.UI.Text lvl_Text;
        [UIFieldInit("lvl")]
        public UnityEngine.UI.Outline lvl_Outline;
        [UIFieldInit("button")]
        public ButtonEx button_ButtonEx;
        [UIFieldInit("button")]
        public SimpleRaycast button_SimpleRaycast;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("BlessLvlItem")]
        public ETHotfix.BlessLvlItem BlessLvlItem;
        [UIFieldInit("PetHeadItem")]
        public ETHotfix.PetHeadItem PetHeadItem;

        [UISerializable]
        public bool IsShowPetHead = true;

        public bool IsShowEquiTag = true;
        public ETHotfix.Proto.Rune itemData;
        RewardView rewardView;
        public System.Action<ETHotfix.Proto.Rune> clickAction;
        protected override void OnAwake()
        {
            rewardView = new RewardView(Proto.RewardTypeEnum.RteRune, 0, 1);
            button_ButtonEx.onClick.Add(() =>
            {
                if (itemData != null)
                    clickAction?.Invoke(itemData);
            });
        }
        public void SetData(ETHotfix.Proto.Rune rune)
        {
            itemData = rune;
            lvl_Text.text = rune.GetRuneViewLvl().ToString();
            rewardView.Id = rune.RuneBookId;
            var config = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rewardView.Id);
            if (config != null)
            {
                rewardView.Icon = config.runeicon;
                rewardView.NameId = config.runename;
                rewardView.Quality = config.runerarity;
            }
            CommItem.SetInfo(rewardView);
            //equipText_Outline.gameObject.SetActive(false);
            //equipText_Outline.gameObject.SetActive((!string.IsNullOrEmpty(rune.RunePet)) && IsShowEquiTag);
            //equipText_Outline.effectColor = CommonTools.GetPetQualityColorStr(rewardView.Quality).ToColor();
            //equipIng.gameObject.SetActive((!string.IsNullOrEmpty(rune.RunePet)) && IsShowEquiTag);
            int blessLvl = rune.GetRuneBlessLvl();
            if (blessLvl > 0)
            {
                BlessLvlItem.Show();
                BlessLvlItem.SetLvl(blessLvl);
            }
            else
            {
                BlessLvlItem.Hide();
            }
            if (IsShowPetHead)
            {
                if (string.IsNullOrEmpty(rune.RunePet))
                {
                    PetHeadItem.Hide();
                }
                else
                {
                    PetHeadItem.Show();
                    PetHeadItem.SetPet(rune.RunePet);
                }
            }
            else {
                PetHeadItem.Hide();
            }
        }
    }
}