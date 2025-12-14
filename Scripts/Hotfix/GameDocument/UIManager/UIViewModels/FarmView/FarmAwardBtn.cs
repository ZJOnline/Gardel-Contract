using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class FarmAwardBtn : UIControllerBase
    {
        [UIFieldInit("AwarBtn")]
        public CImage AwarBtn_Image;
        [UIFieldInit("AwarBtn")]
        public ButtonEx AwarBtn_ButtonEx;
        [UIFieldInit("Text_Time")]
        public GameClass.UI.LocalizationText Text_Time;
        [UIFieldInit("Image_Icon")]
        public CImage Image_Icon;
        [UIFieldInit("Image_Canget")]
        public CImage Image_Canget;
        [UIFieldInit("Image_Gou")]
        public CImage Image_Gou;
        [UIFieldInit("Image_State")]
        public CImage Image_State;

        FarmSpeedAddInfo data;

        public RectTransform rectTransform
        {
            get
            {
                return gameObject.transform as RectTransform;
            }
        }

        protected override void OnAwake()
        {
            AwarBtn_ButtonEx.onClick.Add(async () =>
            {
                var b = await GameDocument.Instance.FarmManager.Send_CS_FarmMineInsAward(data.Time);
            });
        }

        public void SetData(FarmSpeedAddInfo _data, bool isget, bool canget)
        {
            data = _data;
            Image_Icon.SetSprite(data.Reward.Icon);
            Text_Time.text = string.Format(GameDocument.Instance.StrLib[3490], data.Time);
            AwarBtn_ButtonEx.interactable = !isget && canget;
            Image_Canget.gameObject.SetActive(!isget && canget);
            Image_Gou.gameObject.SetActive(isget);
            Image_State.SetSprite(canget ? UISpriteLoader.UIBase2._common_jindutiao_dian1 : UISpriteLoader.UIBase2._common_jindutiao_dian2);
            gameObject.SetActive(true);
        }
    }
}
