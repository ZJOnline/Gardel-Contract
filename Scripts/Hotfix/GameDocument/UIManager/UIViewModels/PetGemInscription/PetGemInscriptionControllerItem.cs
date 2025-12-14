using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PetGemInscriptionControllerItem : UIControllerBase, ILoopListItem<IInscriptiontemDataContext>
    {
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("PetGemInscriptionItem")]
        public ETHotfix.PetGemInscriptionItem PetGemInscriptionItem;
        [UIFieldInit("Less_Btn")]
        public CImage Less_Btn_Image;
        [UIFieldInit("Less_Btn")]
        public ButtonEx Less_Btn_ButtonEx;
        [UIFieldInit("Item_Btn")]
        public ButtonEx Item_Btn_ButtonEx;
        [UIFieldInit("Item_Btn")]
        public SimpleRaycast Item_Btn_SimpleRaycast;
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        [UIFieldInit("Lock")]
        public CImage Lock;
        [UIFieldInit("Info")]
        public UnityEngine.GameObject Info;


        public Action<PetGemInscriptionControllerItem> LessAction;
        public Action<PetGemInscriptionControllerItem> AddAction;

        public IInscriptiontemDataContext CurData;

        private bool isSelect;
        private int iRarity;
        public bool IsSelect
        {
            get
            {
                return isSelect;
            }
            set
            {
                isSelect = value;
                Less_Btn_ButtonEx.gameObject.SetActive(isSelect);
            }
        }
        protected override void OnAwake()
        {
            Item_Btn_ButtonEx.onClick.Add(() =>
            {
                AddAction?.Invoke(this);
            });

            Less_Btn_ButtonEx.onClick.Add(() =>
            {
                LessAction?.Invoke(this);
            });
            EventManager.Regist(HotfixEventId.OnSelectInscriptionAction, OnSelectInscriptInfo);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.OnSelectInscriptionAction, OnSelectInscriptInfo);
        }

        public void OnSelectInscriptInfo(object rarity)
        {
            if (rarity is int iRarity)
            {
                this.iRarity = iRarity;
                if (CurData != null && Lock != null)
                    Lock.gameObject.SetActive(iRarity != 0 && CurData.info.Cfg.rarity != iRarity);
            }
        }
        public void SetData(IInscriptiontemDataContext data)
        {
            Info.SetActive(data != null);
            if (data!=null)
            {
                if (Lock != null)
                {
                    Lock.gameObject.SetActive(false);
                }
                if (CurData != null)
                {
                    data.OnDataUpdated -= Info_OnDataUpdated;
                }
                if (data != null)
                {
                    data.OnDataUpdated += Info_OnDataUpdated;
                }
                CurData = data;
                Info_OnDataUpdated();
            }
        }

        private void Info_OnDataUpdated()
        {
            if (CurData.info != null)
            {
                PetGemInscriptionItem.gameObject.SetActive(true);
                PetGemInscriptionItem.SetData(CurData.info);
                if (Name != null)
                    Name.text = GameDocument.Instance.StrLib[CurData.info.Cfg.name];
                if (Desc != null)
                    Desc.text = GameDocument.Instance.StrLib[CurData.info.Cfg.desc];
                IsSelect = CurData.select;
                Num_LocalizationText.text = CurData.info.Number.ColorBySelfCon(1);
                OnSelectInscriptInfo(iRarity);
            }
        }

        protected override void OnHide()
        {
            if (CurData != null)
            {
                CurData.OnDataUpdated -= Info_OnDataUpdated;
            }
        }

    }
}
