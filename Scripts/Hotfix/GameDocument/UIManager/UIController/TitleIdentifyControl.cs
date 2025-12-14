using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// 称号控件
    /// </summary>
    public partial class TitleIdentifyControl : UIControllerBase
    {
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText_LocalizationText;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.Outline LocalText_Outline;
        [UIFieldInit("LocalText")]
        public Coffee.UIExtensions.UIGradient LocalText_UIGradient;
        [UIFieldInit("Target")]
        public UnityEngine.GameObject Target;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;
        [UISerializable]
        private bool IsSelf;


        ArenaManager arenaManager;
        protected override void OnAwake()
        {
            arenaManager = GameDocument.Instance.ArenaManager;

        }
        protected override void OnShow()
        {
            if (IsSelf)
            {
                SetTitle(GameDocument.Instance.PlayerManager.PlayerTitle);
                GameDocument.Instance.PlayerManager.TitleUpdateAction += PlayerManager_TitleUpdateAction;
            }
        }

        protected override void OnHide()
        {
            if (IsSelf)
            {
                GameDocument.Instance.PlayerManager.TitleUpdateAction -= PlayerManager_TitleUpdateAction;
            }
        }

        private void PlayerManager_TitleUpdateAction()
        {
            SetTitle(GameDocument.Instance.PlayerManager.PlayerTitle);
        }

        public void SetTitle(int titleid)
        {
            if (titleid <= 0)
            {
                Target.gameObject.SetActive(false);
                return;
            }
            Target.gameObject.SetActive(true);
            var config = GameDocument.Instance.PlayerManager.TitleSytemConfig["id"][titleid];
            Icon.SetSprite(config.bg);
            LocalText_LocalizationText.text = GameDocument.Instance.StrLib[config.name];
            LocalText_Outline.effectColor = ColorStringUtil.ToColor(config.outlinecolor);
            LocalText_UIGradient.color1 = ColorStringUtil.ToColor(config.topcolor);
            LocalText_UIGradient.color2 = ColorStringUtil.ToColor(config.bottomcolor);
        }
    }
}