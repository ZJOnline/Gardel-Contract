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

    public partial class PatrolBuffIcon : UIControllerBase, ILoopListItem<int>
    {
        [UIFieldInit("propertyChange")]
        Image propertyChange;
        [UIFieldInit("propertyIcon")]
        Image propertyIcon;
        [UIFieldInit("petType")]
        Image petType;
        BuffDisplayCfg cfg;
        // protected override void OnAwake()
        // {
        //     base.OnAwake();
        // }
        // protected override void OnShow()
        // {
        //     base.OnShow();
        // }
        public void SetInfo(int buffId)
        {
            cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(buffId);
            propertyIcon.SetSprite(cfg.icontop);
            propertyIcon.SetNativeSize();
            if (cfg.number == 0)
            {
                propertyChange.SetSprite(UISpriteLoader.UIBase._mjts_icon_shangsheng);
            }
            else if (cfg.number == 1)
            {
                propertyChange.SetSprite(UISpriteLoader.UIBase._mjts_icon_xiajiang);
            }
            petType.SetSprite(cfg.iconbottom);
        }

        public void SetData(int data)
        {
            SetInfo(data);
        }
    }
}