using ETHotfix;
using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class RolePetItem : UIControllerBase
    {
        [UIFieldInit("Effect")]
        public GameObject EffectGo;
        [UIFieldInit("None")]
        public GameObject None;
        [UIFieldInit("Bg")]
        public Image BgImage;
        [UIFieldInit("CommPetItem")]
        public CommPetItem petItem;
        public int Index;
        public PetInfo petInfo;
        public delegate void OnItemDragHandle(BaseEventData eventData, RolePetItem sender);
        public OnItemDragHandle OnItemDrag;

        public delegate void OnItemEndDragHandle(BaseEventData eventData, RolePetItem sender);
        public OnItemEndDragHandle OnItemEndDrag;

        public delegate void OnItemBeginDragHandle(BaseEventData eventData, RolePetItem sender);
        public OnItemBeginDragHandle OnItemBeginDrag;

        private bool isShow;
        public UIEffectObject effectObj;
        protected override void OnAwake()
        {
            BgImage.AddListener(EventTriggerType.PointerClick, (eventData) =>
            {
                if (eventData is PointerEventData pData)
                {
                    if (isShow)
                    {
                        AudioManager.PlaySound(1);
                        var view = GameDocument.Instance.UIManager.ShowUI<PetZone>();
                        view.setIndex(Index);
                    }
                }
            });
            BgImage.AddListener(EventTriggerType.Drag, (eventData) => { if (isShow) { OnItemDrag?.Invoke(eventData, this); if (effectObj != null) effectObj.gameObject.SetActive(false); } });
            BgImage.AddListener(EventTriggerType.EndDrag, (eventData) => { if (isShow) { OnItemEndDrag?.Invoke(eventData, this); } });
            BgImage.AddListener(EventTriggerType.BeginDrag, (eventData) => { if (isShow) { OnItemBeginDrag?.Invoke(eventData, this); } });
        }

        public void SetData(PetInfo petInfo, int index, bool show = true)
        {
            this.petInfo = petInfo;
            isShow = show;
            Index = index;
            None.gameObject.SetActive(show && petInfo == null);
            petItem.gameObject.SetActive(petInfo != null);
            if (effectObj != null)
            {
                ReleaseUIEffect(effectObj);
                effectObj = null;
            }

            string effectName = string.Empty;
            var indexRarity = petInfo != null ? petInfo.Rarity.GetRarityInfo().Index : 0;
            if (petInfo != null && indexRarity >= 9)
            {
                effectName = UIEffectloader.ui_mlkj_red;
            }
            else if (petInfo != null && indexRarity >= 7)
            {
                effectName = UIEffectloader.ui_mlkj_orange;
            }
            else if (petInfo != null && indexRarity >= 5)
            {
                effectName = UIEffectloader.ui_mlkj_purple;
            }
            if (!string.IsNullOrEmpty(effectName))
            {
                effectObj = CreateUIEffect(effectName, EffectGo.transform);
            }


            var name = UISpriteLoader.UIBase._cw_di_xinxi;
            if (petInfo != null)
            {
                switch (indexRarity)
                {
                    case 3: 
                    case 4: { name = UISpriteLoader.RoleInfo._grxx_di_lan; } break;
                    case 5: 
                    case 6: { name = UISpriteLoader.RoleInfo._grxx_di_zi; } break;
                    case 7: 
                    case 8: { name = UISpriteLoader.RoleInfo._grxx_di_cheng; } break;
                    case 9: 
                    case 10: { name = UISpriteLoader.RoleInfo._grxx_di_hong; } break;
                }

                BgImage.SetSprite(name);
                petItem.SetPet(petInfo, true);
            }
            else
            {
                BgImage.SetSprite(name);
            }
        }
    }
}
