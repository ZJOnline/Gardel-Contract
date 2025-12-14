using UnityEngine;

namespace ETHotfix
{
    public partial class NewbeeUI_FocusEnemyBase : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("FocusNode")]
        public GameObject FocusNode;

        private Vector2 m_offset;

        private long? effectInstanceId;

        public void FocuseEnemyBase(Vector2 offset, int effectId, float pointAngle)
        {
            m_offset = offset;
            FocusNode.transform.localEulerAngles = new Vector3(0, 0, pointAngle);

            //敌方基地增加特效
            effectInstanceId = GameDocument.Instance.FightManager.PlayEffectOnEnemeyBasement(effectId);

            UpdateFocusPosition();
        }

        private void UpdateFocusPosition()
        {
            var pos = FightViewer.FightCamera.WorldToScreenPoint(GameDocument.Instance.FightManager.GetEnemyBasementPos());
            pos = GameDocument.Instance.UIManager.UICamera.ScreenToWorldPoint(pos);
            FocusNode.transform.position = new Vector3(pos.x, pos.y, FocusNode.transform.position.z);
            FocusNode.transform.localPosition += (Vector3)m_offset;
        }

        public void OnUpdate()
        {
            UpdateFocusPosition();
        }

        protected override void OnHide()
        {
            if (effectInstanceId.HasValue)
            {
                GameDocument.Instance.FightManager.RemoveEffect(effectInstanceId.Value);
            }
        }
    }
}
