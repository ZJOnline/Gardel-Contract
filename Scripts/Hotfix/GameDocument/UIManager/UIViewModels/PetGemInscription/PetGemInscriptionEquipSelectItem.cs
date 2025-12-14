using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PetGemInscriptionEquipSelectItem : UIControllerBase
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
        [UIFieldInit("lockNode")]
        public CImage lockNode;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;

        private int index;

        public Action<PetGemInscriptionEquipSelectItem> action;

        public InscriptionInfo CurInfo;

        public InscriptionSlot inscriptionSlot;
        public int Index { get => index; }

        protected override void OnAwake()
        {
            Less_Btn_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke(this);
            });
        }
        public PetGemInscriptionEquipSelectItem RestListenr()
        {
            CurInfo = null;
            action = null;
            return this;
        }
        public void SetData(InscriptionSlot info, int iIndex)
        {
            CurInfo = null;
            inscriptionSlot = info;
            index = iIndex;
            emptyNode.gameObject.SetActive(false);
            ItemNode.gameObject.SetActive(false);
            lockNode.gameObject.SetActive(info.IsOpen == false);
            if (info.IsOpen)
            {
                PetGemInscriptionItem.gameObject.SetActive(false);
                emptyNode.gameObject.SetActive(string.IsNullOrEmpty(info.InsId));
                ItemNode.gameObject.SetActive(!string.IsNullOrEmpty(info.InsId));
                Less_Btn_ButtonEx.gameObject.SetActive(!string.IsNullOrEmpty(info.InsId));
                if (!string.IsNullOrEmpty(info.InsId))
                {
                    if (GameDocument.Instance.PetGemInscriptionManager.EquippedInfo.ContainsKey(info.InsId))
                    {
                        CurInfo = GameDocument.Instance.PetGemInscriptionManager.EquippedInfo[info.InsId];
                        PetGemInscriptionItem.gameObject.SetActive(true);
                        PetGemInscriptionItem.SetData(CurInfo);
                    }
                }
            }
            else
            {
                LocalText.text = info.Tips;
            }

        }
        public void SetData(InscriptionInfo info)
        {
            CurInfo = info;
            emptyNode.gameObject.SetActive(info == null);
            ItemNode.gameObject.SetActive(info != null);
            Less_Btn_ButtonEx.gameObject.SetActive(info != null);
            if (info != null)
            {
                PetGemInscriptionItem.gameObject.SetActive(true);
                PetGemInscriptionItem.SetData(info);
            }
        }
    }
}
