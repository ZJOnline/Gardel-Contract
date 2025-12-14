using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PetGemInscriptionSelectItem : UIControllerBase
    {
        [UIFieldInit("emptyNode")]
        public GameObject emptyNode;
        [UIFieldInit("ItemNode")]
        public UnityEngine.GameObject ItemNode;
        [UIFieldInit("PetGemInscriptionItem")]
        public ETHotfix.PetGemInscriptionItem PetGemInscriptionItem;
        [UIFieldInit("Less_Btn")]
        public CImage Less_Btn_Image;
        [UIFieldInit("Less_Btn")]
        public ButtonEx Less_Btn_ButtonEx;
        [UIFieldInit("Lock")]
        public CImage Lock;

        private int index;

        public Action<PetGemInscriptionSelectItem> action;

        public InscriptionInfo CurInfo;
        private bool isLock;
        public int Index { get => index; }
        public bool IsLock { get => isLock; }

        protected override void OnAwake()
        {
            Less_Btn_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke(this);
            });
            EventManager.Regist(HotfixEventId.OnSelectInscriptionAction, OnSelectInscriptInfo);
        }
        public PetGemInscriptionSelectItem RestListenr()
        {
            CurInfo = null;
            action = null;
            return this;
        }

        public void SetData(InscriptionInfo info, int iIndex)
        {
            index = iIndex;
            CurInfo = info;
            emptyNode.gameObject.SetActive(info == null);
            ItemNode.gameObject.SetActive(info != null);
            Less_Btn_ButtonEx.gameObject.SetActive(info != null);
            if (info != null)
            {
                PetGemInscriptionItem.SetData(info);
                Lock.gameObject.SetActive(IsLock);
            }
        }

        private void OnSelectInscriptInfo(object objRarity)
        {
            if (objRarity is int iRarity)
            {
                if (Lock != null)
                    isLock = Index >= 2 && iRarity >= PetGemInscriptionManager.MaxRarity;
              Lock.gameObject.SetActive(isLock);
            }
        }
        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.OnSelectInscriptionAction, OnSelectInscriptInfo);
        }
    }
}
