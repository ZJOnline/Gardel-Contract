using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GameClass;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using UnityEngine.EventSystems;
using Excel;
using System.Linq;
using System;
using GPCommon;
using GameClass.UI;

namespace ETHotfix
{
    public class PetFight_SkipBattle : UIControllerBase
    {
        [UIFieldInit("text")]
        public Text ButtonText;
        [UIFieldInit("Btn_Skip")]
        public Button SkipBtn;

        private GPCommon.Timer timer;

        protected override void OnAwake()
        {
            SkipBtn.onClick.Add(() =>
            {
                GameDocument.Instance.FightManager.SkipInBattle();
            });
        }

        public void InitState()
        {
            if (timer != null)
            {
                timer.TryKill();
                timer = null;
            }

            if (!GameDocument.Instance.FightManager.IsShowSkipBtn)
            {
                SkipBtn.gameObject.SetActive(false);
                return;
            }

            if (GameDocument.Instance.PlayerManager.VipLevel >= GameDocument.Instance.GameConfig.arenaskipviplv)
            {
                SkipBtn.interactable = true;
                ButtonText.text = GameDocument.Instance.StrLib[2849];

                var battleTime = GameDocument.Instance.FightManager.BattleTime;
                var needTime = GameDocument.Instance.GameConfig.arenaskiptime;
                var timeLeft = needTime - battleTime;
                if (timeLeft <= 0)
                    SkipBtn.gameObject.SetActive(true);
                else
                {
                    SkipBtn.gameObject.SetActive(false);
                    timer = GPCommon.Timer.EndlessRepeat(1f, () =>
                     {
                         if (GameDocument.Instance.FightManager.BattleTime >= needTime)
                         {
                             SkipBtn.gameObject.SetActive(true);
                             timer.TryKill();
                             timer = null;
                         }
                     });
                }
            }
            else
            {
                SkipBtn.gameObject.SetActive(true);
                SkipBtn.interactable = false;
                ButtonText.text = string.Format(GameDocument.Instance.StrLib[2848], GameDocument.Instance.GameConfig.arenaskipviplv);
            }
        }

        protected override void OnHide()
        {
            timer.TryKill();
            timer = null;
        }
    }
}
