using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Linq;

namespace ETHotfix
{
    interface IReadyFight
    {
        void OnHideIt();
        void SetData(BattleSubTypeEnum type, int FightMakeId, params string[] paramList);
    }
    [UIViewModel("ReadyFightView", EnumUIType.Window)]
    public partial class ReadyFightView : UIViewModelBase, IReadyFight
    {
        protected override void OnAwake()
        {
            ReadyFightControl.HideAction = OnHideIt;
        }

        public void OnHideIt()
        {
            Hide();
        }

        public void SetData(BattleSubTypeEnum type, int FightMakeId, params string[] paramList)
        {
            ReadyFightControl.EnableBtn(true);
            ReadyFightControl.SetData(type, FightMakeId, paramList);
        }
        public void SetServerData(BattleSubTypeEnum type, List<BattlePetData> enemys, List<RewardView> reward, string boosId, params string[] paramList)
        {
            ReadyFightControl.EnableBtn(true);
            ReadyFightControl.SetServerData(type, enemys, reward, boosId, paramList);
        }
        /// <summary>
        /// 包含禁用按钮
        /// </summary>
        /// <param name="type"></param>
        /// <param name="FightMakeId"></param>
        /// <param name="paramList"></param>
        public void SetDataWithDisable(BattleSubTypeEnum type, int FightMakeId, bool enableBtn, params string[] paramList)
        {
            ReadyFightControl.SetData(type, FightMakeId, paramList);
            ReadyFightControl.EnableBtn(enableBtn);
        }
    }
}
