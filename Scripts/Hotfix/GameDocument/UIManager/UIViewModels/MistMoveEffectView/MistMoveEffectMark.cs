using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;

namespace ETHotfix
{
    public class MistMoveEffectMark : UIControllerBase
    {
        [UIFieldInit("EffectLoader")]
        public UnityEngine.GameObject EffectLoader;
        [UIFieldInit("TimeLimitText")]
        public UnityEngine.UI.Text TimeLimitText;
        [UIFieldInit("TimeLimitNode")]
        public CImage TimeLimitNode;

        private MistMoveEffectManager manager;
        private UIEffectObject effect;

        public void SetData(MistMoveEffectConfig config)
        {
            this.LoadEffect(config.effectprefab);

            MistMoveEffectInfo info = this.manager.GetInfoById(config.id);
            if (info == null)
            {
                //玩家未拥有
                if (config.expiretime > 0)
                {
                    //限时的拖尾
                    this.TimeLimitNode.gameObject.SetActive(true);
                    this.TimeLimitText.text = GameDocument.Instance.StrLib[8428];
                }
                else
                {
                    this.TimeLimitNode.gameObject.SetActive(false);
                }
            }
            else
            {
                this.SetCountdown(info.ExpireTime);
            }
        }

        private void LoadEffect(string prefabName)
        {
            if (this.effect != null)
            {
                ReleaseUIEffect(this.effect);
            }
            this.effect = CreateUIEffect(prefabName, this.EffectLoader.transform);
        }

        private void SetCountdown(long timeSpan)
        {
            if (timeSpan <= 0)
            {
                //永不过期
                this.TimeLimitNode.gameObject.SetActive(false);
                return;
            }
            else
            {
                DateTime invalidTime = CommonTools.ServerTime.AddMilliseconds(timeSpan - CommonTools.CurrentTimestamp);//过期的时间
                int day = invalidTime.Day + 1;
                this.TimeLimitText.text = string.Format(GameDocument.Instance.StrLib[1662], day);
            }

        }

        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.MistMoveEffectManager;
        }
    }
}
