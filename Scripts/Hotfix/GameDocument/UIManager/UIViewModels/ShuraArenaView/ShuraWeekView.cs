using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ShuraWeekView", EnumUIType.Window)]
    public partial class ShuraWeekView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            var curbuff = GameDocument.Instance.ShuraArenaManager.PanelData.Buff;
            var curcfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.BuffDisplayCfg>()["id"][curbuff];
            if (curcfg == null)
            {
                Hide();
                return;
            }
            ImageCurrent.SetSprite(curcfg.icontop);
            TextCName.text = GameDocument.Instance.StrLib[curcfg.name];
            TextDesc.text = GameDocument.Instance.StrLib[curcfg.desc];
            var bufflist = GameDocument.Instance.GameConfig.magicbuff.ToList();
            int n = bufflist.IndexOf(curbuff);
            n = (n + 1) % bufflist.Count;
            var nextbuff = bufflist[n];
            var nextcfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.BuffDisplayCfg>()["id"][nextbuff];
            ImageNext.SetSprite(nextcfg.icontop);
            TextNName.text = GameDocument.Instance.StrLib[nextcfg.name];
        }


    }
}
