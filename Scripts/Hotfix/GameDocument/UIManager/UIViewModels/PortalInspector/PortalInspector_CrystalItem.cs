using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PortalInspector_CrystalItem : UIControllerBase, ILoopListItem<LogicCell_CrystalTower>
    {
        [UIFieldInit("towerName")]
        public UnityEngine.UI.Text towerName_Text;
        [UIFieldInit("devoteProgress")]
        public UnityEngine.UI.Slider devoteProgress;
        [UIFieldInit("devoteValue")]
        public UnityEngine.UI.Text devoteValue_Text;
        [UIFieldInit("CheckBtn")]
        public ButtonEx CheckBtn_ButtonEx;
        [UIFieldInit("CheckBtn")]
        public Text PosTxt;
        [UIFieldInit("FillFlag")]
        public GameClass.UI.LocalizationText FillFlag_LocalizationText;

        public LogicCell_CrystalTower DataContext { get; private set; }

        protected override void OnAwake()
        {
            CheckBtn_ButtonEx.onClick.Add(OnClickCheckTower);
        }

        private void OnClickCheckTower()
        {
            var op = DataContext.GetOptionsFlag();
            GameDocument.Instance.UIManager.GetUIViewModel<PortalInspector>()?.Hide();
            TheWarMapController.Instance.CameraJumpToTile(DataContext.Position);
        }

        public void SetData(LogicCell_CrystalTower data)
        {
            DataContext = data;

            towerName_Text.text = GameDocument.Instance.StrLib[data.TileNameLocal];
            var maxValue = data.MaxLoadValue;
            var currentValue = data.CurrentLoadValue;

            FillFlag_LocalizationText.gameObject.SetActive(maxValue == currentValue);

            devoteProgress.maxValue = maxValue;
            devoteProgress.value = currentValue;
            devoteValue_Text.text = $"{currentValue}/{maxValue}";

            PosTxt.text = data.Position.ToString();
        }
    }
}
