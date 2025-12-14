using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PackagePetGemItem : UIControllerBase, ILoopListItem<PetGemInfo>
    {
        [UIFieldInit("name")]
        public UnityEngine.UI.Text name;
        [UIFieldInit("pitchOn")]
        public UnityEngine.UI.Image pitchOn;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;


        public PetGemInfo itemData;
        public Action<PackagePetGemItem> PackagePetGemItemAction;
        public PetGemInfo petGemInfo;
        protected override void OnAwake()
        {
            petGemItem.clickAction = OnClick;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip; ;
        }

        protected override void OnDispose()
        {
            GameDocument.Instance.PetGemManager.OnPetGemUpDate -= PetGemManager_OnPetGemUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
        }
        private void OnClick(PetGemInfo obj)
        {
            if (itemData != null)
            {
                PackagePetGemItemAction?.Invoke(this);
            }
        }


        private void PetGemManager_OnPetGemUpDate()
        {
            if (itemData!=null)
            {
                petGemItem.SetData(itemData);
            }
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {
            PetGemManager_OnPetGemUpDate();
        }
        //protected override void OnShow()
        //{
        //    var view = GameDocument.Instance.UIManager.GetUIViewModel<PetRuneView>();
        //    if (view != null && view.petGemController != null)
        //    {
        //        view.petGemController.OnSelectItemChanged += OnRefreshSelection;
        //    }
        //}

        public void SetData(PetGemInfo data)
        {
            itemData = data;
            pitchOn.gameObject.SetActive(false);
            if (data == null)
            {
                petGemItem.gameObject.SetActive(false);
                pitchOn.gameObject.SetActive(false);
                comRedPoint.Rest();
                return;
            }
            petGemInfo = data;
            petGemItem.gameObject.SetActive(true);
            petGemItem.SetData(data);
            comRedPoint.SetPoint(RedTreeNodeName.PETGEMLISTITEM_LEAF, data.Id);
        }

        public void OnRefreshSelection(PetGemInfo data)
        {
            if (itemData != null)
            {
                var shouldSelect = itemData == data;
                pitchOn.gameObject.SetActive(shouldSelect);
                if (shouldSelect)
                {
                    PackagePetGemItemAction?.Invoke(this);
                }

            }
        }

        //protected override void OnHide()
        //{
        //    var view = GameDocument.Instance.UIManager.GetUIViewModel<PetRuneView>();
        //    if (view != null && view.petGemController != null)
        //    {
        //        view.petGemController.OnSelectItemChanged -= OnRefreshSelection;
        //    }
        //}
    }
}
