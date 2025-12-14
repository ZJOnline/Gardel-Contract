using ETModel;
using ETModel.Proto;
using GameClass;
using UnityEngine;
namespace GameClass
{
    public class GuardMonsterViewer : MistCommonViewer
    {
        [SerializeField]
        private Transform TowardNode;
        [SerializeField]
        private GameObject GuardRange;
        [SerializeField]
        private Collider2D PolygonCollider;
        private GuardMonsterUnit _guardMonsterUnit;
        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _guardMonsterUnit = dataContext as GuardMonsterUnit;
            _guardMonsterUnit.OnPropertyChangedEvent += DataContext_OnPropertyChangedEvent;
            RefreshGuardRangeVisible();
        }

        protected override void OnDispose()
        {
            _guardMonsterUnit.OnPropertyChangedEvent -= DataContext_OnPropertyChangedEvent;
            _guardMonsterUnit = null;
            base.OnDispose();
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            UpdateToward();
        }

        protected override void InitCollider()
        {
            Collider = PolygonCollider;
        }

        private void UpdateToward()
        {
            var toward = _guardMonsterUnit.Toward;
            if (toward != Vector2.zero)
            {
                var temp = TowardNode.eulerAngles;
                temp.z = Vector2.SignedAngle(Vector2.right, toward);
                TowardNode.eulerAngles = temp;
            }
        }

        private void DataContext_OnPropertyChangedEvent(MistUnitPropTypeEnum propType, long oldValue, long newValue)
        {
            if (propType == MistUnitPropTypeEnum.MuptGuardMonsterArrestingFlag)
            {
                RefreshGuardRangeVisible();
            }
        }

        private void RefreshGuardRangeVisible()
        {
            GuardRange.gameObject.SetActive(!_guardMonsterUnit.IsArresting);
        }
    }
}