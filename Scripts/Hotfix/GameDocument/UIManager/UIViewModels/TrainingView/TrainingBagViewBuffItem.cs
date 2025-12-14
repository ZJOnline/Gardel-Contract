using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 背包buff-废弃
    /// </summary>    
    public class TrainingBagViewBuffItem : UIControllerBase, ILoopListItem<TrainingBuffData>
    {
        [UIFieldInit("TotalUseText")]
        public UnityEngine.UI.Text TotalUseText;
        [UIFieldInit("AddPerText")]
        public UnityEngine.UI.Text AddPerText;
        [UIFieldInit("TitleTextEx")]
        public TextEx TitleTextEx;
        [UIFieldInit("PropImage")]
        public CImage PropImage;
        [UIFieldInit("PetType")]
        public CImage PetType;

        private TrainingBuffData data;
        protected override void OnShow()
        {
            
        }

        public void SetData(TrainingBuffData data)
        {
            this.data = data;

            var cfg = LogicConfigManager.Instance.TrainingBuffProperty_id[data.PropId];
            PropImage.SetSprite(cfg.icon);
            
            PetType.SetNotCornerPetType((int)data.BuffPetType);
            
            int useMax = cfg.max_limit;
            TotalUseText.text = data.UseCount + "/" + useMax;

            AddPerText.text = data.Value >= 0 ? "+" : "-" + data.Value;
            if (data.IsPer)
            {
                AddPerText.text += "%";
            }
        }
    }
}