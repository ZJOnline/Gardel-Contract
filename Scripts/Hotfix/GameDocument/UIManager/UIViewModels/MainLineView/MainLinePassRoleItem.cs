using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;

namespace ETHotfix
{
    public class MainLinePassRoleItem : UIControllerBase
    {
        [UIFieldInit("RoleImage")]
        public AvatarController Avatar;

        [UIFieldInit("Lv")]
        public Text Lv;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("Button")]
        public Button SeeBtn;

        [UIFieldInit("BattlePower")]
        public Text BattlePower;

        [UIFieldInit("Vip")]
        public Text Vip;

        [UIFieldInit("TitleIdentifyControl")]
        public TitleIdentifyControl TitleIdentifyControl;

        public RecentPassed recent;

        private Action action;
        protected override void OnAwake()
        {
            Avatar.OnClick += () =>
            {
                if (recent != null)
                {
                    GameDocument.Instance.PlayerManager.QueryPlayerInfo(recent.PlayerIdx, (baseInfo) =>
                    {
                        var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                        view.SetInfo(baseInfo);
                    });
                }
            };
        }
        public void SetData(RecentPassed recent)
        {
            this.recent = recent;
            Avatar.SetData(recent.AvatarBorder, recent.AvatarId, recent.AvatarBorderRank);
            Lv.text = CommonTools.GetLvlString(recent.PlayerLv);
            Name.text = recent.PlayerName;
            Vip.text = recent.VipLv.ToString();
            BattlePower.text = recent.TotalAbility.ToKMString();
            TitleIdentifyControl.SetTitle(recent.TitleId);
        }
    }
}
