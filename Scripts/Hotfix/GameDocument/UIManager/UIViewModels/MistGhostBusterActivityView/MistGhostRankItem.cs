using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using ETHotfix.GameManager.MistRule;

namespace ETHotfix
{
    public class MistGhostRankItem : UIControllerBase,ILoopListItem<IRankData>
    {

        [UIFieldInit("IntegralValue")]
        public UnityEngine.UI.Text IntegralValue_Text;
        [UIFieldInit("IntegralValue")]
        public UnityEngine.UI.ContentSizeFitter IntegralValue_ContentSizeFitter;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name_Text;
        [UIFieldInit("Name")]
        public UnityEngine.UI.ContentSizeFitter Name_ContentSizeFitter;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.Text Rank_Txt_Text;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.ContentSizeFitter Rank_Txt_ContentSizeFitter;
        [UIFieldInit("RankValueImg")]
        public CImage RankValueImg;
        [UIFieldInit("NewTitleEffect")]
        public UnityEngine.GameObject NewTitleEffect;
        [UIFieldInit("NullTitle")]
        public GameClass.UI.LocalizationText NullTitle;

        private UIEffectObject effect;

        public void SetData(IRankData data)
        {
            Name_Text.text = data.Name;
            IntegralValue_Text.text = data.Score == 0 ? GameDocument.Instance.StrLib[2293] : data.Score.ToString();
            bool needShowRankImg = data.Rank!=-1&& data.Rank <= 3;
            if (needShowRankImg && RankValueImg != null)
            {
                RankValueImg.gameObject.SetActive(true);
                Rank_Txt_Text.gameObject.SetActive(false);
                switch (data.Rank)
                {
                    case 1: RankValueImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankValueImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankValueImg.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                    default: RankValueImg.sprite = null; break;
                }
            }
            else if (!needShowRankImg && Rank_Txt_Text != null)
            {
                RankValueImg.gameObject.SetActive(false);
                Rank_Txt_Text.gameObject.SetActive(true);
                Rank_Txt_Text.text = data.Rank == -1 ? GameDocument.Instance.StrLib[1068] : data.Rank.ToString();

            }

            var config = GameDocument.Instance.TitleManager.GetTitleCfg(data.NewTitle);
            if (config != null)
            {
                //ÓÐ³ÆºÅ
                NewTitleEffect.SetActive(true);
                NullTitle.gameObject.SetActive(false);
                if (effect != null)
                {
                    ReleaseUIEffect(effect);
                }
                effect = CreateUIEffect(config.samllprefab, NewTitleEffect.transform);
            }
            else
            {
                //ÎÞ³ÆºÅ
                NewTitleEffect.SetActive(false);
                NullTitle.gameObject.SetActive(true);

            }
        }
    }
}
