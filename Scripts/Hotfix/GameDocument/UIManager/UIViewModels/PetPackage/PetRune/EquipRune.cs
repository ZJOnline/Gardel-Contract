using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public partial class EquipRune : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("petRuneItem")]
        public ETHotfix.PetRuneItem petRuneItem;
        [UIFieldInit("euipBtn")]
        public CImage euipBtn_Image;
        [UIFieldInit("euipBtn")]
        public ButtonEx euipBtn_ButtonEx;
        [UIFieldInit("addImage")]
        public CImage addImage_Image;
        [UIFieldInit("addImage")]
        public DG.Tweening.DOTweenAnimation addImage_DOTweenAnimation;
        [UIFieldInit("addImage")]
        public ETHotfix.AddImage addImage_AddImage;
        [UIFieldInit("notRune")]
        public CImage notRune;
        [UIFieldInit("runeNode")]
        public UnityEngine.GameObject runeNode;
        [UIFieldInit("ReduceBtn")]
        public CImage ReduceBtn_Image;
        [UIFieldInit("ReduceBtn")]
        public ButtonEx ReduceBtn_ButtonEx;

        [UISerializable]
        public bool CanOperated = true;
        public Action<int> equipAction;
        public Action<int> ClickRuneItem;
        public Rune rune;
        int runeType;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetViewRuneItemOne };

        public IPointerClickHandler InterableUI => petRuneItem.button_ButtonEx;

        protected override void OnAwake()
        {
            euipBtn_ButtonEx.onClick.Add(() =>
            {
                if (!runeNode.gameObject.activeSelf)
                    equipAction?.Invoke(runeType);
            });
            petRuneItem.clickAction = (it) =>
            {
                ClickRuneItem?.Invoke(runeType);
            };
            petRuneItem.IsShowEquiTag = false;
            notRune.SetUIGray();
            ReduceBtn_ButtonEx.onClick.Add(OnReduce);
        }

        private void OnReduce()
        {
            GameDocument.Instance.RuneManager.PetRuneDischarge(new List<Proto.Rune> { rune }, rune.RunePet);
        }

        public void Init(int type)
        {
            runeType = type;
        }
        private void PetViewManager_RuneUpdateAction()
        {
            SetState();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.RuneManager.OnPetRuneLvlUp += OnRuneLvlUp;
            GameDocument.Instance.RuneManager.RuneUpdateAction += PetViewManager_RuneUpdateAction;
        }


        protected override void OnHide()
        {
            GameDocument.Instance.RuneManager.OnPetRuneLvlUp -= OnRuneLvlUp;
            GameDocument.Instance.RuneManager.RuneUpdateAction -= PetViewManager_RuneUpdateAction;
        }
        private void OnRuneLvlUp(Rune rune)
        {
            if (this.rune != null && (rune.Id == this.rune.Id))
            {
                this.rune = rune;
                petRuneItem.SetData(rune);
            }
        }
        public void RestView()
        {
            rune = null;

            runeNode.gameObject.SetActive(false);
            addImage_Image.gameObject.SetActive(false);
            notRune.gameObject.SetActive(false);
        }
        public void EquiRune(Rune rune)
        {
            this.rune = rune;
            if (rune == null)
            {
                runeNode.gameObject.SetActive(false);
            }
            else
            {
                runeNode.gameObject.SetActive(true);
                petRuneItem.SetData(rune);
            }
            SetState();
        }
        public void SetState()
        {
            if (rune == null)
            {
                int count = GameDocument.Instance.RuneManager.PetRuneInfo.Where((it) => string.IsNullOrEmpty(it.rune.RunePet) && it.petRuneConfig.runetype == runeType).ToList().Count;
                addImage_Image.gameObject.SetActive(count > 0&& CanOperated);
                notRune.gameObject.SetActive(count <= 0);
            }
            else
            {
                addImage_Image.gameObject.SetActive(false);
                notRune.gameObject.SetActive(false);
            }
            ReduceBtn_ButtonEx.gameObject.SetActive(CanOperated);


        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PetViewRuneItemOne)
            {
                return runeType == 1;
            }
            return false;
        }
    }
}