using ETHotfix;
using ETHotfix.UI;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MistTaskUnitGuider : UIControllerBase, IUIUpdator, IHeedCallUI
    {
        [UIFieldInit("RotateNode")]
        public UnityEngine.GameObject RotateNode;
        [UIFieldInit("DistanceTxt")]
        public UnityEngine.UI.Text DistanceTxt_Text;
        [UIFieldInit("DistanceTxt")]
        public FixRotation DistanceTxt_FixRotation;

        private CinemaCameraUITracker _tracker;
        private Transform _rotateTrans;

        private MistBattleEnvironment _env;
        private MistUnit _guideTarget;

        protected override void OnAwake()
        {
            base.OnAwake();
            _rotateTrans = RotateNode.transform;
            _tracker = RotateNode.AddComponent<CinemaCameraUITracker>();
            _tracker.UICamera = MistBattleEnvironment.UICamera;
            _tracker.worldCamera = MistBattleEnvironment.MistCamera;
        }

        protected override void OnShow()
        {
            base.OnShow();
            _env = MistBattleEnvironment.Instance;
            _tracker.trackTarget = _env.LocalPlayerViewer.transform;
        }

        protected override void OnHide()
        {
            base.OnHide();
            _guideTarget = null;
            _env = null;
        }

        public void SetGuideTarget(MistUnit guideTarget)
        {
            _guideTarget = guideTarget;
        }

        public void OnUpdate()
        {
            if (_guideTarget != null)
            {
                if (_guideTarget.LifeState == ETModel.Proto.LifeStateEnum.LseDead)
                {
                    RotateNode.SetActive(false);
                    return;
                }

                var toward = _guideTarget.UnityPosition - _env.LocalPlayer.UnityPosition;
                var temp = _rotateTrans.localEulerAngles;
                temp.z = Vector2.SignedAngle(Vector2.right, toward);
                _rotateTrans.localEulerAngles = temp;

                var distance = (int)Vector3.Magnitude(toward);
                if (distance >= 5)
                {
                    RotateNode.SetActive(true);
                    DistanceTxt_Text.text = string.Format("{0}M", distance);
                }
                else
                {
                    RotateNode.SetActive(false);
                }
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MistTaskUnitGuider };

        public IPointerClickHandler InterableUI => null;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return heedCallType == EnumHeedCallTypeFlag.MistTaskUnitGuider;
        }
    }
}