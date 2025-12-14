using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("CrazyDuelView", EnumUIType.Page)]
    public partial class CrazyDuelView : UIViewModelBase
    {
        protected override void OnWillShow()
        {

        }

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null; Hide(); });

            Btn_Refresh_ButtonEx.gameObject.SetActive(false);   //刷新屏蔽了
            Count.transform.parent.gameObject.SetActive(false); //剩余挑战次数显示屏蔽
            RemainTimeCounter_RemainTimeCounter.gameObject.SetActive(false);
            //Btn_Refresh_ButtonEx.onClick.Add(() =>
            //{
            //    GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null;
            //    ClaimLobbyTeams(true);
            //});

            Btn_Record_ButtonEx.onClick.Add(async () =>
            {
                GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null;
                var records = await GameDocument.Instance.CrazyDuelManager.ClaimCrazyBattleRecord();
                if (records != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<CrazyBattleRecordView>().SetData(records);
                }
            });
            Btn_DefendTeam_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null;
                //GameDocument.Instance.UIManager.ShowUI<CrazyDuelMyTeamView>();
                GameDocument.Instance.UIManager.ShowUI<CrazyDuelMyTeamNewView>(); 
            });
            Btn_AttackTeam_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null;
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteCrazyDuel, TeamTypeEnum.TteCrazyDuel);
            });
            Btn_Reward_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<CrazyScoreView>();
            });
        }


        protected override async void OnShow()
        {
            GameObject item;
            GameObject itemparent;
            for (int i = 0; i < RoleInfoItem_CrazyDuelViewRoleInfoItem.Count; i++)
            {
                item = RoleInfoItem_CrazyDuelViewRoleInfoItem[i].gameObject;
                itemparent = RoleInfoItem_CrazyDuelViewRoleInfoItem[i].gameObject.transform.parent.gameObject;
                item.SetActive(false);
                itemparent.SetActive(false);
                //RoleInfoItem_CrazyDuelViewRoleInfoItem[i].gameObject.SetActive(false);
            }
            GameDocument.Instance.CrazyDuelManager.Crazyduelinit();
            GameDocument.Instance.CrazyDuelManager.CrazyDuelInfoUpdateAciton += InitView;
            GameDocument.Instance.CrazyDuelManager.CrazyDuelChallengeUpdateAciton += LobbyTeamsRefresh;
            GameDocument.Instance.CrazyDuelManager.CrazyDuelInfoOneUpdateAciton += RefreshOne;
            ClaimLobbyTeams(true);
            InitView();
            if (GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer != null)
            {
                var info = await GameDocument.Instance.CrazyDuelManager.QueryOtherDetail(GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer.PlayerIdx);
                if (info != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<CrazyDuelOtherChallengeView>().SetData(info);
                }
            }
        }

        private async void LobbyTeamsRefresh()
        {

            ClaimLobbyTeams();
        }

        private void InitView()
        {
            //Count.text = GameDocument.Instance.CrazyDuelManager.CanDuelCount.ToString();
            //RemainTimeCounter_RemainTimeCounter.StartCount((CommonTools.SecTimestampToDateTime(GameDocument.Instance.CrazyDuelManager.NextRefreshTime) - CommonTools.ServerTime));
            PointsValue.text = GameDocument.Instance.CrazyDuelManager.Weekscore.ToString();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrazyDuelManager.CrazyDuelInfoOneUpdateAciton -= RefreshOne;
            GameDocument.Instance.CrazyDuelManager.CrazyDuelInfoUpdateAciton -= InitView;
            GameDocument.Instance.CrazyDuelManager.CrazyDuelChallengeUpdateAciton -= LobbyTeamsRefresh;
        }

        private async void RefreshOne(string oldIdx, CrazyLobbyTeam newIdx)
        {
            for (int i = 0; i < RoleInfoItem_CrazyDuelViewRoleInfoItem.Count; i++)
            {
                if (RoleInfoItem_CrazyDuelViewRoleInfoItem[i].crazyLobbyTeam.PlayerIdx.Equals(oldIdx))
                {
                    RoleInfoItem_Animation[i].Play("ui_fkdj_ani_02");
                    await 0.3f;
                    RoleInfoItem_CrazyDuelViewRoleInfoItem[i].SetData(newIdx);
                    RoleInfoItem_Animation[i].Play("ui_fkdj_ani_01");
                    break;
                }
            }


        }
        private async void ClaimLobbyTeams(bool isRefresh = false)
        {
            var info = await GameDocument.Instance.CrazyDuelManager.ClaimLobbyTeams(isRefresh);
            GameObject item;
            GameObject itemparent;
            for (int i = 0; i < RoleInfoItem_CrazyDuelViewRoleInfoItem.Count; i++)
            {
                item = RoleInfoItem_CrazyDuelViewRoleInfoItem[i].gameObject;
                itemparent = RoleInfoItem_CrazyDuelViewRoleInfoItem[i].gameObject.transform.parent.gameObject;
                if (item.activeSelf)
                {
                    RoleInfoItem_Animation[i].Play("ui_fkdj_ani_02");
                    await 0.3f;
                    item.SetActive(false);
                    itemparent.SetActive(false);
                }
                item.SetActive(i < info.Count);
                itemparent.SetActive(i < info.Count);
                if (i < info.Count)
                {
                    RoleInfoItem_CrazyDuelViewRoleInfoItem[i].SetData(info[i]);
                    RoleInfoItem_Animation[i].Play("ui_fkdj_ani_01");
                }
                await 0.1f;

            }
        }
    }
}
