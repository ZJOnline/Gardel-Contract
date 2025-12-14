using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Excel;

namespace ETHotfix
{
    public class CDMTNV_BuffItem : UIControllerBase
    {
        [UIFieldInit("ItemBuff")]
        public CImage ItemBuff_Image;
        [UIFieldInit("ItemBuff")]
        public ButtonEx ItemBuff_ButtonEx;
        [UIFieldInit("ItemBuff")]
        public FloatTipInvoker ItemBuff_FloatTipInvoker;
        [UIFieldInit("ImageAdd")]
        public CImage ImageAdd;
        [UIFieldInit("TextBuffName")]
        public GameClass.UI.LocalizationTextEx TextBuffName_LocalizationTextEx;
        [UIFieldInit("TextBuffName")]
        public UnityEngine.UI.Outline TextBuffName_Outline;
        [UIFieldInit("ImageBuff")]
        public CImage ImageBuff;

        public int Pos { get; private set; }
        public int BuffId { get; private set; }
        public int BuffQuality { get; private set; }
        Action<int, int> Action_Add;

        protected override void OnAwake()
        {
            ItemBuff_ButtonEx.onClick.Add(OnClick_Add);
        }

        protected override void OnShow()
        {
        }

        public void SetData(int _pos, int _buffid, int _buffquality, Action<int, int> OnAdd)
        {
            Pos = _pos;
            BuffId = _buffid;
            BuffQuality = _buffquality;
            Action_Add = OnAdd;
            string buffback = UISpriteLoader.OfferReward._common_xs_bg_zi;
            TextBuffName_Outline.effectColor = new Color32(40, 0, 82, 255);
            switch (_buffquality)
            {
                case 1:
                    buffback = UISpriteLoader.OfferReward._common_xs_bg_zi;
                    TextBuffName_Outline.effectColor = new Color32(40, 0, 82, 255);
                    break;
                case 2:
                    buffback = UISpriteLoader.OfferReward._common_xs_bg_cheng;
                    TextBuffName_Outline.effectColor = new Color32(118, 40, 0, 255);
                    break;
                case 3:
                    buffback = UISpriteLoader.OfferReward._common_xs_bg_hong;
                    TextBuffName_Outline.effectColor = new Color32(118, 0, 22, 255);
                    break;
            }
            ImageBuff.SetSprite(buffback);
            ImageBuff.SetNativeSize();
            ImageAdd.gameObject.SetActive(BuffId == 0);
            if (BuffId != 0)
            {
                var buffcfg = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][BuffId];
                if(buffcfg == null)
                {
                    TextBuffName_LocalizationTextEx.text = "";
                    Debug.LogError("BuffDisplayCfg 没有这个id：" + BuffId);
                }
                else
                {
                    TextBuffName_LocalizationTextEx.text = GameDocument.Instance.StrLib[buffcfg.name];
                    ItemBuff_FloatTipInvoker.ContentStrID = buffcfg.desc;
                }
            }
            else
            {
                TextBuffName_LocalizationTextEx.text = "";
                ItemBuff_FloatTipInvoker.ContentStrID = 0;
            }
        }

        private void OnClick_Add()
        {
            if(BuffId == 0)
            {
                Action_Add?.Invoke(Pos, BuffQuality);
            }
        }
    }
}
