using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetEscapeActivityView_PetHead : UIControllerBase
    {
        [UIFieldInit("DragRegion")]
        public SimpleRaycast DragRegion;
        [UIFieldInit("headActionZone")]
        public UnityEngine.GameObject headActionZone;
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public CImage AvatarIcon_CircleImageControl_Image;
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public CircleImageSetter AvatarIcon_CircleImageControl_CircleImageSetter;
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public ETHotfix.AvatarIcon_CircleImageControl AvatarIcon_CircleImageControl_AvatarIcon_CircleImageControl;



        RectTransform headActionZoneTrans;
        RectTransform targetTrans;
        Vector2 offset;

        public EscapeBoxCollider BoxCollider;
        protected override void OnAwake()
        {
            DragRegion.AddListener(EventTriggerType.Drag, Drag);
            DragRegion.AddListener(EventTriggerType.PointerDown, OnPointerDown);
            if (gameObject.transform is RectTransform transform)
            {
                BoxCollider = new EscapeBoxCollider(transform, transform.sizeDelta);
            }
            headActionZoneTrans = headActionZone.transform as RectTransform;
            targetTrans = gameObject.transform as RectTransform;
        }

        private void OnPointerDown(BaseEventData obj)
        {
            if (obj is PointerEventData pointer)
            {
                var worldPos = GameDocument.Instance.UIManager.ScreenToWorldPos(pointer.position);
                offset = (Vector2)worldPos - (Vector2)gameObject.transform.position;
            }
        }
        private void Drag(BaseEventData obj)
        {
            if (obj is PointerEventData pointer)
            {
                var worldPos = GameDocument.Instance.UIManager.ScreenToWorldPos(pointer.position);
                Vector2 pos = (Vector2)worldPos - offset;
                gameObject.transform.position = new Vector3(pos.x, pos.y, gameObject.transform.position.z);
                float x = targetTrans.localPosition.x;
                float y = targetTrans.localPosition.y;
                if (targetTrans.localPosition.x + targetTrans.rect.xMax >= headActionZoneTrans.localPosition.x + headActionZoneTrans.rect.xMax)
                {
                    x = headActionZoneTrans.localPosition.x + headActionZoneTrans.rect.xMax - targetTrans.rect.xMax;
                }
                else if (targetTrans.localPosition.x + targetTrans.rect.xMin <= headActionZoneTrans.localPosition.x + headActionZoneTrans.rect.xMin)
                {
                    x = headActionZoneTrans.localPosition.x + headActionZoneTrans.rect.xMin - targetTrans.rect.xMin;
                }

                if (targetTrans.localPosition.y + targetTrans.rect.yMax >= headActionZoneTrans.localPosition.y + headActionZoneTrans.rect.yMax)
                {
                    y = headActionZoneTrans.localPosition.y + headActionZoneTrans.rect.yMax - targetTrans.rect.yMax;
                }
                else if (targetTrans.localPosition.y + targetTrans.rect.yMin <= headActionZoneTrans.localPosition.y + headActionZoneTrans.rect.yMin)
                {
                    y = headActionZoneTrans.localPosition.y + headActionZoneTrans.rect.yMin - targetTrans.rect.yMin;
                }
                if (x != targetTrans.localPosition.x || y != targetTrans.localPosition.y)
                {
                    targetTrans.localPosition = new Vector3(x, y, 0);
                }
            }

        }

        protected override void OnShow()
        {
            var m_data = GameDocument.Instance.PlayerManager;
            var avatarId = m_data.AvatarId;
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Head>()["id"][avatarId];
            string avatarRes = conf != null ? conf.icon : null;
            AvatarIcon_CircleImageControl_AvatarIcon_CircleImageControl.SetIcon(avatarRes);
        }
    }
}
