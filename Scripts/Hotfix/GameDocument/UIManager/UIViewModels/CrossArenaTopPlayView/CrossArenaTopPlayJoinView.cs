/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/22 21:31:58
* 文件名：CrossArenaTopPlayView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
using GameClass.UI;
namespace ETHotfix
{
    /// <summary>
    /// 巅峰竞技场报名界面
    /// </summary>
    [UIViewModel("CrossArenaTopPlayJoinView", EnumUIType.Window)]
    public partial class CrossArenaTopPlayJoinView : UIViewModelBase, IUIUpdator
    {
        CrossArenaTopPlayManager manager;
        public float time = 10f;
        float lastTime;
        List<ReadyFightPetInfo> petDisplays = new List<ReadyFightPetInfo>();
        BattleSubTypeEnum battleType;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaTopPlayManager;
            JoinBtn_ButtonEx.onClick.Add(OnJoin);
            TeamSettingBtn_ButtonEx.onClick.Add(OnTeamSetting);
            Btn_Close.onClick.Add(Hide);
        }

        private void OnTeamSetting()
        {
            switch (manager.Data.State)
            {
                case CrossArenaTopPlayState.TopTopnot:
                case CrossArenaTopPlayState.TopJion:
                    GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteCrossArenaTop, TeamTypeEnum.TteTopPlay);
                    break;
                default:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[84013]);
                    break;
            }
        }

        private void OnJoin()
        {
            switch (manager.Data.State)
            {
                case CrossArenaTopPlayState.TopTopnot:
                    break;
                case CrossArenaTopPlayState.TopJion:
                    manager.ReqCS_CrossArenaTopPlayJion(Hide);
                    break;
                case CrossArenaTopPlayState.TopFight:
                    Hide();
                    GameDocument.Instance.UIManager.ShowUI<CrossArenaTopPlayMatchView>();
                    break;
                case CrossArenaTopPlayState.TopFightend:
                case CrossArenaTopPlayState.TopEnd:
                case CrossArenaTopPlayState.TopView:
                    Hide();
                    GameDocument.Instance.UIManager.ShowUI<CrossArenaTopPlayRankView>();
                    break;
                default:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[84013]);
                    break;
            }

        }

        private void UpdateView()
        {
            var dateTime = CommonTools.TimestampToServerZoneDateTime(manager.Data.StateEndTime);
            switch (manager.Data.State)
            {
                case CrossArenaTopPlayState.TopTopnot:
                    //报名开始时间              
                    TimeText.text = string.Format(GameDocument.Instance.StrLib[84011], dateTime.ToWHHMMString());
                    JoinBtn_ButtonEx.interactable = false;
                    break;
                case CrossArenaTopPlayState.TopJion:
                    if (!manager.IsJoin)
                    {
                        JoinBtn_ButtonEx.interactable = true;
                        JoinBtnText.text = GameDocument.Instance.StrLib[84004];
                    }
                    else
                    {
                        JoinBtn_ButtonEx.interactable = false;
                        JoinBtnText.text = GameDocument.Instance.StrLib[84014];
                    }
                    TimeText.text = string.Format(GameDocument.Instance.StrLib[84003], dateTime.ToWHHMMString());
                    break;
                case CrossArenaTopPlayState.TopMatching://报名结束
                    TimeText.text = GameDocument.Instance.StrLib[84013];
                    JoinBtn_ButtonEx.interactable = false;
                    if (!manager.IsJoin)
                    {
                        JoinBtnText.text = GameDocument.Instance.StrLib[84004];
                    }
                    else
                    {
                        JoinBtnText.text = GameDocument.Instance.StrLib[84014];
                    }
                    break;
                case CrossArenaTopPlayState.TopFight:
                    TimeText.text = GameDocument.Instance.StrLib[84013];
                    if (manager.IsJoin)
                    {
                        JoinBtnText.text = GameDocument.Instance.StrLib[84015];//进入匹配界面
                        JoinBtn_ButtonEx.interactable = true;
                    }
                    else
                    {
                        JoinBtnText.text = GameDocument.Instance.StrLib[84013];
                        JoinBtn_ButtonEx.interactable = false;
                    }
                    break;
                case CrossArenaTopPlayState.TopFightend:
                case CrossArenaTopPlayState.TopEnd:
                case CrossArenaTopPlayState.TopView:
                    if (manager.IsJoin)
                    {
                        TimeText.text = GameDocument.Instance.StrLib[84016];//进入结算
                        JoinBtn_ButtonEx.interactable = true;
                    }
                    else
                    {
                        TimeText.text = GameDocument.Instance.StrLib[84013];
                        JoinBtn_ButtonEx.interactable = false;
                    }
                    break;
                default:
                    TimeText.text = GameDocument.Instance.StrLib[84013];//报名结束
                    JoinBtn_ButtonEx.interactable = false;
                    break;
            }
            var battlePower = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteCrossArenaTop);
            BattlePower_Text.text = battlePower.ToKMString();
            SkillBtnGroup.SetData(TeamTypeEnum.TteTopPlay, BattleSubTypeEnum.BsteCrossArenaTop, false);
            UpdatePetList();
            Gird_UIControlPool.UpdateList<ReadyFightPetInfo, ReadyFightTeamItemController>(petDisplays);
            SkillBtnGroup.Interactable = manager.Data.State <= CrossArenaTopPlayState.TopJion;
        }
        void UpdatePetList()
        {
            var curTeamInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneTopPlay1);
            petDisplays.Clear();
            foreach (var item in curTeamInfo.PetMap)
            {
                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                if (petInfo != null)
                {
                    petDisplays.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                }
            }
            while (petDisplays.Count < 15)
                petDisplays.Add(null);
        }
        protected override void OnShow()
        {
            UpdateView();
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate += PrepareWarManager_OnPrepareWarTeamNumUpdate;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate -= PrepareWarManager_OnPrepareWarTeamNumUpdate;
        }

        private void PrepareWarManager_OnPrepareWarTeamNumUpdate(TeamNumEnum typeEnum)
        {
            if (typeEnum == TeamNumEnum.TneTopPlay1)
            {
                UpdateView();
            }
        }
        public void OnUpdate()
        {
            if (Time.time - lastTime > time)
            {
                lastTime = Time.time;
                manager.ReqCS_CrossArenaTopPlay(UpdateView);
            }
        }
    }
}