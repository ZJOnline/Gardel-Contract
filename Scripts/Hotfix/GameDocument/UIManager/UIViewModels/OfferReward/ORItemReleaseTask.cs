using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ORItemReleaseTask : UIControllerBase, ILoopListItem<RewardView>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("TextConsume")]
        public GameClass.UI.LocalizationTextEx TextConsume;
        [UIFieldInit("RewardContent")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardContent_HorizontalLayoutGroup;
        [UIFieldInit("RewardContent")]
        public ETHotfix.UIControlPool RewardContent_UIControlPool;
        [UIFieldInit("ButtonRelease")]
        public CImage ButtonRelease_Image;
        [UIFieldInit("ButtonRelease")]
        public ButtonEx ButtonRelease_ButtonEx;

        RewardView data;

        protected override void OnAwake()
        {
            ButtonRelease_ButtonEx.onClick.Add(OnClickRelease);
        }

        protected override void OnShow()
        {
        }

        public void SetData(RewardView _data)
        {
            data = _data;
            CommItem.SetData(data);
            TextName.text = data.Name.SetNameByQuality(data.Quality);
            OfferReward cfg = GameDocument.Instance.ExcelLoader.GetExcelData<OfferReward>()["id"][data.Quality];
            TextConsume.text = GameDocument.Instance.BagManager.GetItemNumber(cfg.consume[1]) + "/" + cfg.consume[2];
            List<RewardView> rvlist = new List<RewardView>();
            for (int i = 0; i < cfg.reward.Count; i++)
            {
                rvlist.Add(new RewardView(cfg.reward[i]));
            }
            RewardContent_UIControlPool.UpdateList<RewardView, CommItem>(rvlist);
        }

        private async void OnClickRelease()
        {
            var selfnum = GameDocument.Instance.BagManager.GetItemNumber(data.Id);
            if(selfnum <= 0)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[4118], data.Name));
                return;
            }
            var reqeust = await GameDocument.Instance.OfferRewardManager.Send_CS_OfferRewardPrepare(data.Quality);
            if(reqeust != null)
            {
                GameDocument.Instance.UIManager.ShowUI<OfferRewardReleaseView>().Init(reqeust);
            }
        }
    }
}
