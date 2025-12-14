using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    public class ContestArenaHonorInfo : UIControllerBase
    {
        [UIFieldInit("TitleImg")]
        public CImage TitleImg_Image;
        [UIFieldInit("TitleImg")]
        public Coffee.UIExtensions.UIShiny TitleImg_UIShiny;
        [UIFieldInit("HonorExpSlider")]
        public CImage HonorExpSlider_Image;
        [UIFieldInit("HonorExpSlider")]
        public UnityEngine.UI.Slider HonorExpSlider_Slider;
        [UIFieldInit("CurrTitleText")]
        public UnityEngine.UI.Text CurrTitleText;
        [UIFieldInit("CurrExpPercent")]
        public UnityEngine.UI.Text CurrExpPercent_Text;
        [UIFieldInit("CurrExpPercent")]
        public UnityEngine.UI.Outline CurrExpPercent_Outline;
        [UIFieldInit("CurrExpPercent")]
        public UnityEngine.UI.ContentSizeFitter CurrExpPercent_ContentSizeFitter;

        public void SetData(int level,int curExp)
        {
            var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[level];
            if (cfg == null)
            {
                return;
            }
            TitleImg_Image.SetSprite(cfg.icon);
            CurrTitleText.text = GameDocument.Instance.StrLib[cfg.name];
            HonorExpSlider_Slider.value = 1.0f * curExp / cfg.nextlvlexp;
            CurrExpPercent_Text.text = $"{curExp}/{cfg.nextlvlexp}";
        }

        public void SelfData()
        {
            SetData(GameDocument.Instance.ContestArenaManager.LvGrade,GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrGrade);
        }
    }
}