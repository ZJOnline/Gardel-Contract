using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class FeatViewToggle : UIControllerBase, IUIPool<CommToggleData>
    {
        [UIFieldInit("toggle")]
        public UnityEngine.UI.Toggle toggle_Toggle;
        [UIFieldInit("toggle")]
        public ETHotfix.CommToggle toggle_CommToggle;
        [UIFieldInit("toggle")]
        public ToggleAudioPlayer toggle_ToggleAudioPlayer;
        [UIFieldInit("toggle")]
        public SimpleRaycast toggle_SimpleRaycast;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        public void PoolSetData(CommToggleData data)
        {
            toggle_CommToggle.PoolSetData(data);
            if (data.parameter is FeatInfo mfeatInfo)
                comRedPoint.SetPoint(RedTreeNodeName.FEATMISSIONCANCLAIMREWARD_LEAF, mfeatInfo.FeatType.ToString());
        }
        public void SetAction(Action<object, bool> ChoesAction)
        {
            toggle_CommToggle.ChoesAction = ChoesAction;
        }
        internal void ChoesIt()
        {
            toggle_CommToggle.ChoesIt();
        }
    }
}
