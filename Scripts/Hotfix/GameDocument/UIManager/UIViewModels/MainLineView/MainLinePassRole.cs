using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("MainLinePassRole", EnumUIType.Window)]
    public partial class MainLinePassRole : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            foreach (var item in RoleItem_MainLinePassRoleItem)
            {
                item.SeeBtn.onClick.Add(() =>
                {
                    if (item.recent != null)
                    {
                        var view = GameDocument.Instance.UIManager.ShowUI<MainLinePassTeam>();
                        view.SetData(item.recent);
                    }
                });
            }
        }

        protected override void OnShow()
        {

            GameDocument.Instance.MainLineManager.OnClaimRecentPasseUpdate += MainLineManager_OnClaimRecentPasseUpdate;
            MainLineManager_OnClaimRecentPasseUpdate();
        }

        public void SetData(BattleSubTypeEnum battle, params string[] paramList)
        {
            if (paramList.Length == 1)
            {
                int.TryParse(paramList[0], out int nodeId);
                if (nodeId != 0)
                {
                    if (battle == BattleSubTypeEnum.BsteEndlessSpire)
                    {
                        GameDocument.Instance.MainLineManager.ClaimRecentPassed(Proto.EnumFunction.Endless, nodeId);
                    }
                    else if (battle == BattleSubTypeEnum.BsteMainLineCheckPoint)
                    {
                        GameDocument.Instance.MainLineManager.ClaimRecentPassed(Proto.EnumFunction.MainLine, nodeId);
                    }
                
                }
            }

        }

        private void MainLineManager_OnClaimRecentPasseUpdate()
        {
            RoleItem_MainLinePassRoleItem.ForEach(s => s.gameObject.SetActive(false));
            for (int i = 0; i < GameDocument.Instance.MainLineManager.RecentPasseds.Count; i++)
            {
                RoleItem_MainLinePassRoleItem[i].gameObject.SetActive(i < RoleItem_MainLinePassRoleItem.Count);
                if (i < RoleItem_MainLinePassRoleItem.Count)
                {
                    RoleItem_MainLinePassRoleItem[i].SetData(GameDocument.Instance.MainLineManager.RecentPasseds[i]);
                }
            }

        }
        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnClaimRecentPasseUpdate -= MainLineManager_OnClaimRecentPasseUpdate;
        }
    }

}

