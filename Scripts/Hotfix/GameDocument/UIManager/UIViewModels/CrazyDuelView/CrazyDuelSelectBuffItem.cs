using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class CrazyDuelSelectBuffItem : UIControllerBase,ILoopListItem<SelectBuffData>
    {

        [UIFieldInit("buff")]
        public GameClass.UI.LocalizationText buff;
        [UIFieldInit("PatrolBuffIcon")]
        public ETHotfix.PatrolBuffIcon PatrolBuffIcon;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("buffItem")]
        public ButtonEx buffItem_ButtonEx;
        [UIFieldInit("buffItem")]
        public SimpleRaycast buffItem_SimpleRaycast;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;

        public SelectBuffData curData;


        public Action<CrazyDuelSelectBuffItem> ClickAction;
        protected override void OnAwake()
        {
            buffItem_ButtonEx.onClick.Add(()=> 
            {
                ClickAction?.Invoke(this);
            });
        }

        public void SetData(SelectBuffData data)
        {
            curData = data;
            Toggle.isOn = data.Selected;
            PatrolBuffIcon.SetInfo(data.buffId);
            var cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(data.buffId);
            Name.text = GameDocument.Instance.StrLib[cfg.name];
            buff.text = cfg.GetBuffDesc();
        }
        public void Refresh()
        {
            Toggle.isOn = curData.Selected;
        }
    }
}
