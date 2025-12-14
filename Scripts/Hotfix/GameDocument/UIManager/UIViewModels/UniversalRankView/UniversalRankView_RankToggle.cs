using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    public class UniversalRankView_RankToggle : UIControllerBase, IUIPool<RankInstance>
    {
        [UIFieldInit("NotChoesTitle")]
        public GameClass.UI.LocalizationText NotChoesTitle;
        [UIFieldInit("ChoesTitle")]
        public GameClass.UI.LocalizationText ChoesTitle;
        [UIFieldInit("ClickBtn")]
        public CImage ClickBtn_Image;
        [UIFieldInit("ClickBtn")]
        public ButtonEx ClickBtn_ButtonEx;

        public RankInstance DataContext { get; private set; }

        protected override void OnAwake()
        {
            EventManager.Regist(HotfixEventId.OnUniversalSelectRankInstanceChanged, UpdateSelectState);
            ClickBtn_ButtonEx.onClick.Add(OnClick);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.OnUniversalSelectRankInstanceChanged, UpdateSelectState);
        }

        private void OnClick()
        {
            EventManager.Dispatch(HotfixEventId.OnUniversalToggleClicked, DataContext);
        }

        private void UpdateSelectState(object selectRank_Obj)
        {
            ChoesTitle.gameObject.transform.parent.gameObject.SetActiveEx(DataContext == selectRank_Obj);
        }

        public void PoolSetData(RankInstance data)
        {
            DataContext = data;
            NotChoesTitle.text = DataContext.RankName;
            ChoesTitle.text = DataContext.RankName;
        }
    }
}
