using ETHotfix.GameManager;
using static ETHotfix.GameManager.RankActivity;

namespace ETHotfix
{
    public class LuckRichManView_RankItem : UIControllerBase,ILoopListItem<RankPlayerData>
    {
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName_Text;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.ContentSizeFitter PlayerName_ContentSizeFitter;
        [UIFieldInit("rankText")]
        public UnityEngine.UI.Text rankText_Text;
        [UIFieldInit("rankText")]
        public UnityEngine.UI.ContentSizeFitter rankText_ContentSizeFitter;
        [UIFieldInit("Rank_Icon")]
        public CImage Rank_Icon;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num_Text;
        [UIFieldInit("Num")]
        public UnityEngine.UI.ContentSizeFitter Num_ContentSizeFitter;


        RankPlayerData data;
        LuckRichManManager mgr;
        protected override void OnAwake()
        {
            base.OnAwake();
            mgr = GameDocument.Instance.LuckRichManManager;

        }
        //protected override void OnShow()
        //{
            
        //}
        //protected override void OnHide()
        //{
            
        //}

        public void SetData(RankPlayerData data)
        {
            this.data = data;

            PlayerName_Text.text = data.PlayerName;
            Num_Text.text = data.RankValue.ToString();

            bool needShowRankImg = data.RankIndex <= 3;
            Rank_Icon.gameObject.SetActive(needShowRankImg);
            rankText_Text.gameObject.SetActive(!needShowRankImg);
            if (needShowRankImg)
            {
                switch (data.RankIndex)
                {
                    case 1: Rank_Icon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: Rank_Icon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: Rank_Icon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                    default: Rank_Icon.sprite = null; break;
                }
            }
            else
            {
                rankText_Text.text = data.RankIndex.ToString();
            }
        }
    }
}
