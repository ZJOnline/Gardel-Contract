using GameClass;
using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix
{
    [UIViewModel("LevelUpView", EnumUIType.Window)]
    public partial class LevelUpView : UIViewModelBase, IUIUpdator
    {
        private int CurnewLevel;
        public void SetLevel(int newLevel)
        {
            CurnewLevel = newLevel;
            NewLevel.text = newLevel.ToString();
        }

        protected override void OnHide()
        {
            //GameDocument.Instance.PlayerManager.LevelUpList.Remove(CurnewLevel);
            //bool Open = false;
            //if (Open == false)
            //{
            //    GameDocument.Instance.PlayerManager.ShowLevelUpView();
            //}
        }

        public void OnUpdate()
        {
            if (DebugConsole.HasSetup && Input.GetKeyDown(KeyCode.Escape))
            {
                GameDocument.Instance.PlayerManager.LevelUpList.Clear();
                Hide();
            }
        }
    }
}
