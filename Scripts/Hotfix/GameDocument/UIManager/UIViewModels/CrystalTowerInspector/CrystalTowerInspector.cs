using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("CrystalTowerInspector", EnumUIType.Window)]
    public partial class CrystalTowerInspector : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_OK_ButtonEx.onClick.Add(Hide);
        }

        public void SetData(LogicCell_CrystalTower cryTower)
        {
            Title_LocalizationText.text = cryTower.GetCellNameWithLevel();

            var maxValue = cryTower.MaxLoadValue;
            var currentValue = cryTower.CurrentLoadValue;
            loadProgress.maxValue = maxValue;
            loadProgress.value = currentValue;

            loadValue_Text.text = $"{currentValue}/{maxValue}";
        }
    }
}
