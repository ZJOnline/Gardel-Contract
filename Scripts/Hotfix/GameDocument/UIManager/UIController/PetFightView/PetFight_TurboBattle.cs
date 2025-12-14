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
    public class PetFight_TurboBattle : UIControllerBase
    {
        [UIFieldInit("text")]
        public Text ButtonText;
        [UIFieldInit("Btn_Turbo")]
        public Button TurboButton;
        [UIFieldInit("onFlag")]
        public GameObject onFlag;

        readonly float SpeedUpRate = GameDocument.Instance.GameConfig.fightspeeduprate;
        bool isOn => GameDocument.Instance.FightManager.FightSpeed == SpeedUpRate;

        protected override void OnAwake()
        {
            TurboButton.onClick.Add(() =>
            {
                GameDocument.Instance.FightManager.FightSpeed = isOn ? 1 : SpeedUpRate;
                _updateBtnState();
            });
        }

        private void _updateBtnState()
        {
            if (TurboButton.interactable)
            {
                ButtonText.text = GameDocument.Instance.StrLib[isOn ? 2855 : 2854];
                onFlag.SetActiveEx(isOn);
            }
            else
            {
                ButtonText.text = GameDocument.Instance.StrLib[4111];
                onFlag.SetActiveEx(false);
            }
        }

        public void InitState()
        {
            TurboButton.gameObject.SetActiveEx(GameDocument.Instance.FightManager.IsShowSpeedUpBtn());
            ButtonText.gameObject.SetActiveEx(TurboButton.gameObject.activeSelf);
            onFlag.gameObject.SetActiveEx(TurboButton.gameObject.activeSelf);

            if (TurboButton.gameObject.activeSelf)
            {
                GameDocument.Instance.FightManager.FightSpeed = GameDocument.Instance.FightManager.FightSpeed;
                TurboButton.interactable = GameDocument.Instance.FightManager.IsSpeedUpUnlock();
                _updateBtnState();
            }
        }
    }
}
