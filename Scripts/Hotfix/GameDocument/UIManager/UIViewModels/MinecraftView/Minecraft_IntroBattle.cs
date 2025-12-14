using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("Minecraft_IntroBattle", EnumUIType.Window)]
    public partial class Minecraft_IntroBattle : UIViewModelBase
    {
        private int remainTime;
        private GPCommon.Timer timer;

        protected override void OnClickMask() { }

        protected override void OnShow()
        {
            timer?.TryKill();

            remainTime = GameDocument.Instance.GameConfig.waitminebattletime;
            ContentText.text = GameDocument.Instance.StrLib[2299];
            OkBtn_ButtonEx.interactable = false;
            Text.text = $"{GameDocument.Instance.StrLib[1]} ({remainTime})";
            timer = GPCommon.Timer.EndlessRepeat(1, UpdateTime);
        }

        private void UpdateTime()
        {
            if (remainTime <= 0)
            {
                Hide();
                return;
            }
            Text.text = $"{GameDocument.Instance.StrLib[1]} ({remainTime--})";
        }

        protected override void OnHide()
        {
            timer?.TryKill();
        }
    }
}
