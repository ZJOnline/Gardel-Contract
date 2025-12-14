using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;

namespace ETHotfix
{
    public class MistRuleUI_WalkSetting : UIControllerBase
    {
        [UIFieldInit("ReCallBtn")]
        public CImage ReCallBtn_Image;
        [UIFieldInit("ReCallBtn")]
        public ButtonEx ReCallBtn_ButtonEx;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText_LocalizationText;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.ContentSizeFitter LocalText_ContentSizeFitter;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.Outline LocalText_Outline;
        [UIFieldInit("Image")]
        public CImage Image;



        protected override void OnAwake()
        {
            ReCallBtn_ButtonEx.onClick.Add(() =>
            {
                if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MovePad)
                {
                    MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MouseAStar;
                }
                else
                {
                    MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MovePad;
                }
                //GameDocument.Instance.UIManager.ShowUI<MistWalkSettingView>();

                SetText();
            });
        }
        protected override void OnShow()
        {
            SetText();
        }

        private void SetText()
        {
            if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MovePad)
            {
                LocalText_LocalizationText.text = GameDocument.Instance.StrLib[67];
                Image.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_yaogan);
            }
            else if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MouseAStar)
            {
                LocalText_LocalizationText.text = GameDocument.Instance.StrLib[66];
                Image.SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_icon_yaogan2);
            }
        }

        protected override void OnHide()
        {

        }
    }

}
