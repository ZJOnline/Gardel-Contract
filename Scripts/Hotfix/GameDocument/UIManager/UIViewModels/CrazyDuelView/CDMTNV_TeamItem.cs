using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class CDMTNV_TeamItem : UIControllerBase
    {
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;
        [UIFieldInit("BuffLayout")]
        public UnityEngine.UI.GridLayoutGroup BuffLayout_GridLayoutGroup;
        [UIFieldInit("BuffLayout")]
        public ETHotfix.UIControlPool BuffLayout_UIControlPool;

        CrazyDuelBuffSetting info;
        private int SelectPos = -1;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(CrazyDuelBuffSetting _info)
        {
            info = _info;
            TextName.text = GameDocument.Instance.StrLib[102 + info.Floor];
            BuffLayout_UIControlPool.ReleaseAll();
            for (int i = 0; i < info.Buff.Count; i++)
            {
                if (info.Buff[i] != 0 || info.ExBuffPos[i] != 0)
                {
                    var item = BuffLayout_UIControlPool.GetItem<CDMTNV_BuffItem>();
                    RectTransform rect = item.gameObject.transform as RectTransform;
                    rect.anchoredPosition = new Vector2(50 + (rect.sizeDelta.x + 3) * i, -36);
                    item.SetData(i, info.Buff[i], info.ExBuffPos[i], OnClick_AddBuff);
                }
            }
        }

        private void OnClick_AddBuff(int pos, int buffquality)
        {
            SelectPos = pos;
            var find = info.BuffPos.ToList().Find(s => s.BuffPos_ == pos);
            GameDocument.Instance.UIManager.ShowUI<CrazyDuelSelectBuffNewView>().SetData(find.BuffPool.ToList(), OnSelectBuff);
        }

        private void OnSelectBuff(int buffid)
        {
            List<int> list = new List<int>();
            for (int i = 0; i < info.Buff.Count; i++)
            {
                if(i == SelectPos)
                {
                    list.Add(buffid);
                }
                else
                {
                    list.Add(info.Buff[i]);
                }
            }
            GameDocument.Instance.CrazyDuelManager.Send_CS_UpdateCrazyDuelTeamBuff(info.Floor, list);
        }
    }
}
