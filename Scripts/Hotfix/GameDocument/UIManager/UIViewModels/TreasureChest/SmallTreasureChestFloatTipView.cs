using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.GameManager;
using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("SmallTreasureChestFloatTipView", EnumUIType.Window)]
    public partial class SmallTreasureChestFloatTipView : UIViewModelBase, IUIUpdator
    {
        private int popupFrame;
        private TweenerCore<Vector2, Vector2, VectorOptions> moveAni;
        private PointerEventData mPointerEventData;
        private List<RaycastResult> raycastResults;

        public override bool Topmonst => true;

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Mask.Visible = false;
            TreasureChestNode.gameObject.SetActive(false);
        }
        protected override void OnHide()
        {

        }
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        /// <summary>
        /// 宝箱提示
        /// </summary>
        /// <param name="screenPos"></param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="skillId"></param>
        /// <param name="petStar"></param>
        public static void PopTreasureChest(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id)
        {
            GameDocument.Instance.UIManager.ShowUI<SmallTreasureChestFloatTipView>().SetTip(screenPos, aligment, offset, id);
        }
        public void SetTip(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            PopTreasureChestTip(screenPos, pivot, offset, () => SetData(id));
        }
        public void SetData(int id)
        {
            var item = GameDocument.Instance.BagManager.GetTreasureChestItem(id);
            if (item == null)
            {
                Debug.LogError($"id:{id} 不是宝箱");
            }
            else
            {
                List<TreasureChestShowItemData> list = item.GetShowAwards();
                smallChest_TreasureChestInfoItem.Show();
                smallChest_TreasureChestInfoItem.SetData(item.IsChooesAward, list, item.item.useneedlv, GameDocument.Instance.StrLib[item.item.name]);
            }
        }
        public void SetData(List<TreasureChestShowItemData> list, int useneedlv)
        {
            smallChest_TreasureChestInfoItem.Show();
            smallChest_TreasureChestInfoItem.SetData(false, list, useneedlv, null);
        }
        /// <summary>
        /// 宝箱提示
        /// </summary>
        /// <param name="screenPos"></param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="skillId"></param>
        /// <param name="petStar"></param>
        public static void PopTreasureChest(Vector3 screenPos, TextAnchor aligment, Vector2 offset, List<GameManager.TreasureChestShowItemData> list, int needUseLvl)
        {
            GameDocument.Instance.UIManager.ShowUI<SmallTreasureChestFloatTipView>().SetTip(screenPos, aligment, offset, list, needUseLvl);
        }
        public void SetTip(Vector3 screenPos, TextAnchor aligment, Vector2 offset, List<GameManager.TreasureChestShowItemData> list, int needUseLvl)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            PopTreasureChestTip(screenPos, pivot, offset, () => SetData(list, needUseLvl));
        }

        public void PopTreasureChestTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, System.Action setData)
        {
            var contentRect = TreasureChestNode.gameObject.transform as RectTransform;
            bool needAnimation = TreasureChestNode.gameObject.activeSelf;

            TreasureChestNode.gameObject.SetActive(true);
            setData?.Invoke();
            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);

            popupFrame = Time.frameCount;


            contentRect.gameObject.SetActive(true);

            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            var startpos = contentRect.anchoredPosition;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
            var endPos = contentRect.anchoredPosition;

            if (moveAni != null)
            {
                moveAni.Kill();
                moveAni = null;
            }
            if (needAnimation)
            {
                contentRect.anchoredPosition = startpos;
                moveAni = ILDotween.To(
                    () => contentRect.anchoredPosition,
                    (value) => contentRect.anchoredPosition = value,
                    endPos,
                    0.2f).SetEase(Ease.InOutQuart);
            }
        }
        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    CommonTools.RayCastAll(mPointerEventData, ref raycastResults);

                    if (raycastResults.Count == 0)
                    {
                        TreasureChestNode.gameObject.SetActive(false);
                    }
                    else
                    {
                        for (int i = 0; i < raycastResults.Count; i++)
                        {
                            if (raycastResults[i].gameObject == TreasureChestNode.gameObject)
                            {
                                return;
                            }
                        }
                        TreasureChestNode.gameObject.SetActive(false);
                    }
                }


            }
        }
    }
}
