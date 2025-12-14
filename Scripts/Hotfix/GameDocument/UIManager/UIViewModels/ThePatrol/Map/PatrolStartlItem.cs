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
    public partial class PatrolStartlItem : UIControllerBase, IPatrolIcon
    {
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void SetData(PatrolPoint point)
        {
            var type = point.MapEnum;
            //Icon.SetSprite(PatrolTools.LoadPatrolMapSprite(point.MapEnum));
        }

        public void SetArriveActive(bool point)
        {
        }
    }
}