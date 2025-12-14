using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class CrazyDuelOtherTeamDetailItem : UIControllerBase
    {
        [UIFieldInit("Image")]
        public CImage Image;
        [UIFieldInit("Select")]
        public CImage Select;
        [UIFieldInit("pass")]
        public CImage pass_Image;
        [UIFieldInit("pass")]
        public UnityEngine.UI.HorizontalLayoutGroup pass_HorizontalLayoutGroup;
        [UIFieldInit("pass")]
        public UnityEngine.UI.ContentSizeFitter pass_ContentSizeFitter;
        [UIFieldInit("Lock")]
        public CImage Lock;
        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;

        public Action<CrazyDuelOtherTeamDetailItem> Clickaction;

        public CrazyDuelTeam curData;

        private bool isPass;
        public void SetData(CrazyDuelTeam data,int CurFloor, Action<CrazyDuelOtherTeamDetailItem> action)
        {
            Clickaction = action;
            Select.gameObject.SetActive(false);
            pass_Image.gameObject.SetActive(false);
            Lock.gameObject.SetActive(false);
            if (data!=null)
            {
                curData = data;
                pass_Image.gameObject.SetActive(data.Floor < CurFloor);
                Image.Recovery();
                if (data.Floor < CurFloor)
                {
                    Image.SetUIGray();
                }
                isPass = data.Floor < CurFloor;
                Lock.gameObject.SetActive(data.Floor > CurFloor);
                if (data.Floor == CurFloor)
                {
                    Clickaction?.Invoke(this);
                }
            }
            else
            {
                curData = null;
                Lock.gameObject.SetActive(true);
            }
        }

        public void isSelect(bool isSelect)
        {
            Select.gameObject.SetActive(isSelect);
        }

        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(()=> 
            {
                Clickaction?.Invoke(this);
            });
        }
    }
}
