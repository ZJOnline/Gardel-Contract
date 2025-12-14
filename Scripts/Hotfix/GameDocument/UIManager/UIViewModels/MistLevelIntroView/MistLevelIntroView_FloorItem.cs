using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistLevelIntroView_FloorItem : UIControllerBase
    {
        [UIFieldInit("FloorTxt")]
        public GameClass.UI.LocalizationText FloorTxt;
        [UIFieldInit("LvTxt")]
        public GameClass.UI.LocalizationText LvTxt;
        [UIFieldInit("FloorItem")]
        public Image bg;

        public void SetLevel(int level)
        {
            FloorTxt.text = MistForestEntry_FloorBar.GetLevelIndexStr(level);
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistCommonConfig>()["mistlevel"][level];
            var minLv = config.entrancelevelsection[0];
            var maxLv = config.entrancelevelsection[1] - 1;
            LvTxt.text = $"{minLv}-{maxLv}";
            bg.enabled = level % 2 == 0;
        }
    }
}
