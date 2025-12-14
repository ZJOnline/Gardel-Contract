/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/10 10:46:11
* 文件名：AwakenAllPropertys_PropertyItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public enum AwakenAllPropertysType
    {
        BaseProperty,
        AwakenProperty,
        AwakenPercenttage
    }
    public class AwakenAllPropertys_PropertyData
    {
        public AwakenAllPropertysType Type;
        public int Number;
        public int AwakeLvl;
    }
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class AwakenAllPropertys_PropertyItem : UIControllerBase, IUIPool<AwakenAllPropertys_PropertyData>
    {
        const string format = "+{0}%";
        [UIFieldInit("typeName")]
        public UnityEngine.UI.Text typeName;
        [UIFieldInit("number")]
        public GameClass.UI.LocalizationText number;


        public void PoolSetData(AwakenAllPropertys_PropertyData data)
        {
            switch (data.Type)
            {
                case AwakenAllPropertysType.BaseProperty:
                    typeName.text = string.Format(GameDocument.Instance.StrLib[8957], data.AwakeLvl);
                    number.text = ColorStringUtil.JiaHao + data.Number;
                    break;
                case AwakenAllPropertysType.AwakenProperty:
                    typeName.text = string.Format(GameDocument.Instance.StrLib[8958], data.AwakeLvl);
                    number.text = ColorStringUtil.JiaHao + data.Number;
                    break;
                case AwakenAllPropertysType.AwakenPercenttage:
                    typeName.text = string.Format(GameDocument.Instance.StrLib[8959], data.AwakeLvl);
                    number.text = string.Format(format, data.Number.GetKPrecentValue());
                    break;
                default:
                    break;
            }
        }
    }
}