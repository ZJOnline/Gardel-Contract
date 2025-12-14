using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// buff列表界面-废弃
    /// </summary>
    public class TrainingBuffInfoViewItem : UIControllerBase, IUIPool<TrainingBuffPetType>
    {
        [UIFieldInit("BuffText")]
        public GameClass.UI.LocalizationText BuffText;
        [UIFieldInit("PetType")]
        public CImage PetType;

        private TrainingBuffPetType data;
        public void PoolSetData(TrainingBuffPetType data)
        {
            this.data = data;
            // var cfg = LogicConfigManager.Instance.BuffDisplayCfg_id[data.]
            // PetType.SetSprite();
            PetType.SetNotCornerPetType((int) data.BuffPetType);
            BuffText.text = data.GetAllPropertyText();

            // var cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(data); 

            // PetType.SetSprite();
        }
    }
}

