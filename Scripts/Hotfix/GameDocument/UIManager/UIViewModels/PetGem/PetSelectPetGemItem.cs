using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PetSelectPetGemItem : UIControllerBase, ILoopListItem<PetGemInfo>
    {
        [UIFieldInit("pitchOn")]
        public UnityEngine.UI.Image pitchOn;
        [UIFieldInit("PetSelectPetGemItem")]
        public ButtonEx PetSelectPetGemItem_ButtonEx;
        [UIFieldInit("PetSelectPetGemItem")]
        public SimpleRaycast PetSelectPetGemItem_SimpleRaycast;
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;

        public Action<PetSelectPetGemItem> action;

        public PetGemInfo curData;
        protected override void OnAwake()
        {
            PetSelectPetGemItem_ButtonEx.onClick.Add(() => 
            {
                action?.Invoke(this);
            });

            petGemItem.clickAction = (it) =>
            {
                action?.Invoke(this);
            };
        }

        public void SetData(PetGemInfo data)
        {
            curData = data;
            petGemItem.SetData(data);
        }

        public void OnRefreshSelection(PetGemInfo data)
        {
            if (curData != null)
            {
                var shouldSelect = curData == data;
                pitchOn.gameObject.SetActive(shouldSelect);
                if (shouldSelect)
                {
                    action?.Invoke(this);
                }
            }
        }
    }
}
