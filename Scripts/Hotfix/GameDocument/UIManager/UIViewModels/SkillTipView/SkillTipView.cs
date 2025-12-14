/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/2/16 16:55:21
* 文件名：SkillTipView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 技能浮动tips
    /// </summary>
    [UIViewModel("SkillTipView", EnumUIType.Window)]
    public partial class SkillTipView : UIViewModelBase, IUIUpdator
    {
        private int popupFrame;
        private TweenerCore<Vector2, Vector2, VectorOptions> moveAni;
        public override bool Topmonst => true;
        private RectTransform SmallSkillNode_ImageTran;
        private RectTransform bigSkillNode_ImageTran;
        List<RaycastResult> raycastResults = new List<RaycastResult>();
        private PointerEventData mPointerEventData;
        public bool IsShowTip => bigSkillNode_Image.gameObject.activeInHierarchy || SmallSkillNode_Image.gameObject.activeInHierarchy;

        Vector2 startpos;
        RectTransform contentRect;

        Vector3 pos;
        Vector2 pivot;
        Vector2 offset;
        bool needAnimation;

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Mask.Visible = false;
            SmallSkillNode_ImageTran = SmallSkillNode_Image.rectTransform;
            bigSkillNode_ImageTran = bigSkillNode_Image.rectTransform;
            AutoHeightTipControl.EndUpdateSize += OnEndUpdate;
        }

        private void OnEndUpdate(bool obj)
        {
            if (obj)
            {
                UpdatePos(bigSkillNode_ImageTran, pivot, pos, offset);
            }
            else
            {
                UpdatePos(SmallSkillNode_ImageTran, pivot, pos, offset);
            }
        }

        protected override void OnHide()
        {
            bigSkillNode_Image.gameObject.SetActive(false);
            SmallSkillNode_ImageTran.gameObject.SetActive(false);
        }
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        public static void PopSkill(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int skillId, int petLvl, int evolveLv)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            GameDocument.Instance.UIManager.ShowUI<SkillTipView>().PopupSkillTip(screenPos, pivot, offset, skillId, petLvl, evolveLv);
        }


        private void UpdatePos(UnityEngine.RectTransform contentRect, Vector2 pivot, Vector3 pos, Vector2 offset)
        {
            contentRect.gameObject.SetActive(true);
            this.contentRect = contentRect;
            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            if (!needAnimation)
            {
                startpos = contentRect.anchoredPosition;
            }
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
                    0.2f).SetEase(Ease.InOutQuart).OnComplete(OnComplete);
            }
            else
            {
                OnComplete();
            }
        }

        private void OnComplete()
        {
            startpos = contentRect.anchoredPosition;
        }
        public void PopupSkillTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, int skillId, int petLvl, int evolveLv)
        {
            popupFrame = Time.frameCount;

            pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);
            needAnimation = IsShowTip;

            AutoHeightTipControl.StartChangeSize();
            SmallSkillNode_SkillViewItem.SetSkill(skillId, petLvl, evolveLv);
            bigSkillNode_SkillViewItem.SetSkill(skillId, petLvl, evolveLv);

            this.pivot = pivot;
            this.offset = offset;
        }



        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    CommonTools.RayCastAll(mPointerEventData,ref raycastResults);

                    if (raycastResults.Count == 0)
                    {
                        SmallSkillNode_Image.gameObject.SetActive(false);
                        bigSkillNode_Image.gameObject.SetActive(false);
                    }
                    else
                    {
                        var pointerEnter = raycastResults[0].gameObject;
                        if ((pointerEnter != smallRaycast.gameObject && pointerEnter != bigRaycast.gameObject))
                        {
                            SmallSkillNode_Image.gameObject.SetActive(false);
                            bigSkillNode_Image.gameObject.SetActive(false);
                        }
                    }

                }
            }
        }
    }
}