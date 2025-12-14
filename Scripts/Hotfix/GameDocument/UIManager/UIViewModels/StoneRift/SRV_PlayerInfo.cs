using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class SRV_PlayerInfo : UIControllerBase
    {
        [UIFieldInit("ExpBar")]
        public UnityEngine.UI.Slider ExpBar_Slider;
        [UIFieldInit("ExpBar")]
        public UnityEngine.UI.RectMask2D ExpBar_RectMask2D;
        [UIFieldInit("TextSlider")]
        public GameClass.UI.LocalizationTextEx TextSlider_LocalizationTextEx;
        [UIFieldInit("TextSlider")]
        public UnityEngine.UI.Outline TextSlider_Outline;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("TextLevel")]
        public GameClass.UI.LocalizationTextEx TextLevel;
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void ShowPlayerInfo(int BorderId, int Header, string Name, int Level, int Exp, int UpExp)
        {
            AvatarController.SetData(BorderId, Header, 0);
            TextName.text = Name;
            TextLevel.text = GameDocument.Instance.StrLib[2831] + " " + Level;
            TextSlider_LocalizationTextEx.text = Exp + "/" + UpExp;
            float progress = (float)Exp / UpExp;
            ExpBar_Slider.value = progress;
        }
    }
}
