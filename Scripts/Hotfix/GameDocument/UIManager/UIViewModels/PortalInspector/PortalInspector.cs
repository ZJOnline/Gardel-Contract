using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("PortalInspector", EnumUIType.Window)]
    public partial class PortalInspector : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_OK_ButtonEx.onClick.Add(Hide);
        }

        public void SetData(LogicCell_Portal portal)
        {
            Title_LocalizationText.text = portal.GetCellNameWithLevel();
            CryTowerListView_LoopListView.UpdateList<LogicCell_CrystalTower, PortalInspector_CrystalItem>(this, portal.LinkedCrystalTower);

            if (!portal.Enable)
            {
                describTxt_LocalizationText.text = GameDocument.Instance.StrLib[portal.TileDesLocal];
            }
            else
            {
                describTxt_LocalizationText.text = GameDocument.Instance.StrLib[portal.TileDesLocal] + "  " + GameDocument.Instance.StrLib[3991];
            }
        }
    }
}
