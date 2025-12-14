using ETHotfix.GameManager;
using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class WishView_ItemSelector : UIControllerBase
    {
        [UIFieldInit("LeftItem")]
        public ETHotfix.WishWellView_ItemWishItem LeftItem;
        [UIFieldInit("RightItem")]
        public ETHotfix.WishWellView_ItemWishItem RightItem;
        [UIFieldInit("CenterItem")]
        public ETHotfix.WishWellView_ItemWishItem CenterItem;
        [UIFieldInit("Animation")]
        public Animation AnimationController;
        [UIFieldInit("Animation")]
        public Image GuangQuan;
        [UIFieldInit("effectSelect")]
        public GameObject effectSelect;
        [UIFieldInit("dragRegion")]
        public SimpleRaycast dragRegion;
        [UIFieldInit("Taizi")]
        public Transform Taizi;

        private readonly static string TURNRIGHT_CLIP = "ui_xuyuanchi_you_02";
        private readonly static string TURNLEFT_CLIP = "ui_xuyuanchi_zuo_01";

        private Dictionary<WishWellView_ItemWishItem, Vector3> defaultPositions = new Dictionary<WishWellView_ItemWishItem, Vector3>();
        private Dictionary<WishWellView_ItemWishItem, Vector3> defaultScale = new Dictionary<WishWellView_ItemWishItem, Vector3>();
        private Dictionary<WishWellView_ItemWishItem, float> defaultAlpha = new Dictionary<WishWellView_ItemWishItem, float>();

        protected override void OnAwake()
        {
            dragRegion.AddListener(EventTriggerType.EndDrag, OnEndDrag);
            dragRegion.AddListener(EventTriggerType.BeginDrag, OnBeginDrag);

            LeftItem.OnClick += OnClickItem;
            RightItem.OnClick += OnClickItem;
            CenterItem.OnClick += OnClickItem;

            defaultPositions.Add(LeftItem, LeftItem.gameObject.transform.localPosition);
            defaultPositions.Add(RightItem, RightItem.gameObject.transform.localPosition);
            defaultPositions.Add(CenterItem, CenterItem.gameObject.transform.localPosition);
            defaultScale.Add(LeftItem, LeftItem.gameObject.transform.localScale);
            defaultScale.Add(RightItem, RightItem.gameObject.transform.localScale);
            defaultScale.Add(CenterItem, CenterItem.gameObject.transform.localScale);
            defaultAlpha.Add(LeftItem, LeftItem.canvas.alpha);
            defaultAlpha.Add(RightItem, RightItem.canvas.alpha);
            defaultAlpha.Add(CenterItem, CenterItem.canvas.alpha);

            AnimationController.GetClip(TURNRIGHT_CLIP).AddPlayEndEvent();
            AnimationController.GetClip(TURNLEFT_CLIP).AddPlayEndEvent();
            AnimationController.AddAnimationEventUtil().PlayeEnd = OnPlayEnd;
            AnimationController.enabled = false;
            AnimationController.enabled = true;
        }

        private Vector2 dragPosition;
        private float dragTime;
        private void OnBeginDrag(BaseEventData obj)
        {
            if (obj is PointerEventData pointer)
            {
                dragPosition = pointer.position;
                dragTime = Time.time;
            }
        }

        private void OnEndDrag(BaseEventData obj)
        {
            if (obj is PointerEventData pointer)
            {
                if (Time.time - dragTime < 1f)
                {
                    var deltaX = pointer.position.x - dragPosition.x;
                    if (deltaX < 0)
                        OnClickItem(WishWellView_ItemWishItem.PosEnum.Right, null);
                    else if (deltaX > 0)
                        OnClickItem(WishWellView_ItemWishItem.PosEnum.Left, null);
                }
            }
        }

        public void ResetState()
        {
            //还原位置,缩放，透明度
            foreach (var item in defaultPositions.Keys)
            {
                var localPos = defaultPositions[item];
                var scale = defaultScale[item];
                var alpha = defaultAlpha[item];
                item.gameObject.transform.localPosition = localPos;
                item.gameObject.transform.localScale = scale;
                item.canvas.alpha = alpha;
            }

            CenterItem.gameObject.transform.SetSiblingIndex(5);
            Taizi.gameObject.transform.SetSiblingIndex(4);
            RightItem.gameObject.transform.SetSiblingIndex(3);
            LeftItem.gameObject.transform.SetSiblingIndex(2);

            GuangQuan.SetAlpha(1);
            effectSelect.SetActiveEx(true);
        }

        private async void OnPlayEnd(string animationName)
        {
            await Awaiters.NextFrame;
            ResetState();

            var left = LeftItem.DataContext;
            var center = CenterItem.DataContext;
            var right = RightItem.DataContext;

            //重新计算三个愿望的内容
            if (animationName == TURNRIGHT_CLIP)
            {
                SetCenterItem(left);
                SetRightItem(center);
                SetLeftItem(right);
            }
            else if (animationName == TURNLEFT_CLIP)
            {
                SetCenterItem(right);
                SetRightItem(left);
                SetLeftItem(center);
            }
        }

        private void OnClickItem(WishWellView_ItemWishItem.PosEnum pos, WishWellView_ItemWishItem item)
        {
            if (pos == WishWellView_ItemWishItem.PosEnum.Left)
            {
                effectSelect.SetActiveEx(false);
                AnimationController.Play("ui_xuyuanchi_you_02");

                CenterItem.gameObject.transform.SetSiblingIndex(5);
                LeftItem.gameObject.transform.SetSiblingIndex(4);
                Taizi.gameObject.transform.SetSiblingIndex(3);
                RightItem.gameObject.transform.SetSiblingIndex(2);
            }
            else if (pos == WishWellView_ItemWishItem.PosEnum.Right)
            {
                effectSelect.SetActiveEx(false);
                AnimationController.Play("ui_xuyuanchi_zuo_01");

                CenterItem.gameObject.transform.SetSiblingIndex(5);
                RightItem.gameObject.transform.SetSiblingIndex(4);
                Taizi.gameObject.transform.SetSiblingIndex(3);
                LeftItem.gameObject.transform.SetSiblingIndex(2);
            }
            else
            {
                if (item.DataContext.IsShowTreasure)
                {
                    TreasureChestFloatTipView.PopTreasureChest(Input.mousePosition, TextAnchor.UpperCenter, Vector2.zero, item.DataContext.Id);
                }
                else
                {
                    FloatTipView.PopText(Input.mousePosition, TextAnchor.UpperCenter, Vector2.zero, item.DataContext.TipId, item.DataContext.TipTitleId);
                }
            }
        }

        public RewardView CurrentSelect { get; private set; }

        public void SetLeftItem(RewardView item)
        {
            if (item == null)
                LeftItem.gameObject.SetActiveEx(false);
            else
            {
                LeftItem.gameObject.SetActiveEx(true);
                LeftItem.SetData(item);
            }
        }

        public void SetRightItem(RewardView item)
        {
            if (item == null)
                RightItem.gameObject.SetActiveEx(false);
            else
            {
                RightItem.gameObject.SetActiveEx(true);
                RightItem.SetData(item);
            }
        }

        public void SetCenterItem(RewardView item)
        {
            if (item == null)
                CenterItem.gameObject.SetActiveEx(false);
            else
            {
                CenterItem.gameObject.SetActiveEx(true);
                CenterItem.SetData(item);
            }

            CurrentSelect = item;
        }

        public async ETTask PlayAbsorAnimation()
        {
            GuangQuan.gameObject.SetActiveEx(false);
            AnimationController.Play("ui_xuyuanchi_xz_01");
            await Awaiters.Until(() => !AnimationController.isPlaying);
        }
    }
}
