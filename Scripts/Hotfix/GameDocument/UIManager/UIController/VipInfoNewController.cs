using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
namespace ETHotfix
{
    public class VipInfoNewController : VipInfoController
    {
        [UIFieldInit("FirstLineContent")]
        public RectTransform firstLineContent;
        [UIFieldInit("SecondLineContent")]
        public RectTransform secondLineContent;

        protected override void PlayerManager_OnVipLevelUpdate()
        {
            base.PlayerManager_OnVipLevelUpdate();
            LayoutRebuilder.ForceRebuildLayoutImmediate(firstLineContent);
            LayoutRebuilder.ForceRebuildLayoutImmediate(secondLineContent);
        }

    }
}

