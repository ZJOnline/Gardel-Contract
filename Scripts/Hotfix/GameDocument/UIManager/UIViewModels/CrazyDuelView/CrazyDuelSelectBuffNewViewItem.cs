using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class CrazyDuelSelectBuffNewViewItem : UIControllerBase, ILoopListItem<BuffNewInfo>
    {
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("buffItem")]
        public ButtonEx buffItem_ButtonEx;
        [UIFieldInit("buffItem")]
        public SimpleRaycast buffItem_SimpleRaycast;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("UnlockText")]
        public GameClass.UI.LocalizationTextEx UnlockText;
        [UIFieldInit("buffDesc")]
        public GameClass.UI.LocalizationTextEx buffDesc;
        [UIFieldInit("buffIcon")]
        public CImage buffIcon;


        public BuffNewInfo curData;


        public Action<CrazyDuelSelectBuffNewViewItem> ClickAction;
        public void SetData(BuffNewInfo data)
        {
            curData = data;
            Toggle.isOn = data.isSelect;
            var cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(data.BuffId);
            Name.text = GameDocument.Instance.StrLib[cfg.name];
            buffIcon.SetSprite(cfg.uiicon);
            buffDesc.text = cfg.GetBuffDesc();
            var lv = GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId;
            if (lv < data.NeedArenaLv)
            {
                gameObject.SetUIGrayInChildren();
            }
            else
            {
                gameObject.RecoveryInChildren();
            }
            UnlockText.text = string.Format(GameDocument.Instance.StrLib[1850009], data.NeedArenaLv);
        }

        protected override void OnAwake()
        {
            buffItem_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId >= curData.NeedArenaLv)
                {
                    ClickAction?.Invoke(this);
                }
              
            });
        }
        public void Refresh()
        {
            Toggle.isOn = curData.isSelect;
        }
    }
}
