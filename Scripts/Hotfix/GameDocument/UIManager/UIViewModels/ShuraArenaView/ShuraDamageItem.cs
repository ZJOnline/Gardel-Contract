using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ShuraDamageItem : UIControllerBase, ILoopListItem<PlayerRankingInfo>
    {
        [UIFieldInit("TextRank")]
        public GameClass.UI.LocalizationTextEx TextRank;
        [UIFieldInit("ImageHead")]
        public CImage ImageHead;
        [UIFieldInit("TextDamage")]
        public GameClass.UI.LocalizationTextEx TextDamage;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;

        PlayerRankingInfo data;

        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {

        }

        public void SetData(PlayerRankingInfo _data)
        {
            data = _data;
            TextRank.text = data.Ranking.ToString();
            ImageHead.SetSprite(GameDocument.Instance.PlayerManager.FindAvatarById(data.PlayerAvatar));
            TextName.text = data.PlayerName;
            TextDamage.text = data.RankingScore.ToKMString();
        }
    }
}
