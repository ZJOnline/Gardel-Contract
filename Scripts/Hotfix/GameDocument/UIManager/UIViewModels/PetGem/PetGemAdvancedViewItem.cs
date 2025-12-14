using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections;

namespace ETHotfix
{

    public interface IPetGemAdvancedItemDataContext
    {
        PetGemInfo petgeminfo { get; }

        bool select { get; set; }

        bool ismaterial { get; set; }

        bool isLock { get; set; }
    }
    public class PetGemAdvancedData : IPetGemAdvancedItemDataContext
    {
        public System.Action Action;
        public bool select { get; set; }

        public PetGemInfo petgeminfo { get; set; }
        public bool ismaterial { get; set; }
        public bool isLock { get; set; }
    }

    public class PetGemAdvancedViewItem : UIControllerBase, ILoopListItem<PetGemAdvancedData>
    {
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;
        [UIFieldInit("selectNode")]
        public UnityEngine.UI.Image selectNode;
        [UIFieldInit("Lock")]
        public UnityEngine.UI.Image Lock;
        [UIFieldInit("materialNode")]
        public UnityEngine.UI.Image materialNode;
        [UIFieldInit("Effect")]
        public UnityEngine.GameObject Effect;
        [UIFieldInit("petGemItem")]
        public UnityEngine.CanvasGroup petGemItem_CanvasGroup;
 



        public Action<PetGemAdvancedViewItem> clickAction;

        private bool isSelect;
        public bool IsSelect
        {
            get
            {
                return isSelect;
            }
            set
            {
                isSelect = value;
                selectNode.gameObject.SetActive(isSelect);
            }
        }
        protected override void OnAwake()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<PetGemAdvancedNewView>();
            if (view != null)
            {
                view.OnSelectItemChanged += OnRefreshSelection;
            }
            petGemItem.clickAction = (it) =>
            {
                clickAction?.Invoke(this);
            };
        }

        protected override void OnDispose()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<PetGemAdvancedNewView>();
            if (view != null)
            {
                view.OnSelectItemChanged -= OnRefreshSelection;
            }
        }

        private void OnRefreshSelection(PetGemAdvancedData selectData, PetGemAdvancedData materialData)
        {
            if (CurData != null)
            {
                IsSelect = CurData.select;
                materialNode.gameObject.SetActive(CurData.ismaterial);
                petGemItem_CanvasGroup.alpha = CurData.ismaterial ? 0.5f : 1f;
                Lock.gameObject.SetActive(CurData.isLock);
                petGemItem.SetData(CurData.petgeminfo);
            }

        }

        public PetGemAdvancedData CurData;
        public void SetData(PetGemAdvancedData data)
        {
            if (CurData != null && CurData.Action != null)
                CurData.Action -= OnAction;
            CurData = data;
            if (CurData != null)
            {
                CurData.Action += OnAction;
            }

            if (data != null)
            {
                petGemItem.gameObject.SetActive(true);
                petGemItem.SetData(data.petgeminfo);
                IsSelect = data.select;
                materialNode.gameObject.SetActive(data.ismaterial);
                Lock.gameObject.SetActive(data.isLock);
                //comRedPoint.SetPoint(RedTreeNodeName.PETGEMUPSTARITEM_LEAF, data.petgeminfo.Id);
                petGemItem_CanvasGroup.alpha = data.ismaterial? 0.5f:1f;
            }
            else
            {
                petGemItem.gameObject.SetActive(false);
                selectNode.gameObject.SetActive(false);
                Lock.gameObject.SetActive(false);
                materialNode.gameObject.SetActive(false);
                comRedPoint.Rest();
            }
        }

        public void OnAction()
        { PlayEffectTip(); }

        Coroutine coroutine;
        public void PlayEffectTip()
        {
            if (gameObject.activeInHierarchy)
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                coroutine = StartCoroutine(PlayeEffectIE());
            }
        }
        float effectTime = 0.3f;
        IEnumerator PlayeEffectIE()
        {
            Effect.SetActive(true);
            yield return new WaitForSeconds(effectTime);
            Effect.SetActive(false);
            coroutine = null;
        }
    }
}
