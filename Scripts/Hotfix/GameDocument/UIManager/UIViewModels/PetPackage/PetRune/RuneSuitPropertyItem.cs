using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using ETHotfix.PetUtils;
using ETHotfix.Proto;

namespace ETHotfix
{
    /// <summary>
    /// 符文产生的套装属性
    /// </summary>
    public class RuneSuitPropertyItem : UIControllerBase
    {
        [UIFieldInit("propetty")]
        public Text propetty;
        [UIFieldInit("AddNumber")]
        public Text addNumber;
        [UIFieldInit("suitNumber")]
        public Text suitNumber;
        
        public void SetInfo(int index, bool isTrigger, List<List<int>> suitproperties)
        {
            string colorCode = "<color=#07A807>{0}</color>";
            if (isTrigger)
            {
                colorCode = "<color=#07A807>{0}</color>";//触发套装属性
            }
            else
            {
                colorCode = "<color=#d5d5d5>{0}</color>";//没有触发套装属性
            }
            propetty.text = string.Format(colorCode, PetTools.GetPropertyNameByType((int)(PetProperty.Attack+index)));
            addNumber.text = string.Format(colorCode, $"+{suitproperties[index][1] / 10}%");
            string str = string.Format(GameDocument.Instance.StrLib[913], suitproperties[index][2]);
            suitNumber.text = string.Format(colorCode, $"({str})");
        }
        public void SetInfo(string property, string number, string suitNumber)
        {
            propetty.text = property;
            addNumber.text = number;
            this.suitNumber.text = suitNumber;
        }
    }
}