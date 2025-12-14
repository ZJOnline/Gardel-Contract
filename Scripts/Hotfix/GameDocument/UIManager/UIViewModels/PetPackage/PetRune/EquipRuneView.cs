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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("EquipRuneView", EnumUIType.Window)]
    public partial class EquipRuneView : UIViewModelBase
    {
        private ETHotfix.Proto.Rune runeInfo;
        private Rune hasEquipRune;
        private string petid;
        private int addRunePropertyNumber;
        private string addRunePropertyName;

        private string plusPropertyAddNumber;
        private string numbers;
        private string names;


        private PetViewManager manager;
        private string str1 = "Properties1:";
        private StrLib strLib;
        public System.Action<string> EquipAction;
        Dictionary<PetProperty, PropertyChangeItem> propertyItemDic = new Dictionary<PetProperty, PropertyChangeItem>();
        public Action CloseView;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            strLib = GameDocument.Instance.StrLib;
            equipBtn_ButtonEx.onClick.Add(() =>
            {
                EquipAction?.Invoke(runeInfo.Id);
                Hide();
            });
            intensifyBtn_ButtonEx.onClick.Add(() =>
            {
                RuneUtils.ShowRuneIntesify(runeInfo);
            });
            if (propertyItemDic.Count == 0)
            {
                foreach (PetProperty property in PetTools.RunePropertys)
                {
                    propertyItemDic.Add(property, CreateChildController<PropertyChangeItem>("PropertyChangeItem", propertyChange_Image.transform));
                }
            }
            makeBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<RuneMakeView>().SetData(runeInfo);
                Hide();
            });
        }
        protected override void OnShow()
        {
            GameDocument.Instance.RuneManager.OnPetRuneLvlUp += OnRuneLvlUp;
        }


        protected override void OnHide()
        {
            GameDocument.Instance.RuneManager.OnPetRuneLvlUp -= OnRuneLvlUp;
            CloseView?.Invoke();
        }
        /// <summary>
        /// 从符文装备进入
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="petId"></param>
        /// <param name="hasEquipRune">已经装备的符文</param>
        public EquipRuneView LoadRuneInfo(Rune rune, string petId, Rune hasEquipRune)
        {
            if (rune == null) { return this; }
            runeInfo = rune;
            this.hasEquipRune = hasEquipRune;
            petid = petId;
            makeBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.RuneManager.CanMakeRune(rune.RuneBookId));
            Refresh();
            return this;
        }
        public void Refresh()
        {
            runePropertyItem_RunePropertyItem.LoadPackageRuneInfo(runeInfo, runeInfo.RuneLvl);
            if (hasEquipRune != null)
            {
                propertyChange_Image.gameObject.SetActive(true);
                ShowChangeRune();
            }
            else
            {
                propertyChange_Image.gameObject.SetActive(false);
            }
            intensifyText.text = runeInfo.GetRuneintensifyStr();
        }
        public void ShowChangeRune()
        {
            if (hasEquipRune != null)
            {
                Dictionary<int, int> runeSub = RuneUtils.RuneSubtraction(runeInfo, hasEquipRune);
                foreach (var it in PetTools.RunePropertys)
                {
                    propertyItemDic[it].SetNumber(it, runeSub[(int)it]);
                }
            }
        }
        private void OnRuneLvlUp(Rune rune)
        {
            if (runeInfo.Id == rune.Id)
            {
                runeInfo = rune;
                Refresh();
            }
        }

    }
}