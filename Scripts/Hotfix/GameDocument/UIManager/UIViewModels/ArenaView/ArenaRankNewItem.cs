using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ArenaRankNewItem : UIControllerBase, ILoopListItem<PlayerRankingInfo>
    {
        [UIFieldInit("TextRank")]
        public GameClass.UI.LocalizationTextEx TextRank;
        [UIFieldInit("ImageRank1")]
        public CImage ImageRank1;
        [UIFieldInit("ImageRank2")]
        public CImage ImageRank2;
        [UIFieldInit("ImageRank3")]
        public CImage ImageRank3;
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("NickName")]
        public UnityEngine.UI.Text NickName_Text;
        [UIFieldInit("NickName")]
        public UnityEngine.UI.ContentSizeFitter NickName_ContentSizeFitter;
        [UIFieldInit("TitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl TitleIdentifyControl_TitleIdentifyControl;
        [UIFieldInit("TitleIdentifyControl")]
        public UnityEngine.UI.LayoutElement TitleIdentifyControl_LayoutElement;
        [UIFieldInit("TextPower")]
        public UnityEngine.UI.Text TextPower_Text;
        [UIFieldInit("TextPower")]
        public UnityEngine.UI.ContentSizeFitter TextPower_ContentSizeFitter;
        [UIFieldInit("TextScore")]
        public UnityEngine.UI.Text TextScore;


        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }
        public void SetData(PlayerRankingInfo info)
        {
            if(info.Ranking <= 3)
            {
                ImageRank1.gameObject.SetActive(info.Ranking == 1);
                ImageRank2.gameObject.SetActive(info.Ranking == 2);
                ImageRank3.gameObject.SetActive(info.Ranking == 3);
                TextRank.gameObject.SetActive(false);
            }
            else
            {
                ImageRank1.gameObject.SetActive(false);
                ImageRank2.gameObject.SetActive(false);
                ImageRank3.gameObject.SetActive(false);
                TextRank.gameObject.SetActive(true);
                TextRank.text = info.Ranking.ToString();
            }
            AvatarController.SetData(info.AvatarBorder, info.PlayerAvatar, info.AvatarBorderRank);
            NickName_Text.text = info.PlayerName;
            TitleIdentifyControl_TitleIdentifyControl.SetTitle(info.TitleId);
            TextScore.text = info.RankingScore.ToString();

            var dataExtInfo = CommonTools.GetRankingDataExtInfo(info.ExInfo);
            ArenaRankingExInfo exInfo = dataExtInfo as ArenaRankingExInfo;
            if (exInfo == null)
            {
                TextPower_Text.text = "";
                return;
            }
            TextPower_Text.text = exInfo.FightAbility.ToKMString();
        }
    }
}
