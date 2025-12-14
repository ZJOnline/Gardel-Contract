using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;
using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.UI;

namespace ETHotfix
{

    public partial class NewbeeUI_DragSkill : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("Text")]
        public Text Text;
        [UIFieldInit("TextBg")]
        public Image TextBg;
        [UIFieldInit("MaskNode")]
        public CanvasGroup MaskNode;
        [UIFieldInit("Hand")]
        public RectTransform Hand;
        [UIFieldInit("Left")]
        public RectTransform Left;
        [UIFieldInit("Right")]
        public RectTransform Right;
        [UIFieldInit("Top")]
        public RectTransform Top;
        [UIFieldInit("Bottom")]
        public RectTransform Bottom;
        [UIFieldInit("arrow")]
        public RectTransform arrow;

        public async static ETTask<(RectTransform startTrans, RectTransform targetSkillItemUIRect, Vector3 targetPosition)>
            CollectDependency_DragSkill(long selectPetIndex, Vector2 offset)
        {
            var petFightUI = await GuideStepBehaviour.GetUIViewModel<PetFightView>();
            UnitPet unitPet = GameDocument.Instance.FightManager.GetPetByPetIndex(selectPetIndex.ToString());
            Vector3 targetPosition = Vector3.zero;
            if (unitPet != null)
                targetPosition = unitPet.Position + (Vector3)offset;
            targetPosition = FightViewer.FightCamera.WorldToScreenPoint(targetPosition);
            targetPosition = (Vector2)GameDocument.Instance.UIManager.UICamera.ScreenToWorldPoint(targetPosition);
            PetFight_SkillItem targetSkillItemUI = null;
            await new WaitUntil(() =>
            {
                foreach (var skillItemUI in petFightUI.SkillItemList_PetFight_SkillItem)
                {
                    if (skillItemUI.Context != null)
                    {
                        targetSkillItemUI = skillItemUI;
                        return true;
                    }
                }

                return false;
            });

            var startTrans = targetSkillItemUI.gameObject.transform as RectTransform;

            return (startTrans, startTrans, targetPosition);
        }


        Vector2 ScreenRect => (MaskNode.transform as RectTransform).rect.size;
        RectTransform Target;
        private TweenerCore<Vector3, Vector3, VectorOptions> m_dotween;

        public void BeginDragGuide(
            RectTransform target,
            int describId,
            Vector2 describOffset,
            Vector2 handStartPos,
            Vector2 HandOverPos,
            float maskAlpha = 0.5f
            )
        {
            m_dotween?.Kill();
            m_dotween = null;

            Target = target;

            TextBg.gameObject.SetActive(describId > 0);
            if (describId > 0)
            {
                //…Ë÷√Œƒ±æ
                Text.text = GameDocument.Instance.StrLib[describId];
                TextBg.rectTransform.anchoredPosition = describOffset;
            }
            //…Ë÷√√…∞Ê
            MaskNode.alpha = maskAlpha;
            //…Ë÷√√…∞Ê∑∂Œß
            UpdateMaskPosition();

            Hand.position = new Vector3(handStartPos.x, handStartPos.y, Hand.position.z);
            Hand.anchoredPosition3D = Hand.anchoredPosition;
            arrow.anchoredPosition = Hand.anchoredPosition;
            m_dotween = ILDotween.To(
                () => Hand.position,
                (value) => Hand.position = new Vector3(value.x, value.y, Hand.position.z),
                (Vector3)HandOverPos,
                2f
            ).SetLoops(-1, LoopType.Restart).SetUpdate(true);
        }

        protected override void OnHide()
        {
            m_dotween?.Kill();
            m_dotween = null;
            GameDocument.Instance.FightManager.HideBattleRegion();
        }

        private void UpdateMaskPosition()
        {
            if (Target != null && Target.gameObject.activeInHierarchy)
            {
                //…Ë÷√√…∞Ê∑∂Œß
                var targetWidth = Target.rect.width;
                var targetHeight = Target.rect.height;
                var pos = gameObject.transform.InverseTransformPoint(Target.position);
                var screenPos = (Vector2)pos + ScreenRect / 2;
                float left = screenPos.x - targetWidth / 2f;
                float right = ScreenRect.x - (screenPos.x + targetWidth / 2f);
                float bottom = screenPos.y - targetHeight / 2f;
                float top = ScreenRect.y - (screenPos.y + targetHeight / 2f);
                var fixPivot = (Target.pivot - Vector2.one * 0.5f);
                left -= fixPivot.x * targetWidth; right += fixPivot.x * targetWidth;
                bottom -= fixPivot.y * targetHeight; top += fixPivot.y * targetHeight;

                Left.sizeDelta = new Vector2(left, Left.sizeDelta.y);
                Right.sizeDelta = new Vector2(right, Right.sizeDelta.y);
                Top.offsetMin = new Vector2(left, Top.offsetMin.y);
                Top.offsetMax = new Vector2(-right, Top.offsetMax.y);
                Top.sizeDelta = new Vector2(Top.sizeDelta.x, top);
                Bottom.offsetMin = new Vector2(left, Bottom.offsetMin.y);
                Bottom.offsetMax = new Vector2(-right, Bottom.offsetMax.y);
                Bottom.sizeDelta = new Vector2(Top.sizeDelta.x, bottom);
            }
        }

        public void OnUpdate()
        {
            UpdateMaskPosition();
        }

        public void SetBattleRegion(float XOffset, Color battleRegionColor, float battleRegionWidth)
        {
            GameDocument.Instance.FightManager.ShowBattleRegion(XOffset, battleRegionWidth, battleRegionColor);
        }
    }
}
