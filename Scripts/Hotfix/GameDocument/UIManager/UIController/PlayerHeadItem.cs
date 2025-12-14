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

namespace ETHotfix
{
    public struct PlayerHeadData
    {
        public int borderId;
        public int headId;
        public int avatarRankIndex;
    }
    public enum PlayerHeadType { 
        Normal,
        Cp
    }
    public partial class PlayerHeadItem : UIControllerBase, IUIPool<PlayerHeadData>
    {
        [UIFieldInit("Avatar")]
        AvatarController avatar;
        [UIFieldInit("button")]
        Button button;
        [UISerializable]
        public PlayerHeadType Type = PlayerHeadType.Normal;

        string m_playerId;
        System.Action<string> clickAction;
        protected override void OnAwake()
        {
            avatar.OnClick += OnClickHead;
        }

        private void OnClickHead()
        {
            if (clickAction == null)
            {
                if (GameDocument.Instance.PlayerManager.PlayerId == m_playerId)
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
                }
                else
                {
                    switch (Type)
                    {
                        case PlayerHeadType.Normal:
                            GameDocument.Instance.PlayerManager.QueryPlayerInfo(m_playerId, (baseInfo) =>
                            {
                                var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                                view.SetInfo(baseInfo);
                            });
                            break;
                        case PlayerHeadType.Cp:
                            GameDocument.Instance.CrossArenaCPManager.ReqCS_QueryCpPlayerDetail(m_playerId, (baseInfo) =>
                            {
                                var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                                view.SetInfo(baseInfo);
                            });
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                clickAction(m_playerId);
            }
        }
        public void SetInfo(int borderId, int headId, int avatarRankIndex, string playerId = "", System.Action<string> clickAction = null)
        {
            m_playerId = playerId;
            this.clickAction = clickAction;
            button.interactable = !string.IsNullOrEmpty(playerId);

            avatar.SetData(borderId, headId, avatarRankIndex);
        }
        public void SetPlayerId(string playerId)
        {
            m_playerId = playerId;
            button.interactable = !string.IsNullOrEmpty(playerId);
        }
        public void ResumeGray()
        {
            avatar.ResumeGray();
        }

        public void SetGray()
        {
            avatar.SetGray();
        }

        public void PoolSetData(PlayerHeadData data)
        {
            SetInfo(data.borderId, data.headId, data.avatarRankIndex);
        }
    }
}