using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class PetGemLockProperty : UIControllerBase, IUIPool<PetGemConfig>
    {
        [UIFieldInit("UnLockText")]
        public GameClass.UI.LocalizationText UnLockText_LocalizationText;
        [UIFieldInit("UnLockText")]
        public UnityEngine.UI.ContentSizeFitter UnLockText_ContentSizeFitter;

        public void PoolSetData(PetGemConfig data)
        {
            var format = GameDocument.Instance.StrLib[653];
            var config = GameDocument.Instance.PetGemManager.FindPetGemNameIconByRarityGemType($"{data.rarity}{data.gemtype}");
            if (config != null)
            {
                UnLockText_LocalizationText.text = string.Format(format, GameDocument.Instance.StrLib[config.name]);
            }

        }

        public void SetData(string tips)
        {


        }
    }
}
