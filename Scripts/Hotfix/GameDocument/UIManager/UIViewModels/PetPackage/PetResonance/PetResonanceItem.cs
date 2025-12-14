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
    public partial class PetResonanceItem : UIControllerBase, IUIPool<PetResonanceInfoData>
    {
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("CurrentTip")]
        public UnityEngine.UI.Text CurrentTip;
        [UIFieldInit("NextTip")]
        public UnityEngine.UI.Text NextTip;
        [UIFieldInit("queryBtn")]
        public UnityEngine.UI.Image queryBtn_Image;
        [UIFieldInit("queryBtn")]
        public ButtonEx queryBtn_ButtonEx;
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
        [UIFieldInit("UnLockNode")]
        public UnityEngine.UI.LayoutElement UnLockNode_LayoutElement;
        [UIFieldInit("UnLockNode")]
        public UnityEngine.UI.HorizontalLayoutGroup UnLockNode_HorizontalLayoutGroup;
        [UIFieldInit("MaxLvlNode")]
        public UnityEngine.UI.LayoutElement MaxLvlNode;
        [UIFieldInit("CurrentTitle")]
        public GameClass.UI.LocalizationText CurrentTitle;
        [UIFieldInit("NextTitle")]
        public GameClass.UI.LocalizationText NextTitle;




        ResonanceManager resonanceManager;
        PetResonanceInfoData data;
        const int strlName = 878;
        protected override void OnAwake()
        {
            resonanceManager = ResonanceManager.Ins;
            queryBtn_ButtonEx.onClick.Add(OnClick);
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
            if (!data.IsUnLock)//未解锁
            {
                UnLockNode_HorizontalLayoutGroup.gameObject.SetActive(true);

                CurrentTip.gameObject.SetActive(false);
                CurrentTitle.gameObject.SetActive(false);

                NextTip.gameObject.SetActive(true);
                NextTip.text = GameDocument.Instance.StrLib[data.Cfg.tip];
                NextTitle.gameObject.SetActive(true);

                MaxLvlNode.gameObject.SetActive(false);

            }
            else
            {
                UnLockNode_HorizontalLayoutGroup.gameObject.SetActive(false);

                CurrentTitle.gameObject.SetActive(true);
                CurrentTip.gameObject.SetActive(true);
                CurrentTip.text = GameDocument.Instance.StrLib[data.Cfg.tip];

                var petResonanceLevel = resonanceManager.PetResonanceLevel[data.Cfg.groupid];
                int index = petResonanceLevel.IndexOf(data.Cfg);
                var maxCfg = petResonanceLevel[petResonanceLevel.Count - 1];
                if (maxCfg.id == data.Cfg.id)//最大级
                {
                    NextTip.gameObject.SetActive(false);
                    NextTitle.gameObject.SetActive(false);

                    MaxLvlNode.gameObject.SetActive(true);
                }
                else//正常情况
                {
                    var next = petResonanceLevel[index + 1];

                    NextTitle.gameObject.SetActive(true);
                    NextTip.gameObject.SetActive(true);
                    NextTip.text = GameDocument.Instance.StrLib[next.tip];

                    MaxLvlNode.gameObject.SetActive(false);
                }
            }
        }

    }
}