using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System;
using ETHotfix.Proto;

namespace ETHotfix
{
    /// <summary>
    /// 符文显示
    /// </summary>
    public class PackageRuneItem : UIControllerBase, ILoopListItem<PackageRuneItem.IPackageRuneItemDataContext>
    {
        [UIFieldInit("petRuneItem")]
        public PetRuneItem petRuneItem;
        [UIFieldInit("pitchOn")]
        public Transform pitchOn;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        public IPackageRuneItemDataContext itemData;

        public Action<PackageRuneItem> PackageRuneItemAction;
        public ETHotfix.Proto.Rune runes;
        private PetViewManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            petRuneItem.clickAction = OnClick;
        }

        private void OnClick(Rune obj)
        {
            if (itemData != null)
            {
                PackageRuneItemAction?.Invoke(this);
            }
        }

        public void SetData(IPackageRuneItemDataContext data)
        {
            itemData = data;
            if (data == null)
            {
                petRuneItem.gameObject.SetActive(false);
                pitchOn.gameObject.SetActive(false);
                comRedPoint.Rest();
                return;
            }
            runes = data.rune;
            petRuneItem.gameObject.SetActive(true);
            petRuneItem.SetData(runes);
            comRedPoint.SetPoint(RedTreeNodeName.RUNELIST_LEAF, data.rune.Id);
            pitchOn.gameObject.SetActive(data.isPitchOn);
        }
        public void UpdatePitch()
        {
            pitchOn.gameObject.SetActive(itemData.isPitchOn);
        }
        public interface IPackageRuneItemDataContext
        {
            ETHotfix.Proto.Rune rune { get; }
            bool isPitchOn { get; set; }
        }
    }
}