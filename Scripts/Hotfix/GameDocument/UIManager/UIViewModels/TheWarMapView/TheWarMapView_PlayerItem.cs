using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarMapView_PlayerItem : UIControllerBase, ILoopListItem<TheWarPlayerInfo>
    {
        public readonly Color FriendColor = "#FFDE9F".ToColor();
        public readonly Color EnemyColor = "#e80101".ToColor();

        [UIFieldInit("playerName")]
        public Text playerNameTxt;
        [UIFieldInit("position")]
        public Button posButton;
        [UIFieldInit("position")]
        public Text positionTxt;
        [UIFieldInit("BtnShare")]
        public Button BtnShare;
        [UIFieldInit("AvatarController")]
        public AvatarController avatarControl;

        protected override void OnAwake()
        {
            BtnShare.onClick.Add(OnClickBtnShare);
            posButton.onClick.Add(OnClickPos);
        }

        private void OnClickPos()
        {
            TheWarMapController.Instance.CameraJumpToTile(DataContext.SpawnPos);
        }

        private void OnClickBtnShare()
        {
            GameDocument.Instance.ChatManager.SetWarCopy(playerNameTxt.text);
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[3941]);
        }

        public TheWarPlayerInfo DataContext { get; private set; }
        public void SetData(TheWarPlayerInfo data)
        {
            DataContext = data;
            playerNameTxt.text = data.PlayerName;
            var nameColor =
                data.PlayerGroupId != GameDocument.Instance.TheWarManager.Environment.SelfInfo.PlayerGroupId ?
                EnemyColor : FriendColor;
            playerNameTxt.color = nameColor;
            positionTxt.text = data.SpawnPos.ToString();
            avatarControl.SetData(data.AvatarBorder, data.Avatar, data.AvatarBorderRank);
        }
    }
}
