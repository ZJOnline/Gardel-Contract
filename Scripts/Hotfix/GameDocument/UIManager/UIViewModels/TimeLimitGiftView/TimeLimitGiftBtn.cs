using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;

namespace ETHotfix
{
    public class TimeLimitGiftBtn : UIControllerBase, IUIPool<TimeLimitGiftInfo>, IUIUpdator
    {
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name_Text;
        [UIFieldInit("Name")]
        public Coffee.UIExtensions.UIGradient Name_UIGradient;
        [UIFieldInit("Name2")]
        public UnityEngine.UI.Text Name2_Text;
        [UIFieldInit("Name2")]
        public Coffee.UIExtensions.UIGradient Name2_UIGradient;
        [UIFieldInit("node")]
        public UnityEngine.GameObject node;
        [UIFieldInit("Checkmark")]
        public UnityEngine.GameObject Checkmark;



        private TimeLimitGiftInfo info;

        public Action<TimeLimitGiftInfo> ClickAction;
        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(() =>
            {
                ClickAction?.Invoke(info);
            });
        }

        public void PoolSetData(TimeLimitGiftInfo data)
        {
            info = data;
            Name_Text.text = GameDocument.Instance.StrLib[data.ConfigItem.name];
            Name2_Text.text = GameDocument.Instance.StrLib[data.ConfigItem.name];
        }
        public void Select(TimeLimitGiftInfo item)
        {
            Checkmark.gameObject.SetActive(info.ConfigItem.id == item.ConfigItem.id);
            node.gameObject.SetActive(!(info.ConfigItem.id == item.ConfigItem.id));
        }
        public void OnUpdate()
        {
            if (info != null)
            {
                gameObject.SetActive((info.endTime - CommonTools.ServerTime).TotalSeconds > 0);
            }
        }
    }
}