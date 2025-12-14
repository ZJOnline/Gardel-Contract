using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class SelectRuneItem : UIControllerBase, ILoopListItem<SelectRuneItem.SelectRuneData>
    {
        [UIFieldInit("pitchOn")]
        public CImage pitchOn;
        [UIFieldInit("petRuneItem")]
        public ETHotfix.PetRuneItem petRuneItem;
        [UIFieldInit("noFunctionRedPoint")]
        public UnityEngine.GameObject noFunctionRedPoint;

        public bool IsPithOn
        {
            get
            {
                return selectItem.isPitchOn;
            }
            set
            {
                selectItem.isPitchOn = value;
                pitchOn.gameObject.SetActive(selectItem.isPitchOn);
            }
        }
        public SelectRuneData selectItem;
        private RuneManager manager;
        public Action<SelectRuneItem> SelectRuneAction;
        public Action<SelectRuneItem> SetDataAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            petRuneItem.clickAction = (it) => { SelectRuneAction?.Invoke(this); };
            petRuneItem.IsShowEquiTag = true;
        }
        protected override void OnShow()
        {
            manager.OnPetRuneLvlUp += Manager_OnPetRuneLvlUp;
        }

        private void Manager_OnPetRuneLvlUp(Proto.Rune rune)
        {
            if (rune == null)
            {
                Debug.Log($"服务器数据异常 ==》》 rune is null");
                return;
            }
            if (selectItem != null && selectItem.rune != null && selectItem.rune.Id == rune.Id)
            {
                selectItem.rune.RuneLvl = rune.RuneLvl;
                selectItem.rune.RuneExp = rune.RuneExp;
                SetData(selectItem);
            }
        }

        protected override void OnHide()
        {
            manager.OnPetRuneLvlUp -= Manager_OnPetRuneLvlUp;
        }
        public void SetData(SelectRuneData data)
        {
            selectItem = data;
            if (selectItem == null)
            {
                Hide();
                return;
            }
            Show();
            pitchOn.transform.gameObject.SetActive(false);
            if (data.rune != null)
            {
                petRuneItem.SetData(data.rune);
            }
            SetDataAction?.Invoke(this);
            pitchOn.gameObject.SetActive(data.isPitchOn);
            noFunctionRedPoint.gameObject.SetActive(data.IsShowRePoint);
        }

        public class SelectRuneData
        {
            public ETHotfix.Proto.Rune rune { get; set; }
            /// <summary>
            /// 是否选中
            /// </summary>
            public bool isPitchOn { get; set; }
            /// <summary>
            /// 是否显示红点
            /// </summary>
            public bool IsShowRePoint { get; set; }
        }

    }
}