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
    public partial class HelpTipControl : UIControllerBase
    {
        protected override void OnAwake()
        {
            base.OnAwake();
            gameObject.GetComponent<Button>().onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(GameDocument.Instance.StrLib[gameObject.GetComponent<QueryObject>().Content]));
        }
        protected override void OnShow()
        {
            base.OnShow();
        }
    }
}