using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using System.Text;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("TerminateTeamMessageBox", EnumUIType.Window)]
    public partial class TerminateTeamMessageBox : UIViewModelBase
    {
        public Action<bool> OkAction;
        string petIdx;
        PrepareWarManager manager;
        StringBuilder stringBuilder = new StringBuilder();
        const string str = ",";
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
            CancelBtn_ButtonEx.onClick.Add(OnCancel);
            OkBtn_ButtonEx.onClick.Add(OnBtn);
            manager = GameDocument.Instance.PrepareWarManager;
        }

        private void OnBtn()
        {
            Hide();
            manager.CSRemovePetFromAllTeam(new List<string> { petIdx }, null);
            OkAction?.Invoke(true);
        }

        private void OnCancel()
        {
            Hide();
            OkAction?.Invoke(false);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(string id, Action<bool> okAction)
        {
            petIdx = id;
            this.OkAction = okAction;
            stringBuilder.Clear();
            stringBuilder.AppendLine(GameDocument.Instance.StrLib[1780]);
            List<int> teamTypes = new List<int>();
            foreach (var it in GameDocument.Instance.PrepareWarManager.AllTeams)
            {
                if (it.Key == TeamNumEnum.TneCoupon)
                    continue;
                foreach (var s in it.Value.PetMap)
                {
                    if (s != null && petIdx == s.PetIdx)
                    {
                        var type = (int)it.Key;
                        if (!teamTypes.Contains(type))
                        {
                            teamTypes.Add(type);
                        }
                    }
                }
            }
            for (int i = 0; i < teamTypes.Count; i++)
            {
                stringBuilder.AppendLine(manager.FindTeamNumberNameByTeamNumber(teamTypes[i]));
            }
            ContentText_LinkImageText.text = stringBuilder.ToString();
        }
        public static async void Invoke(string petIdx, Action<bool> okAction)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<TerminateTeamMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding)
                {
                    await Awaiters.NextFrame;
                }

            msgBox = GameDocument.Instance.UIManager.ShowUI<TerminateTeamMessageBox>();
            msgBox.SetInfo(petIdx, okAction);
        }
    }
}