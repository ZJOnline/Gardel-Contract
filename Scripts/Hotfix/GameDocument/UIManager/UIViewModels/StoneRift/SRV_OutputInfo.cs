using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class SRV_OutputInfo : UIControllerBase, IUIPool<StoneRiftObjInfo>
    {
        [UIFieldInit("SliderOutput")]
        public UnityEngine.UI.Slider SliderOutput_Slider;
        [UIFieldInit("SliderOutput")]
        public UnityEngine.UI.RectMask2D SliderOutput_RectMask2D;
        [UIFieldInit("TextSlider")]
        public GameClass.UI.LocalizationTextEx TextSlider_LocalizationTextEx;
        [UIFieldInit("TextSlider")]
        public UnityEngine.UI.Outline TextSlider_Outline;
        [UIFieldInit("SliderStrength")]
        public UnityEngine.UI.Slider SliderStrength_Slider;
        [UIFieldInit("SliderStrength")]
        public UnityEngine.UI.RectMask2D SliderStrength_RectMask2D;
        [UIFieldInit("StrengthFill")]
        public UnityEngine.UI.Image StrengthFill;
        [UIFieldInit("StrengthHandle")]
        public UnityEngine.UI.Image StrengthHandle;
        [UIFieldInit("ImageIcon")]
        public CImage ImageIcon;
        [UIFieldInit("ImageState")]
        public CImage ImageState;
        [UIFieldInit("TextState")]
        public GameClass.UI.LocalizationTextEx TextState_LocalizationTextEx;
        [UIFieldInit("TextState")]
        public UnityEngine.UI.Outline TextState_Outline;
        [UIFieldInit("TextSpeed")]
        public GameClass.UI.LocalizationTextEx TextSpeed;
        [UIFieldInit("ButtonClick")]
        public CImage ButtonClick_Image;
        [UIFieldInit("ButtonClick")]
        public ButtonEx ButtonClick_ButtonEx;

        StoneRiftObjInfo data;

        protected override void OnAwake()
        {
            ButtonClick_ButtonEx.onClick.Add(OnItemClick);
        }

        protected override void OnShow()
        {
            
        }

        public void PoolSetData(StoneRiftObjInfo _data)
        {
            data = _data;
            //ImageIcon.SetSprite(data.Icon);
            RewardView rv = new RewardView(data.config.output[0]);
            ImageIcon.SetSprite(rv.Icon);
            ImageState.gameObject.SetActive(data.FactoryData != null);
            if (data.FactoryData != null)
            {
                SliderOutput_Slider.value = (float)data.FactoryData.CurStore / data.FactoryData.MaxStore;
                //TextSlider_LocalizationTextEx.text = $"{data.FactoryData.CurStore}/{data.FactoryData.MaxStore}";
                TextSlider_LocalizationTextEx.text = ((float)data.FactoryData.CurStore / data.FactoryData.MaxStore).ToPercentStr(0);
                float durable = (float)data.FactoryData.CurDurable / data.FactoryData.MaxDurable;
                SliderStrength_Slider.value = durable;

                StrengthFill.SetSprite(GameDocument.Instance.StoneRiftManager.SliderSprite_Fill(durable));
                StrengthHandle.SetSprite(GameDocument.Instance.StoneRiftManager.SliderSprite_Handle(durable));
                if (durable >= 0.9f)
                {
                    ImageState.SetSprite(UISpriteLoader.StoneRift._kuangqu_frame_zhuangtai_huang);
                    TextState_LocalizationTextEx.text = GameDocument.Instance.StrLib[1001839]/*"富饶"*/;
                }
                else if (durable >= 0.7f)
                {
                    ImageState.SetSprite(UISpriteLoader.StoneRift._kuangqu_frame_zhuangtai_lv);
                    TextState_LocalizationTextEx.text = GameDocument.Instance.StrLib[1001840]/*"充足"*/;
                }
                else if (durable >= 0.4f)
                {
                    ImageState.SetSprite(UISpriteLoader.StoneRift._kuangqu_frame_zhuangtai_cheng);
                    TextState_LocalizationTextEx.text = GameDocument.Instance.StrLib[1001841]/*"正常"*/;
                }
                else if (durable >= 0.2f)
                {
                    ImageState.SetSprite(UISpriteLoader.StoneRift._kuangqu_frame_zhuangtai_hong);
                    TextState_LocalizationTextEx.text = GameDocument.Instance.StrLib[1001842]/*"贫瘠"*/;
                }
                else
                {
                    //耐久低于20%了,按照20%处理了;
                    ImageState.SetSprite(UISpriteLoader.StoneRift._kuangqu_frame_zhuangtai_hong);
                    TextState_LocalizationTextEx.text = GameDocument.Instance.StrLib[1001842]/*"贫瘠"*/;
                }
                TextSpeed.text = GameDocument.Instance.StrLib[1001838]/*"效率"*/ + durable.ToPercentStr(0);
            }
            else
            {
                SliderOutput_Slider.value = 0;
                //TextSlider_LocalizationTextEx.text = $"0/0";
                TextSlider_LocalizationTextEx.text = GameDocument.Instance.StrLib[data.config.unlockdesc];
                SliderStrength_Slider.value = 1;
                StrengthFill.SetSprite(UISpriteLoader.StoneRift._kuangqu_jindu_huang);
                StrengthHandle.SetSprite(UISpriteLoader.StoneRift._kuangqu_gaoguang_huang);
                ImageState.SetSprite(UISpriteLoader.StoneRift._kuangqu_frame_zhuangtai_huang);
                TextState_LocalizationTextEx.text = "";
                //TextSpeed.text = GameDocument.Instance.StrLib[3003];
                TextSpeed.text = "";
            }
        }

        private void OnItemClick()
        {
            GameDocument.Instance.UIManager.ShowUI<StoneRiftDetailView>().InitUI(data);
        }
    }
}
