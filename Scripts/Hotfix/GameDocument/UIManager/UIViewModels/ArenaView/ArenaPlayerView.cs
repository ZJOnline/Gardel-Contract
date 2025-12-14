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
using GameClass;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    [UIViewModel("ArenaPlayerView", EnumUIType.Window)]
    public partial class ArenaPlayerView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(ArenaOpponentTotalInfo totalInfo)
        {
            ArenaPlayerItem.SetInfo(totalInfo);
        }
        public void SetInfo(int rank, ArenaPlayerSimpleInfo playerInfo, RepeatedField<ArenaPlayerTeamInfo> infos)
        {
            ArenaPlayerItem.SetInfo(rank, playerInfo,infos);
        }
    }
}