using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    /// <summary> 好友助阵界面,本机玩家阵容信息 </summary>
    public class MineFriendHelper_MyselfInfo : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("BtnEdit")]
        public Button EditButton;
        [UIFieldInit("FormListView")]
        public LoopListView FormItemList;
        [UIFieldInit("BattlePowerValue")]
        public Text BattlePowerValue;

        protected override void OnAwake()
        {
            EditButton.onClick.Add(OnClickEdit);
        }

        protected override void OnShow()
        {
            UpdateUI();
        }

        public void UpdateUI()
        {
            UpdateFormListUI();
            UpdateBattlePowerValue();
        }

        public void OnUpdate()
        {
            EditButton.interactable = GameDocument.Instance.MinecraftManager.FriendHelper.EnableEdit;
        }

        private void UpdateBattlePowerValue()
        {
            BattlePowerValue.text = GameDocument.Instance.MinecraftManager.FriendHelper.GetSelfBattlePower().ToString();
        }
        private void UpdateFormListUI()
        {
            var petList = GameDocument.Instance.MinecraftManager.FriendHelper.GetSelfFriendForm().ToList();
            FormItemList.UpdateList<PetInfo, MineFriendHelper_PetItem>(this, petList);
        }

        private void OnClickEdit()
        {
            GameDocument.Instance.UIManager.ShowUI<MinecraftFriendHelpEditView>();
        }
    }
}
