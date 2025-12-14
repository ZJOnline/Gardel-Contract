using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.Proto;
using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    public class TrainingBuffItem : UIControllerBase, IUIPool<int>, IUIPool<Vector2Int>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text_Text;
        [UIFieldInit("Text")]
        public Coffee.UIExtensions.UIShadow Text_UIShadow;
        [UIFieldInit("BuffItem")]
        public CImage BuffItem_Image;
        [UIFieldInit("BuffItem")]
        public ButtonEx BuffItem_ButtonEx;
        [UIFieldInit("BuffItem")]
        public FloatTipInvoker BuffItem_FloatTipInvoker;
        [UIFieldInit("BuffItem")]
        public UnityEngine.UI.HorizontalLayoutGroup BuffItem_HorizontalLayoutGroup;

        private int buffId;
        protected override void OnAwake()
        {
        
        }

        private string GetBgRes(int quality)
        {
            switch (quality)
            {
                case 3: case 4:
                    return UISpriteLoader.UIBase2._common_xly_ch_lan;
                case 5:case 6:
                    return UISpriteLoader.UIBase2._common_xly_ch_zi;
                case 7:case 8:
                    return UISpriteLoader.UIBase2._common_xly_ch_jin;
            }

            return UISpriteLoader.UIBase2._common_xly_ch_lan;
        }

        // private Color GetShadowColor(int quality)
        // {
        //     switch (quality)
        //     {
        //         case 1: case 2:
        //             return new Color(0.03921569f, 0.1176471f, 0.4627451f, 0.5019608);
        //         case 3:case 4:
        //             return new Color(0.03921569f, 0.03921569f, 0.4627451f, 0.5019608);
        //         case 5:case 6:
        //             return new Color(0.03921569f, 0.1176471f, 0.4627451f, 0.5019608);
        //     }
        //
        //     return Color.black;
        // }
        
        public void PoolSetData(int data)
        {
            buffId = data;
           var config= LogicConfigManager.Instance.BuffDisplayCfg_id[data];
           if (config != null)
           {
               Text_Text.text = GameDocument.Instance.StrLib[config.name];//.SetNameByQuality(config.grade);
               // Text_UIShadow.effectColor
               BuffItem_Image.SetSprite(GetBgRes(config.grade));
               BuffItem_FloatTipInvoker.ContentStrID = config.desc;
           }
        }

        public void PoolSetData(Vector2Int data)
        {
            PoolSetData(data.x);
        }
    }
}