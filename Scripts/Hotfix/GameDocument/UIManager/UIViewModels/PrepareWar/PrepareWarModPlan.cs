using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using ETHotfix.Proto;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("PrepareWarModPlan", EnumUIType.Window)]
    public partial class PrepareWarModPlan : UIViewModelBase
    {
        private TeamInfo CurTeamInfo;
        protected override void OnAwake()
        {

            var manager = GameDocument.Instance.PrepareWarManager;
            OkBtn_ButtonEx.onClick.Add(() =>
            {
                if (InputField_InputField.text.Length > 0)
                {
                    manager.ChangeTeamName(InputField_InputField.text, CurTeamInfo.TeamNum);
                }
                Hide();
            }
            );
            CancelBtn_ButtonEx.onClick.Add(() => Hide());
            Btn_Close.onClick.Add(() => Hide());

        }
        protected override void OnShow()
        {
            InputField_InputField.text = string.Empty;
        }

        public void SetData(TeamInfo teamInfo)
        {
            CurTeamInfo = teamInfo;

        }

        protected override void OnClickMask()
        {
            Hide();
        }

    }

}

