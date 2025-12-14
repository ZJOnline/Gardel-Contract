using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.GameManager;
using UnityEngine.UI;
using Excel;
using System.Linq;
using System.Text;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    /// <summary>
    /// 符文属性（不能出售 装备里面点出来的）
    /// </summary>
    [UIViewModel("RunePropertyView", EnumUIType.Window)]
    public partial class RunePropertyView : UIViewModelBase
    {
        private ETHotfix.Proto.Rune runeInfo;
        private List<Proto.Rune> runes = new List<Proto.Rune>();
        private string petid;
        private int runLocation;
        private int addRunePropertyNumber;
        private string addRunePropertyName;

        private string plusPropertyAddNumber;
        private string numbers;
        private string names;



        private RuneManager manager;
        private StrLib strLib;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            strLib = GameDocument.Instance.StrLib;
            changeBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<SelectRune>().EquipRune(runLocation, petid, runes, runeInfo); Hide(); });
            sellBtn_ButtonEx.onClick.Add(() =>
            {
                manager.PetRuneSale(runeInfo.Id);
                Hide();
            });
            intensifyBtn_ButtonEx.onClick.Add(() =>
            {
                RuneUtils.ShowRuneIntesify(runeInfo);
                Hide();
            });
            makeBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<RuneMakeView>().SetData(runeInfo);
                Hide();
            });
        }

        protected override void OnShow()
        {
            OnInit();
        }
        private void OnInit()
        {
            SetButton(true);
        }
        /// <summary>
        /// 从符文背包进入
        /// </summary>
        /// <param name="rune"></param>
        public void LoadPackageRuneInfo(ETHotfix.Proto.Rune rune)
        {
            runeInfo = rune;
            runePropertyItem_RunePropertyItem.LoadPackageRuneInfo(rune, rune.RuneLvl);
            intensifyText.text = rune.GetRuneintensifyStr();
        }

        /// <summary>
        /// 从符文装备进入
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="petId"></param>
        /// <param name="location"></param>
        public void LoadRuneInfo(ETHotfix.Proto.Rune rune, string petId, int location, List<Proto.Rune> runeSave)
        {
            if (rune == null) { return; }
            runes = runeSave;
            changeBtn_ButtonEx.gameObject.SetActive(true);
            sellBtn_ButtonEx.gameObject.SetActive(false);
            makeBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.RuneManager.CanMakeRune(rune.RuneBookId));
            runeInfo = rune;
            petid = petId;
            runLocation = location;
            runePropertyItem_RunePropertyItem.LoadPackageRuneInfo(rune, rune.RuneLvl, runeSave);
            intensifyText.text = rune.GetRuneintensifyStr();


        }
        ///// <summary>
        ///// 查看别人的符文情况
        ///// </summary>
        ///// <param name="rune"></param>
        ///// <param name="runeSave"></param>
        //public void LoadOhterRuneInfo(ETHotfix.Proto.Rune rune, List<Proto.Rune> runeSave) {

        //    if (rune == null) { return; }
        //    runes = runeSave;
        //    dischargeBtn_ButtonEx.gameObject.SetActive(false);
        //    changeBtn_ButtonEx.gameObject.SetActive(false);
        //    sellBtn_ButtonEx.gameObject.SetActive(false);
        //    intensifyBtn_ButtonEx.gameObject.SetActive(false);
        //    runeInfo = rune;
        //    addRunePropertyNumber = PetTools.LoadBaseproperties(rune.RuneBaseProperty.Property[0].PropertyType, rune);
        //    runePropertyItem_RunePropertyItem.LoadPackageRuneInfo(rune, runeSave);
        //}

        /// <summary>
        /// 设置符文套装显示
        /// </summary>
        public void SetRuneViewData(string data)
        {
            SetButton(false);
        }
        private void SetButton(bool istrue)
        {
            intensifyBtn_ButtonEx.gameObject.SetActive(istrue);
            changeBtn_ButtonEx.gameObject.SetActive(istrue);
            sellBtn_ButtonEx.gameObject.SetActive(istrue);
        }
    }
}