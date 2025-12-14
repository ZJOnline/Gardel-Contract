using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Excel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using System;

namespace ETHotfix
{
    public class RankingListItem : UIControllerBase, ILoopListItem<RankingListItem.IRankingListContext>
    {

        [UIFieldInit("tier")]
        public Text tier;
        [UIFieldInit("lvlNumber")]
        public Text lvlNumber;
        [UIFieldInit("Avatar")]
        public AvatarController Avatar;
        [UIFieldInit("playerName")]
        public Text playerName;
        [UIFieldInit("ranking")]
        public Image ranking;
        [UIFieldInit("TitleIdentifyControl")]
        public TitleIdentifyControl TitleIdentifyControl;
        [UIFieldInit("RankingListItem")]
        public ButtonEx RankingListItem_ButtonEx;

        private EndlessSpireManager manager;

        public IRankingListContext mData;

        public Action<IRankingListContext> ClickItemAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.EndlessSpireManager;

            if (RankingListItem_ButtonEx!=null)
            {
                RankingListItem_ButtonEx.onClick.AddListener(() =>
                {
                    if (mData != null)
                    {
                        ClickItemAction?.Invoke(mData);
                    }
                });
            }
        }

        public void SetData(IRankingListContext data)
        {
            mData = data;
            switch (data.endlessSpireRanking.RankingIndex)
            {
                case 1:
                    ranking.enabled = true;
                    ranking.transform.GetChild(0).gameObject.SetActive(false);
                    ranking.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1);
                    break;
                case 2:
                    ranking.enabled = true;
                    ranking.transform.GetChild(0).gameObject.SetActive(false);
                    ranking.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2);
                    break;
                case 3:
                    ranking.enabled = true;
                    ranking.transform.GetChild(0).gameObject.SetActive(false);
                    ranking.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3);
                    break;
                default:
                    ranking.enabled = false;
                    ranking.transform.GetChild(0).gameObject.SetActive(true);
                    ranking.transform.GetChild(0).GetComponent<Text>().text = data.endlessSpireRanking.RankingIndex.ToString();
                    break;
            }
            Avatar.SetData(data.endlessSpireRanking.AvatarBorder, data.endlessSpireRanking.PlayerAvatar, data.endlessSpireRanking.AvatarBorderRank);
            tier.text = string.Format(GameDocument.Instance.StrLib[705], (data.endlessSpireRanking.PlayerSpireLv));
            lvlNumber.text = data.endlessSpireRanking.PlayerLv.ToString();
            playerName.text = data.endlessSpireRanking.PlayerName;
            TitleIdentifyControl.SetTitle(data.endlessSpireRanking.TitleId);
        }


        public interface IRankingListContext
        {
            EndlessSpireRanking endlessSpireRanking { get; }
        }
    }
}