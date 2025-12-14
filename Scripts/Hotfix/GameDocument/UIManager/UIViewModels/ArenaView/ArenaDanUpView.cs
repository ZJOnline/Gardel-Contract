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

namespace ETHotfix
{
    [UIViewModel("ArenaDanUpView", EnumUIType.Window)]
    public partial class ArenaDanUpView : UIViewModelBase
    {
        public System.Action GoAction;
        protected override void OnAwake()
        {
            Btn_Go_ButtonEx.onClick.Add(OnClick);
        }
        protected override void OnClickMask()
        {

        }
        private void OnClick()
        {
            Hide();
            GoAction?.Invoke();
        }
        public void ShowTip(bool isZhiSheng, int dan, System.Action goAction)
        {
            GoAction = goAction;
            JinShen.gameObject.SetActive(!isZhiSheng);
            ZhiShen.gameObject.SetActive(isZhiSheng);
            string tip = string.Empty;
            if (isZhiSheng)
            {
                Text.text = string.Format(GameDocument.Instance.StrLib[1301], GameDocument.Instance.ArenaManager.GetDanName(dan).SetNameByDan(dan));
            }
            else
            {
                Text.text = string.Format(GameDocument.Instance.StrLib[1300], GameDocument.Instance.ArenaManager.GetDanName(dan).SetNameByDan(dan));
            }
            head.gameObject.SetActive(dan > 1);
            if (dan > 1)
            {
                var list = GameDocument.Instance.ArenaManager.GetArenaDan(dan).danreachreward[0];
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HeadBorder>()["id"][list[1]];
                if (config != null)
                {
                    headBorder.SetSprite(config.borderres);
                }
            }
        }
    }
}