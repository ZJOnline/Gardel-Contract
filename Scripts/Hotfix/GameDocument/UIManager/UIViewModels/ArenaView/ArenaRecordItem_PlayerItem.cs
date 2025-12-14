using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public partial class ArenaRecordItem_PlayerItem : UIControllerBase
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName_Text;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.ContentSizeFitter PlayerName_ContentSizeFitter;
        [UIFieldInit("ResultIcon")]
        public GameClass.UI.LocalizationImage ResultIcon;
        public void SetInfo(string playerName, bool isWin, int borderId, int headId, int avatarRankIndex)
        {
            PlayerHeadItem.SetInfo(borderId, headId, avatarRankIndex);
            PlayerName_Text.text = playerName;
            ResultIcon.SetSprite(isWin ? UISpriteLoader.UIBase2._kqzd_icon_sheng : UISpriteLoader.UIBase2._kqzd_icon_bai);
        }
    }
}