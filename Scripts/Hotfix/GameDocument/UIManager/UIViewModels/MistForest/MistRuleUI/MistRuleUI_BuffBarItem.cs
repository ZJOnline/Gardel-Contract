using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using BattlePlayerInfo = GameClass.BattlePlayerInfo;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_BuffBarItem : UIControllerBase
    {
        [UIFieldInit("buffRemainTime")]
        public Text buffRemainTime;
        [UIFieldInit("buffIcon")]
        public Image buffIcon;
        [UIFieldInit("TipInvoker")]
        public FloatTipInvoker tipInvoker;
        [UIFieldInit("layers")]
        public GameClass.UI.LocalizationText layers_LocalizationText;
        [UIFieldInit("layers")]
        public UnityEngine.UI.ContentSizeFitter layers_ContentSizeFitter;
        [UIFieldInit("layers")]
        public UnityEngine.UI.Outline layers_Outline;


        private int buffId;
        private Buff dataContext
        {
            get
            {
                var env = GameDocument.Instance.MistBattleManager.MistEnv;
                if (env == null) return null;
                if (env.LocalPlayer == null) return null;
                return env.LocalPlayer.BuffSlot.GetBuff(buffId);
            }
        }
        private GPCommon.Timer remainTimer;

        public void SetData(int buffId)
        {
            this.buffId = buffId;

            if (dataContext == null)
            {
                remainTimer?.TryKill();
                remainTimer = null;
                gameObject.SetActive(false);
                return;
            }
            else
            {
                gameObject.SetActive(true);
                buffIcon.SetSprite(dataContext.BuffIcon);
                UpdateBuffRemainTime();
                remainTimer?.TryKill();
                remainTimer = GPCommon.Timer.EndlessRepeat(1, UpdateBuffRemainTime);
                tipInvoker.TitleStrID = dataContext.BuffNameId;
                tipInvoker.ContentStrID = dataContext.BuffDes;
                buffRemainTime.color = dataContext.IsDebuff ? Color.red : Color.green;
                layers_LocalizationText.gameObject.SetActive(dataContext.Stack > 1);
                layers_LocalizationText.text = dataContext.Stack.ToString();
            }
        }

        protected override void OnHide()
        {
            remainTimer?.TryKill();
            remainTimer = null;
        }

        private void UpdateBuffRemainTime()
        {
            if (dataContext == null || gameObject == null) return;

            TimeSpan ts = new TimeSpan(0, 0, (int)dataContext.CurrentLife);
            buffRemainTime.text = $"{(int)(ts.TotalMinutes):00}:{ts.Seconds:00}";
        }
    }
}
