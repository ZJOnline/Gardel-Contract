using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class PetGemInscriptionLock : UIControllerBase, IUIPool<GameManager.InscriptionSlot>
    {
        [UIFieldInit("UnLockText")]
        public GameClass.UI.LocalizationText UnLockText_LocalizationText;
        [UIFieldInit("UnLockText")]
        public UnityEngine.UI.ContentSizeFitter UnLockText_ContentSizeFitter;

        public void PoolSetData(GameManager.InscriptionSlot data)
        {
            UnLockText_LocalizationText.text = data.Tips;
        }
    }
}
