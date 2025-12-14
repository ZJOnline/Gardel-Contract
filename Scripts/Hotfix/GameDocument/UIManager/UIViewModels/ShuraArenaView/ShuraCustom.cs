using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using Excel;

namespace ETHotfix
{
    public class ShuraCustom : UIControllerBase, IUIPool<MagicArenaPlayerVo>
    {
        [UIFieldInit("CustomItem")]
        public CImage CustomItem_Image;
        [UIFieldInit("CustomItem")]
        public ButtonEx CustomItem_ButtonEx;
        [UIFieldInit("ImageDi")]
        public CImage ImageDi;
        [UIFieldInit("HeadObj")]
        public UnityEngine.GameObject HeadObj;
        [UIFieldInit("ImageHead")]
        public CImage ImageHead;
        [UIFieldInit("ImageBorder")]
        public CImage ImageBorder;
        [UIFieldInit("ImageRank")]
        public CImage ImageRank;
        [UIFieldInit("TextRank")]
        public GameClass.UI.LocalizationText TextRank_LocalizationText;
        [UIFieldInit("TextRank")]
        public UnityEngine.UI.Outline TextRank_Outline;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationText TextName_LocalizationText;
        [UIFieldInit("TextName")]
        public UnityEngine.UI.Outline TextName_Outline;
        [UIFieldInit("TextAdd")]
        public GameClass.UI.LocalizationTextEx TextAdd;

        public MagicArenaPlayerVo data { get; private set; }

        protected override void OnAwake()
        {
            CustomItem_ButtonEx.onClick.Add(OnClick_Custom);
        }

        protected override void OnShow()
        {

        }

        public void PoolSetData(MagicArenaPlayerVo _data)
        {
            data = _data;
            ImageHead.SetSprite(GameDocument.Instance.PlayerManager.FindAvatarById(data.Avatar));
            if (data.AvatarBorder > 0)
            {
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<HeadBorder>()["id"][data.AvatarBorder];
                string borderRes = conf != null ? conf.borderres : null;
                if (string.IsNullOrEmpty(borderRes))
                {
                    ImageBorder.SetSprite("mwsl_di_toptouxiang");
                }
                else
                {
                    ImageBorder.SetSprite(borderRes);
                }
            }
            TextName_LocalizationText.text = data.PlayerName;
        }

        private void OnClick_Custom()
        {
            
        }
    }
}
