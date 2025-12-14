using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public interface IPetGemSelectItemDataContext
    {
        PetGemInfo petgeminfo { get; }
        bool select { get; set; }

        event Action OnDataUpdated;
        void DoUpdate(PetGemInfo petGem);
    }
    public class PetGemSelectData : IPetGemSelectItemDataContext
    {
        public bool select { get; set; }

        public PetGemInfo petgeminfo { get; set; }

        public event Action OnDataUpdated;

        public void DoUpdate(PetGemInfo petGem)
        {
            petgeminfo = petGem;
            OnDataUpdated?.Invoke();
        }
    }

    public class PetGemSaleItem : UIControllerBase, ILoopListItem<IPetGemSelectItemDataContext>
    {
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;
        [UIFieldInit("equipIng")]
        public UnityEngine.UI.Image equipIng;
        [UIFieldInit("lockNode")]
        public UnityEngine.UI.Image lockNode;
        [UIFieldInit("selectNode")]
        public UnityEngine.UI.Image selectNode;


        public Action<PetGemSaleItem> action;
        public PetGemInfo gemInfo;
        private IPetGemSelectItemDataContext info;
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
            petGemItem.clickAction = (info) =>
            {
                action?.Invoke(this);
            };
        }
        public void SetData(IPetGemSelectItemDataContext data)
        {
            comRedPoint.Rest();

            if (info != null)
            {
                info.OnDataUpdated -= Info_OnDataUpdated;
            }
            if (data!=null)
            {
                data.OnDataUpdated += Info_OnDataUpdated;
            }
            if (data != null)
            {
                info = data;
                gemInfo = data.petgeminfo;
                petGemItem.gameObject.SetActive(true);
                petGemItem.SetData(gemInfo);
                lockNode.gameObject.SetActive(gemInfo.gem.GemLockStatus == 1);
                IsSelect = data.select;
            }
            else
            {
                petGemItem.gameObject.SetActive(false);
                equipIng.gameObject.SetActive(false);
                lockNode.gameObject.SetActive(false);
                selectNode.gameObject.SetActive(false);
            }

        }

        private void Info_OnDataUpdated()
        {
            if (info!=null)
            {
                petGemItem.gameObject.SetActive(true);
                petGemItem.SetData(info.petgeminfo);
                lockNode.gameObject.SetActive(info.petgeminfo.gem.GemLockStatus == 1);
            }
        }

        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnDataUpdated -= Info_OnDataUpdated;
            }
        }
    }
}
