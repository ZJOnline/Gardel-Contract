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
    public partial class PetMaxResonanceItem : UIControllerBase, IUIPool<PetResonanceInfoData>
    {
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("CurrentTip")]
        public UnityEngine.UI.Text CurrentTip;
        [UIFieldInit("Pets")]
        public UnityEngine.UI.HorizontalLayoutGroup Pets_HorizontalLayoutGroup;
        [UIFieldInit("Pets")]
        public ETHotfix.UIControlPool Pets_UIControlPool;
        [UIFieldInit("Pets")]
        public UnityEngine.UI.Image Pets_Image;
        [UIFieldInit("Pets")]
        public UnityEngine.UI.LayoutElement Pets_LayoutElement;
        [UIFieldInit("Pets")]
        public UnityEngine.UI.ContentSizeFitter Pets_ContentSizeFitter;
        [UIFieldInit("MaxLvlNode")]
        public UnityEngine.UI.LayoutElement MaxLvlNode;





        ResonanceManager resonanceManager;
        PetResonanceInfoData data;
        const int strlName = 878;
        protected override void OnAwake()
        {
            resonanceManager = ResonanceManager.Ins;
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<ResonanceLevelListView>().SetInfo(data.Cfg, data.IsUnLock);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        const int startIndex = 1849;
        public void PoolSetData(PetResonanceInfoData data)
        {
            this.data = data;
            Pets_UIControlPool.UpdateList<ResonanceNeedPet, ResonancePetItem>(data.NeedPets, (s) => s.SetSelf(data.PetInfo.InsId));
            Name.text = string.Format(GameDocument.Instance.StrLib[strlName], GameDocument.Instance.StrLib[data.Index + startIndex - 1]);

            CurrentTip.gameObject.SetActive(true);
            CurrentTip.text = GameDocument.Instance.StrLib[data.Cfg.tip];

            var petResonanceLevel = resonanceManager.PetResonanceLevel[data.Cfg.groupid];
            int index = petResonanceLevel.IndexOf(data.Cfg);
            var maxCfg = petResonanceLevel[petResonanceLevel.Count - 1];
        }

    }
}