using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("ContestArenaSceneSuccessView", EnumUIType.Window)]
    public partial class ContestArenaSceneSuccessView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            
        }

        protected override void OnShow()
        {
            CrossArenaScene curcfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>()["id"][GameDocument.Instance.ContestArenaManager.CrossArenaInfo.MaxSceneId];
            CrossArenaScene lastcfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>()["id"][GameDocument.Instance.ContestArenaManager.CrossArenaInfo.MaxSceneId - 1];
            if(curcfg != null && lastcfg != null)
            {
                TextLast_LocalizationTextEx.text = GameDocument.Instance.StrLib[lastcfg.name];
                TextCurrent_LocalizationTextEx.text = GameDocument.Instance.StrLib[curcfg.name];
                PropertiesLvlUpItem.SetText(GameDocument.Instance.StrLib[6616]/*"秩序碎片获得系数"*/, lastcfg.graderate / 10000f, curcfg.graderate / 10000f);
                PropertiesLvlUpItem2.SetText(GameDocument.Instance.StrLib[6617]/*"特权等级解锁"*/, lastcfg.honorlv, curcfg.honorlv);
            }
            else
            {
                Debug.LogError($"有配置为空curcfg:{curcfg}|lastcfg:{lastcfg}");
            }
        }
    }
}
