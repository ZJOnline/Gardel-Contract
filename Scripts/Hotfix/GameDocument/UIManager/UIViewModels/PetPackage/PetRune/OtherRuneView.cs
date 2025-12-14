using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.GameManager;
using UnityEngine.UI;
using Excel;
using System.Linq;
using ETHotfix.Proto;

namespace ETHotfix
{
    /// <summary>
    /// 别人的符文属性（不能做任何操作）
    /// </summary>
    [UIViewModel("OtherRuneView", EnumUIType.Window)]
    public partial class OtherRuneView : UIViewModelBase
    {
        private ETHotfix.Proto.Rune runeInfo;
        private string petid;
        private Image runImages;
        private int runLocation;
        private int addRunePropertyNumber;
        private string addRunePropertyName;

        private string plusPropertyAddNumber;
        private string numbers;
        private string names;

        private string sendRuneInfo;


        private PetViewManager manager;
        private string str1 = "Properties1:";
        private StrLib strLib;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            strLib = GameDocument.Instance.StrLib;
        }

        protected override void OnShow()
        {

        }

        private void OnInit()
        {

        }
        public void SetRuneInfo(string url)
        {
            runePropertyItem_RunePropertyItem.AnalyticUrl(url);
        }
        public void SetRuneInfo(Rune rune,int suitCount) {
            runePropertyItem_RunePropertyItem.SetUrlRune(rune,suitCount);
        }
    }
}