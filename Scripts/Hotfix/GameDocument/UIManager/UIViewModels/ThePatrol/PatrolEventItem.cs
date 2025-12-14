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
    public partial class PatrolEventItem : UIControllerBase
    {
        [UIFieldInit("petType")]
        Image petType;
        [UIFieldInit("greedText")]
        Text greedText;
        [UIFieldInit("propertyText")]
        Text propertyText;
        [UIFieldInit("button")]
        Button button;
        [UIFieldInit("btnText")]
        Text btnText;
        public System.Action<int> ClickAction;
        public int eventIdex;
        protected override void OnAwake()
        {
            button.onClick.Add(OnClick);
        }

        private void OnClick()
        {

            ClickAction?.Invoke(gameObject.transform.GetSiblingIndex());
        }


        public void SetEvent(int buffStatus, int eventIdex)
        {
            string greedContent = "";
            string numberStr = "";
            BuffDisplayCfg cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(buffStatus);
            int greed = 0;
            switch (eventIdex) {
                case 1:
                    greed = GameDocument.Instance.PatrolManager.PatrolConfig.explore1greed;
                    break;
                case 2:
                    greed = GameDocument.Instance.PatrolManager.PatrolConfig.explore2greed;
                    break;
                case 3:
                    greed = GameDocument.Instance.PatrolManager.PatrolConfig.explore3greed;
                    break;
            }
           
            petType.SetSprite(cfg.iconbottom);
            if (greed > 0)
            {
                greedContent = GameDocument.Instance.StrLib[973];
                numberStr = Mathf.Abs(greed).ToString().SetColor(Color.green);
            }
            else if (greed < 0)
            {
                greedContent = GameDocument.Instance.StrLib[974];
                numberStr = Mathf.Abs(greed).ToString().SetColor(Color.red);
            }
            else if (greed == 0)
            {
                greedContent = GameDocument.Instance.StrLib[975];
                numberStr = Mathf.Abs(greed).ToString();
            }
            greedText.text = string.Format(greedContent, numberStr);
            propertyText.text = PatrolTools.SetBuffInfo(buffStatus);
            switch (eventIdex)
            {
                case 1:
                    btnText.text = GameDocument.Instance.StrLib[976];
                    break;
                case 2:
                    btnText.text = GameDocument.Instance.StrLib[977];
                    break;
                case 3:
                    btnText.text = GameDocument.Instance.StrLib[978];
                    break;
            }
        }
    }
}