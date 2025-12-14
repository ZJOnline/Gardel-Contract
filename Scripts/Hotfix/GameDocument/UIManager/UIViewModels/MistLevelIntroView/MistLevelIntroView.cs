using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("MistLevelIntroView", EnumUIType.Window)]
    public partial class MistLevelIntroView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            var levelStr = MistForestEntry_FloorBar.GetLevelIndexStr(GameDocument.Instance.GameConfig.mistunlockpvplevel);
            OpenPVPFloor_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[3666], levelStr);

            FloorItemTemplate.gameObject.SetActive(false);

            foreach (Excel.MistCommonConfig config in GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistCommonConfig>())
            {
                var go = GameObject.Instantiate(FloorItemTemplate.gameObject, FloorItemTemplate.rectTransform.parent);
                go.SetActive(true);
                AddMissingController<MistLevelIntroView_FloorItem>(go).SetLevel(config.mistlevel);
            }
        }
    }
}
