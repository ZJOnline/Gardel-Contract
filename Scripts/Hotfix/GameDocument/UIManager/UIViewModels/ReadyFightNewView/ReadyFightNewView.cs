using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public struct ReadyFightInfo
    {
        public List<ReadyFightPetInfo> MypetInfos;
        public TeamTypeEnum teamTypeEnum;
    }

    [UIViewModel("ReadyFightNewView", EnumUIType.Window)]
    public partial class ReadyFightNewView : UIViewModelBase
    {
        string greenForamt = "#17AF1B";
        private string[] values;
        private BattleSubTypeEnum battleType;
        private List<ReadyFightPetInfo> MypetInfos;
        private SelfBuildInfo m_CurAttackSelfBuildInfo;
        /// <summary>
        /// 敌方buff列表
        /// </summary>
        List<Vector2Int> enemyBuffs = new List<Vector2Int>();
        /// <summary>
        /// 属性加成
        /// </summary>
        List<List<int>> proprertyAddition = new List<List<int>>();
        private Action<bool> JumpBattleAction;
        string jumpBattleTip;
        List<PetDisplay> serverPetDisplays = new List<PetDisplay>();
        protected override void OnAwake()
        {
            JumpBattle.onValueChanged.Add((isOn) =>
            {
                JumpBattleAction?.Invoke(isOn);
            });

            Btn_Close.onClick.Add(() => { Hide(); });

            BtnPass_ButtonEx.onClick.Add(() =>
            {
                var view = GameDocument.Instance.UIManager.ShowUI<MainLinePassRole>();
                view.SetData(battleType, values);
            });

            Btn_PrepareWar_ButtonEx.onClick.Add(() =>
            {
                if (battleType == BattleSubTypeEnum.BstePatrol || battleType == BattleSubTypeEnum.BsteTraining)
                {
                    GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(battleType);
                }
                else
                {
                    var teamType = GameDocument.Instance.PrepareWarManager.GetTeamTypeByBattleSubType(battleType);
                    GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(battleType, teamType);
                }
            });

            //挑衅
            Btn_Provoke_ButtonEx.onClick.Add(() =>
            {
                if (battleType == BattleSubTypeEnum.BstePatrol || battleType == BattleSubTypeEnum.BsteMagicthron)//服务器记录了当前在哪个点 只需要告诉是0挑战  1挑衅
                {
                    SetValues(1);
                    EnterFight(battleType, JumpBattle.isOn);
                }
                if (JumpBattle.isOn)
                {
                    Hide();
                }
                //Hide();
            });

            //挑战
            Btn_Battle_ButtonEx.onClick.Add(() =>
            {
                if (battleType == BattleSubTypeEnum.BstePatrol || battleType == BattleSubTypeEnum.BsteMagicthron)
                {
                    SetValues(0);
                    EnterFight(battleType, JumpBattle.isOn);
                }
                else if (battleType == BattleSubTypeEnum.BsteTheWar)
                {
                    var teamSlots = GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse.GetTeamSlotList();
                    var petCount = teamSlots.Count(s => s.PetIdx > 0);
                    if (petCount > 0)
                    {
                        if (values.Length == 3)
                        {
                            int x = 0;
                            int.TryParse(values[0], out x);
                            int y = 0;
                            int.TryParse(values[1], out y);
                            var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(new UnityEngine.Vector2Int() { x = x, y = y });
                            if (cell is LogicCell_FootHold footHold)
                            {
                                footHold.Occ(JumpBattle.isOn);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[767], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                        {
                            if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(battleType, TeamTypeEnum.TteTheWar);
                            }
                        });
                    }
                }
                else
                {
                    EnterFight(battleType, JumpBattle.isOn);
                }
                if (JumpBattle.isOn)
                {
                    Hide();
                }
                // Hide();

            });

            Btn_TrainBag_ButtonEx.onClick.Add(OnClickTrainBag);
            Btn_TrainBag_ButtonEx.gameObject.SetActiveEx(false);

            comboBox.OnClickItem += TeamSelect_OnClickItem;
            JumpMaskBtn_ButtonEx.onClick.Add(OnDisableJumpBattle);
        }

        private void EnterFight(BattleSubTypeEnum battleSubType, bool skipBattle)
        {
            GameDocument.Instance.FightManager.TosFightEnter(battleType, JumpBattle.isOn, values);
        }

        private void SetValues(int number)
        {
            var value = values.ToList();
            value.Add(number.ToString());
            values = value.ToArray();
        }

        private void OnClickTrainBag()
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingBagView>();
        }

        private async void TeamSelect_OnClickItem(DropBtnItem sender)
        {
            if (battleType == BattleSubTypeEnum.BsteMineFight)
            {
                GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex = sender.Index;
                var petlist = await InitDrop(battleType);
                ReadyFightTeamController.SetTeamInfo(petlist.teamTypeEnum, battleType, petlist.MypetInfos);
            }
            else if (battleType == BattleSubTypeEnum.BsteTheWar)
            {
                var theWarAllTeam = await GameDocument.Instance.TheWarManager.Environment.TeamManager.BeginGetAttackTeamDataList();
                var thewar = theWarAllTeam[0];
                if (sender.Index < theWarAllTeam.Count)
                {
                    GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse = theWarAllTeam[sender.Index];
                }
                var petlist = await InitDrop(battleType);
                ReadyFightTeamController.SetTeamInfo(petlist.teamTypeEnum, battleType, petlist.MypetInfos);
            }
            else
            {
                GameDocument.Instance.PrepareWarManager.Selection = sender.Index;
                var petlist = await InitDrop(battleType);
                ReadyFightTeamController.SetTeamInfo(petlist.teamTypeEnum, battleType, petlist.MypetInfos);
            }

        }

        private async ETTask<ReadyFightInfo> InitDrop(BattleSubTypeEnum typeEnum)
        {
            var prepareWarManager = GameDocument.Instance.PrepareWarManager;
            ReadyFightInfo readyFightInfo = new ReadyFightInfo();
            TeamNumEnum numEnum = TeamNumEnum.TneTeamNull;
            Btn_PrepareWar_ButtonEx.gameObject.SetActive(typeEnum != BattleSubTypeEnum.BsteLtcpTeam);
            if (prepareWarManager != null && prepareWarManager.TeamInfos != null)
            {
                List<TeamNumEnum> teamNums = GameDocument.Instance.PrepareWarManager.GetTeamNumbersByBattleSub(typeEnum);
                switch (typeEnum)
                {
                    case BattleSubTypeEnum.BsteMainLineCheckPoint:
                    case BattleSubTypeEnum.BsteEndlessSpire:
                    case BattleSubTypeEnum.BsteForeignInvasion:
                    case BattleSubTypeEnum.BsteBossTower:
                    case BattleSubTypeEnum.BsteResourceCopy:
                    case BattleSubTypeEnum.BstePointCopy:
                    case BattleSubTypeEnum.BsteEpisodeGeneral:
                        {
                            //新手引导断线重连先发的刷新队伍但是还没宠物数据等宠物数据
                            if (GameDocument.Instance.PetViewManager.IsGetAllPetData == false)
                            {
                                await Awaiters.Until(() => GameDocument.Instance.PetViewManager.IsGetAllPetData);
                            }
                            var select = prepareWarManager.Selection;
                            List<string> names = new List<string>();
                            for (int i = 0; i < prepareWarManager.TeamInfos.Count; i++)
                            {
                                names.Add(prepareWarManager.TeamInfos[i].GetTeamName());
                            }
                            comboBox.InitStr(names, select, false, DropBtn.AssetList.DropBtnItem2, false, () => { TipsView.ShowTipsView(GameDocument.Instance.StrLib[2336]); });
                            var curTeamInfo = GameDocument.Instance.PrepareWarManager.TeamInfos[GameDocument.Instance.PrepareWarManager.Selection];
                            numEnum = curTeamInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TteCommon;
                        }
                        break;
                    case BattleSubTypeEnum.BstePatrol:
                        {
                            var curTeamInfo = GameDocument.Instance.PrepareWarManager.PatrolTeamInfo;
                            numEnum = curTeamInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                                }
                                else
                                {
                                    petInfo = GameDocument.Instance.PatrolManager.ChamberPets.FirstOrDefault((it) => it.petProto.Id == item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1, true));
                                    }
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TtePatrol;
                        }
                        break;
                    case BattleSubTypeEnum.BsteTraining:
                        {
                            var curTeamInfo = GameDocument.Instance.PrepareWarManager.TrainingTeamInfo;
                            numEnum = curTeamInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                                }
                                else
                                {
                                    petInfo = GameDocument.Instance.TrainingManager.HelpPets.FirstOrDefault((it) => it.petProto.Id == item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1, true));
                                    }
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TteTraining;
                        }
                        break;
                    case BattleSubTypeEnum.BsteBreaveChallenge:
                        {
                            var curTeamInfo = GameDocument.Instance.PrepareWarManager.BraveChallengeTeamInfo;
                            numEnum = curTeamInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    var remainPet = GameDocument.Instance.CourageTrialManager.RemainPet.FirstOrDefault(s => s != null && s.PetId == petInfo.petProto.Id);
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, remainPet != null ? remainPet.RemainHpRate : 1000));
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TteCourageTrial;
                        }
                        break;
                    case BattleSubTypeEnum.BsteMineFight:
                        {
                            var select = prepareWarManager.UsedMineTeamIndex;
                            List<string> names = new List<string>();
                            for (int i = 0; i < prepareWarManager.MiningAreaTeamInfos.Count; i++)
                            {
                                names.Add(prepareWarManager.MiningAreaTeamInfos[i].GetTeamName());
                            }
                            comboBox.InitStr(names, select, false, DropBtn.AssetList.DropBtnItem2, false, () => { TipsView.ShowTipsView(GameDocument.Instance.StrLib[2336]); });
                            var curTeamInfo = GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex];
                            numEnum = curTeamInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TteMine;
                        }
                        break;
                    case BattleSubTypeEnum.BsteArena:
                        //teamType = TeamTypeEnum.TteArena;
                        break;
                    case BattleSubTypeEnum.BsteTheWar:
                        {
                            var thewar = GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse;
                            var theWarAllTeam = await GameDocument.Instance.TheWarManager.Environment.TeamManager.BeginGetAttackTeamDataList();
                            List<string> names = new List<string>();
                            foreach (var team in theWarAllTeam)
                            {
                                names.Add(GameDocument.Instance.StrLib[team.TeamName]);
                            }
                            comboBox.InitStr(names, thewar.IndexInTeamList, false, DropBtn.AssetList.DropBtnItem2, false, () => { TipsView.ShowTipsView(GameDocument.Instance.StrLib[2336]); }, true);
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in thewar.GetTeamSlotList())
                            {
                                var petInfo = item.GetPetInfo();
                                if (petInfo != null)
                                {
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo.ToDisplayData(), battleType, petInfo.HPFactor));
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TteTheWar;
                        }
                        break;
                    case BattleSubTypeEnum.BsteNewForeignInvasion:
                        {
                            var tempInfo = GameDocument.Instance.PrepareWarManager.ForeignInvasionTeamInfo;
                            numEnum = tempInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in tempInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    var battleRemainPet = GameDocument.Instance.ForeignInvasionManager.BattlePets.FirstOrDefault((it) => it.PetId == item.PetIdx);
                                    if (battleRemainPet != null)
                                    {
                                        readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, battleRemainPet.RemainHpRate));
                                    }
                                    else
                                    {
                                        readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, 1000));
                                    }
                                }
                            }
                            readyFightInfo.teamTypeEnum = TeamTypeEnum.TteForeignInvasion;
                        }
                        break;
                    case BattleSubTypeEnum.BsteEpisodeSpecial:
                        {
                            var curTeamInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(teamNums[0]);
                            numEnum = curTeamInfo.TeamNum;
                            readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                            foreach (var item in curTeamInfo.PetMap)
                            {
                                var petInfo = GameDocument.Instance.MainLineEpisodeManager.FindPetInfoByIdx(item.PetIdx);
                                if (petInfo != null)
                                {
                                    readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                                }
                            }
                            TeamTypeEnum teamType = GameDocument.Instance.PrepareWarManager.GetTeamTypeByTeamNumer(numEnum);
                            readyFightInfo.teamTypeEnum = teamType;
                        }
                        break;
                    default://处理通用逻辑只有一支队伍
                        {
                            if (teamNums.Count == 1)
                            {
                                var curTeamInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(teamNums[0]);
                                numEnum = curTeamInfo.TeamNum;
                                readyFightInfo.MypetInfos = new List<ReadyFightPetInfo>();
                                foreach (var item in curTeamInfo.PetMap)
                                {
                                    var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                                    if (petInfo != null)
                                    {
                                        readyFightInfo.MypetInfos.Add(new ReadyFightPetInfo(petInfo, battleType, -1));
                                    }
                                }
                                TeamTypeEnum teamType = GameDocument.Instance.PrepareWarManager.GetTeamTypeByTeamNumer(numEnum);
                                readyFightInfo.teamTypeEnum = teamType;
                            }
                            else
                            {
                                Debug.LogError($"未实现{typeEnum}的逻辑");
                            }
                        }
                        break;
                }
            }
            PrepareEmptySlotController.SetTeamNum(numEnum);
            return readyFightInfo;
        }

        protected override void OnShow()
        {

            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
            EventManager.Regist(ETModel.EventId.TheWarTeamUpdate, OnTheWarUpdate);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
            EventManager.UnRegist(ETModel.EventId.TheWarTeamUpdate, OnTheWarUpdate);
            Btn_Battle_ButtonEx.interactable = true;
            serverPetDisplays.Clear();
            SetMagicShown(true);
        }

        protected override void OnClickMask()
        {

        }

        private async void OnTheWarUpdate()
        {
            var petlist = await InitDrop(battleType);
            ReadyFightTeamController.SetTeamInfo(petlist.teamTypeEnum, battleType, petlist.MypetInfos);
        }
        private async void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            var petlist = await InitDrop(battleType);
            ReadyFightTeamController.SetTeamInfo(petlist.teamTypeEnum, battleType, petlist.MypetInfos);
        }

        public void SetData(BattleSubTypeEnum type, int FightMakeId, params string[] paramList)
        {
            var reward = GameDocument.Instance.FightConfigManager.GetWinRewards(FightMakeId);
            int dynamicLvl = GameDocument.Instance.PrepareWarManager.GetDynamicLvl(type);
            List<ReadyFightPetInfo> display = GetDisplayPet(type, FightMakeId, dynamicLvl);
            if (type == BattleSubTypeEnum.BsteBreaveChallenge)
            {
                display = display.OrderByDescending(s => s.Blood * 10000 + s.PetDisplay.PetConfig.petid).ToList();
            }
            else if (type == BattleSubTypeEnum.BsteTheWar)
            {
                LogicCell_FootHold logicCell_FootHold = null;
                if (type == BattleSubTypeEnum.BsteTheWar)
                {
                    if (paramList.Length == 3)
                    {
                        int x = 0;
                        int.TryParse(paramList[0], out x);
                        int y = 0;
                        int.TryParse(paramList[1], out y);
                        var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(new UnityEngine.Vector2Int() { x = x, y = y });
                        logicCell_FootHold = cell as LogicCell_FootHold;
                    }
                }
                if (logicCell_FootHold != null)
                {
                    foreach (var it in display)
                    {
                        var isShow = logicCell_FootHold.GetFormPetHp(it.PetDisplay.InsId, out int hp);
                        if (isShow)
                        {
                            it.SetBlood(hp);
                        }
                        else
                        {
                            it.SetBlood(-1);
                        }
                    }
                }
            }
            SetDataBase(type, display, reward, GameDocument.Instance.FightConfigManager.GetWinConditionDes(FightMakeId), GameDocument.Instance.FightConfigManager.GetFightMakeName(FightMakeId), FightMakeId, 0, paramList);
        }

        private List<ReadyFightPetInfo> GetDisplayPet(BattleSubTypeEnum type, int FightMakeId, int dynamicLvl)
        {
            var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(FightMakeId, dynamicLvl);
            var display = new List<ReadyFightPetInfo>();
            foreach (var it in enemys)
            {
                var petDisplay = new PetDisplay(it.petCfgId, it.petLevel, it.petRarity, it.petUpLvl, it.petEvolutionLvl, it.petIndex);
                //if (type == BattleSubTypeEnum.BsteBreaveChallenge)//勇气试炼现在是由服务器发下的
                //{
                //    bool isFind = false;
                //    foreach (var boss in GameDocument.Instance.CourageTrialManager.ChallengeProgress.Boss)
                //    {
                //        if (boss.PetId == it.petIndex)
                //        {
                //            isFind = true;
                //            display.Add(new ReadyFightPetInfo(petDisplay, type, boss.RemainHpRate));
                //            break;
                //        }
                //    }
                //    if (!isFind)
                //    {
                //        display.Add(new ReadyFightPetInfo(petDisplay, type, 1000));
                //    }
                //}
                //else
                {
                    display.Add(new ReadyFightPetInfo(petDisplay, type, -1));
                }
            }

            return display;
        }
        public void SetDataWithDisable(BattleSubTypeEnum type, int FightMakeId, bool enableBtn, params string[] paramList)
        {
            Btn_Battle_ButtonEx.interactable = enableBtn;
            SetData(type, FightMakeId, paramList);
        }
        public void SetServerData(BattleSubTypeEnum type, IList<BattlePetData> enemys, IList<RewardView> reward, string boosId, params string[] paramList)
        {
            serverPetDisplays.Clear();
            List<ReadyFightPetInfo> couargeItems = new List<ReadyFightPetInfo>();
            string title = string.Empty;
            string desc = string.Empty;
            long sumFight = 0;
            if (enemys != null)
            {
                LogicCell_FootHold logicCell_FootHold = null;
                if (type == BattleSubTypeEnum.BsteTheWar)
                {
                    if (paramList.Length == 3)
                    {
                        int x = 0;
                        int.TryParse(paramList[0], out x);
                        int y = 0;
                        int.TryParse(paramList[1], out y);
                        var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(new UnityEngine.Vector2Int() { x = x, y = y });
                        logicCell_FootHold = cell as LogicCell_FootHold;
                        title = GameDocument.Instance.StrLib[logicCell_FootHold.TileNameLocal];
                        int pvpFightMakeId = (int)cell.GetProperty(ETModel.Proto.TheWarCellPropertyEnum.TwcpPvpFightMakeId);
                        desc = GameDocument.Instance.FightConfigManager.GetWinConditionDes(pvpFightMakeId);
                    }
                }

                foreach (var it in enemys)
                {
                    sumFight += it.Ability;
                    bool isFind = false;
                    bool isBosss = boosId != null && boosId == it.PetId;
                    var petDisplay = new PetDisplay(it.PetCfgId, it.PetLevel, it.PetRarity, it.Awake, it.EvolveLv, null, it.Ability);
                    serverPetDisplays.Add(petDisplay);
                    switch (type)
                    {
                        case BattleSubTypeEnum.BsteBreaveChallenge:
                            foreach (var boss in GameDocument.Instance.CourageTrialManager.ChallengeProgress.Boss)
                            {
                                if (boss.PetId == it.PetId)
                                {
                                    isFind = true;
                                    couargeItems.Add(new ReadyFightPetInfo(petDisplay, type, boss.RemainHpRate));
                                    break;
                                }
                            }
                            int progress = int.Parse(paramList[0]);
                            Excel.BraveChallengePoint pointCfg = GameDocument.Instance.CourageTrialManager.GetChallengePointCfg(progress);
                            title = GameDocument.Instance.StrLib[pointCfg.title];
                            desc = GameDocument.Instance.StrLib[pointCfg.windesc];
                            break;
                        case BattleSubTypeEnum.BsteNewForeignInvasion:
                            int buildId = 0;
                            int.TryParse(paramList[0], out buildId);
                            if (GameDocument.Instance.ForeignInvasionManager.AttackBuildInfo.ContainsKey(buildId))
                            {
                                GameDocument.Instance.ForeignInvasionManager.CurAttckBuildId = buildId;
                                m_CurAttackSelfBuildInfo = GameDocument.Instance.ForeignInvasionManager.AttackBuildInfo[buildId];
                                title = string.Format(GameDocument.Instance.StrLib[877], m_CurAttackSelfBuildInfo.CurWave);
                                desc = GameDocument.Instance.ForeignInvasionManager.GetWinConditionDes(buildId);
                                var remainPet = m_CurAttackSelfBuildInfo.monsterbattleRemainPets.FirstOrDefault(s => s.PetId == it.PetId);
                                if (remainPet != null)
                                {
                                    couargeItems.Add(new ReadyFightPetInfo(petDisplay, type, remainPet.RemainHpRate));
                                }
                                else
                                {
                                    couargeItems.Add(new ReadyFightPetInfo(petDisplay, type, 1000));
                                }
                            }
                            break;
                        case BattleSubTypeEnum.BsteTheWar:
                            {
                                if (logicCell_FootHold != null)
                                {
                                    var isShow = logicCell_FootHold.GetFormPetHp(it.PetId, out int hp);
                                    if (isShow)
                                    {
                                        couargeItems.Add(new ReadyFightPetInfo(petDisplay, type, hp));
                                    }
                                    else
                                    {
                                        couargeItems.Add(new ReadyFightPetInfo(petDisplay, type, -1));
                                    }
                                }
                            }
                            break;
                    }
                    if (!isFind && (type == BattleSubTypeEnum.BsteBreaveChallenge || type == BattleSubTypeEnum.BsteMagicthron))
                    {
                        couargeItems.Add(new ReadyFightPetInfo(petDisplay, type, 1000));
                    }
                }
                if (type == BattleSubTypeEnum.BsteTheWar)//因为远征服务器只发了阵容特殊处理
                {
                    IEnemyFightPowerManger fightPowerManger = GameDocument.Instance.GetEnemyPowerManager(type);
                    if (fightPowerManger != null)
                    {
                        var list = fightPowerManger.GetMonsterBuffs(paramList);
                        sumFight = FightPowerUtils.GetPetSumFighting(serverPetDisplays, true, true, list);
                    }
                }
                SetDataBase(type, couargeItems, reward, desc, title, 0, sumFight, paramList);
            }
        }
        public void SetPatrolData(PatrolMapEnum patrolType, int FightMakeId, params string[] paramList)
        {
            var patrolManager = GameDocument.Instance.PatrolManager;
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterDifficulty>()["id"][Mathf.Max(1, GameDocument.Instance.MainLineManager.LastOperationt)];
            if (patrolManager.MaxGreed.greed <= patrolManager.GetGreedValue())
            {
                normalGreedNode_ContentSizeFitter.gameObject.SetActive(false);
                greedMaxNode.gameObject.SetActive(true);

                greedValue.text = GameDocument.Instance.StrLib[1907];
                fightUpValue.text = "+0%";
                Btn_Provoke_ButtonEx.interactable = false;
            }
            else
            {
                Btn_Provoke_ButtonEx.interactable = true;
                normalGreedNode_ContentSizeFitter.gameObject.SetActive(true);
                greedMaxNode.gameObject.SetActive(false);

                greedValue.text = ("+" + patrolManager.PatrolConfig.irritategreed);
                int currentGreed = patrolManager.GetGreedValue();
                int willGreed = currentGreed + patrolManager.PatrolConfig.irritategreed;
                int currentAddition = patrolManager.PatrolGreeddData(currentGreed).abilityaddtion;
                int willAddition = patrolManager.PatrolGreeddData(willGreed).abilityaddtion;
                fightUpValue.text = $"+{((willAddition - currentAddition) / PropertyUtil.PROPERTY_PERSENT_RATE)}%";
            }

            List<List<int>> rewardList = null;

            if (patrolType == PatrolMapEnum.Boss)
            {
                rewardList = config.patrolfixedbossreward;
            }
            else if (patrolType == PatrolMapEnum.Bastard)
            {
                rewardList = config.patrolfixedbastardreward;
            }
            List<RewardView> rewards = new List<RewardView>();
            if (rewardList != null)
            {
                foreach (var it in rewardList)
                {
                    var rewardView = new RewardView(it);
                    rewards.Add(rewardView);
                }
            }
            List<ReadyFightPetInfo> display = GetDisplayPet(BattleSubTypeEnum.BstePatrol, FightMakeId, GameDocument.Instance.FightManager.MonsterDifficultyDic[EnumFunction.Patrol].Level);

            SetDataBase(BattleSubTypeEnum.BstePatrol, display, rewards, GameDocument.Instance.FightConfigManager.GetWinConditionDes(FightMakeId), GameDocument.Instance.FightConfigManager.GetFightMakeName(FightMakeId), FightMakeId, 0, paramList);

        }

        /// <summary>
        /// 支持配置表奖励
        /// </summary>
        /// <param name="subTypeEnum"></param>
        /// <param name="fightMakeId"></param>
        /// <param name="rewards"></param>
        /// <param name="paramList"></param>
        public void SetData(BattleSubTypeEnum subTypeEnum, int fightMakeId, List<List<int>> rewards, params string[] paramList)
        {
            if (rewards == null)
            {
                return;
            }

            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var it in rewards)
            {
                rewardViews.Add(new RewardView(it));
            }
            int dynamicLvl = GameDocument.Instance.PrepareWarManager.GetDynamicLvl(subTypeEnum);
            List<ReadyFightPetInfo> display = GetDisplayPet(subTypeEnum, fightMakeId, dynamicLvl);
            SetDataBase(subTypeEnum, display, rewardViews, GameDocument.Instance.FightConfigManager.GetWinConditionDes(fightMakeId), GameDocument.Instance.FightConfigManager.GetFightMakeName(fightMakeId), fightMakeId, 0, paramList);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="FightMakeId"></param>
        /// <param name="sumFightPower">服务器阵容时需要传入战力</param>
        /// <param name="paramList"></param>
        private async void SetEnemyAbility(BattleSubTypeEnum type, int FightMakeId, long sumFightPower, params string[] paramList)
        {
            long sumFightValue = sumFightPower;
            enemyBuffs.Clear();
            proprertyAddition.Clear();
            if (sumFightValue > 0)
            {
                ReadyFightRedTeamController.SetNumber(sumFightValue);
                return;
            }
            int DynamicLvl = GameDocument.Instance.PrepareWarManager.GetDynamicLvl(type);
            IEnemyFightPowerManger fightPowerManger = GameDocument.Instance.GetEnemyPowerManager(type);
            if (fightPowerManger == null)
            {//一般情况，没有buff和属性加成，直接由客户端算
                sumFightValue = FightPowerUtils.GetFightMakeSumFight(FightMakeId, DynamicLvl, enemyBuffs, proprertyAddition);
            }
            else
            {
                if (fightPowerManger.IsMonseterPowerFromSever)//需要请求协议
                {
                    var response = await GameDocument.Instance.PrepareWarManager.CSPreWarInfo(type, paramList);
                    if (response.Ability != 0)//服务端直接发送战力
                    {
                        sumFightValue = response.Ability;
                    }
                    else//服务端只发送buff或者属性加成
                    {
                        foreach (var item in response.Buffs)
                        {
                            enemyBuffs.Add(new Vector2Int() { x = item.BuffCfgId, y = Mathf.Max(1, item.BuffCount) });
                        }
                        for (int i = 0; i < response.ExtendProp.PropDict.Keys.count; i++)
                        {
                            proprertyAddition.Add(new List<int>() { (int)response.ExtendProp.PropDict.Keys[i], (int)response.ExtendProp.PropDict.Values[i] });
                        }
                        sumFightValue = FightPowerUtils.GetFightMakeSumFight(FightMakeId, DynamicLvl, enemyBuffs, proprertyAddition);
                    }
                }
                else
                {
                    var buffs = fightPowerManger.GetMonsterBuffs(paramList);
                    sumFightValue = FightPowerUtils.GetFightMakeSumFight(FightMakeId, DynamicLvl, buffs);
                }
            }
            ReadyFightRedTeamController.SetNumber(sumFightValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enemys"></param>
        /// <param name="reward"></param>
        /// <param name="desc"></param>
        /// <param name="title"></param>
        /// <param name="FightMakeId">管卡配置id</param>
        /// <param name="paramList"></param>
        public async void SetDataBase(BattleSubTypeEnum type, IList<ReadyFightPetInfo> enemys, IList<RewardView> reward, string desc, string title, int FightMakeId, long serverSumFightPower, params string[] paramList)
        {
            switch (type)
            {
                case BattleSubTypeEnum.BsteMagicthron:
                    //TextBattle.text = GameDocument.Instance.StrLib[608];
                    TextProvoke.text = GameDocument.Instance.StrLib[6568];
                    break;
                default:
                    //TextBattle.text = GameDocument.Instance.StrLib[608];
                    TextProvoke.text = GameDocument.Instance.StrLib[609];
                    break;
            }
            BtnPass_ButtonEx.gameObject.SetActive(type == BattleSubTypeEnum.BsteMainLineCheckPoint || type == BattleSubTypeEnum.BsteEndlessSpire);
            Btn_Provoke_ButtonEx.gameObject.SetActive(type == BattleSubTypeEnum.BstePatrol || type == BattleSubTypeEnum.BsteMagicthron);
            if (type == BattleSubTypeEnum.BsteMagicthron)
            {
                greedMaxNode.gameObject.SetActive(false);
            }
            TheWarTtileBg.gameObject.SetActive(type == BattleSubTypeEnum.BsteTheWar);
            TheWarconsume_ContentSizeFitter.gameObject.SetActive(type == BattleSubTypeEnum.BsteTheWar);
            Btn_TrainBag_ButtonEx.gameObject.SetActiveEx(type == BattleSubTypeEnum.BsteTraining);
            if (type == BattleSubTypeEnum.BsteTheWar)
            {
                if (paramList.Length == 3)
                {
                    int.TryParse(paramList[2], out int CostStamia);
                    TheWarconsumeText_RollNumberText.SetText(CostStamia);
                }
                else
                {
                    TheWarconsume_ContentSizeFitter.gameObject.SetActive(false);
                }
            }

            comboBox.gameObject.SetActive(type != BattleSubTypeEnum.BsteBreaveChallenge && type != BattleSubTypeEnum.BsteActivityBoss
                && type != BattleSubTypeEnum.BstePatrol && type != BattleSubTypeEnum.BsteNewForeignInvasion && type != BattleSubTypeEnum.BsteMagicthron
                && type != BattleSubTypeEnum.BsteTraining && type != BattleSubTypeEnum.BsteLtcpTeam && type != BattleSubTypeEnum.BsteOfferReward &&
                 type != BattleSubTypeEnum.BsteEpisodeSpecial && type != BattleSubTypeEnum.BsteFestivalBoss);

            battleType = type;
            TitleText_LocalizationText.text = title;
            WinDesc_Text.text = desc;
            values = paramList;

            if (reward != null)
            {
                if (GameDocument.Instance.FightManager != null)
                {
                    if (type == BattleSubTypeEnum.BsteResourceCopy)
                    {
                        foreach (var item in reward)
                        {
                            item.Num = (int)(item.Num * (1 + GameDocument.Instance.PlayerManager.VipAddition.rescopyexaddtion / 100.0f));
                        }
                    }
                    PoolGrid_UIControlPool.UpdateList<RewardView, CommItem>(reward);
                }
            }

            //敌方阵容
            ReadyFightRedTeamController.SetRedTeamInfo(enemys);

            SetEnemyAbility(type, FightMakeId, serverSumFightPower, paramList);
            var petlist = await InitDrop(battleType);

            if (ReadyFightTeamController != null)
            {
                ReadyFightTeamController.SetTeamInfo(petlist.teamTypeEnum, battleType, petlist.MypetInfos);
            }
            ///设置跳过战斗
            var setting = GameDocument.Instance.PrepareWarManager.GetJumpBattleSetting(type);
            ShowJumpBattle(setting.WhetherFunction, setting.IsSelected, setting.EnableJump, setting.Tip, (isOn) =>
            {
                if (battleType != BattleSubTypeEnum.BsteNull)
                    GameDocument.Instance.PrepareWarManager.SetJumpBattle(battleType, isOn);
            });

            if (battleType == BattleSubTypeEnum.BsteEndlessSpire && Btn_Battle_ButtonEx.interactable)
            {
                EventManager.Dispatch(HotfixEventId.OnReadyFightViewOpen_EndlessLayer, GameDocument.Instance.EndlessSpireManager.SaveSpireLv);
            }
        }
        #region 跳过战斗

        private void OnDisableJumpBattle()
        {
            TipsView.ShowTipsView(jumpBattleTip);
        }

        public void ShowJumpBattle(bool isShow = false, bool isJump = false, bool isEnable = true, string tip = null, Action<bool> action = null)
        {
            JumpBattle.gameObject.SetActive(isShow);
            if (isShow)//没有跳过功能的不执行下面逻辑
            {
                JumpBattleAction = action;
                JumpBattle.isOn = isJump;
                jumpBattleTip = tip;
                if (!string.IsNullOrEmpty(tip))
                {
                    JumpTip.text = tip;
                    JumpTip.gameObject.SetActive(true);
                }
                else
                {
                    JumpTip.gameObject.SetActive(false);
                }
                JumpBattle.interactable = isEnable;
                JumpMaskBtn_ButtonEx.gameObject.SetActive(!isEnable);
            }
            else
            {
                JumpBattle.isOn = false;
            }
        }
        #endregion
        /// <summary>
        /// 更新敌人血量 暂时没用
        /// </summary>
        /// <param name="keyValuePairs"></param>
        public void SetTheWarEnemyBlood(Dictionary<string, int> keyValuePairs)
        {
            if (ReadyFightRedTeamController != null)
            {
                ReadyFightRedTeamController.UpdateBlood(keyValuePairs);
            }
        }

        /// <summary>
        /// 设置挑衅按钮是否显示
        /// </summary>
        /// <param name="show"></param>
        public void SetProvokeShown(bool show)
        {
            Btn_Provoke_ButtonEx.gameObject.SetActive(show);
        }

        /// <summary>
        /// 魔法王座关卡不能打增加的处理
        /// </summary>
        /// <param name="show"></param>
        public void SetMagicShown(bool show)
        {
            RewardInfo.gameObject.SetActive(show);
            TitlInfo.gameObject.SetActive(show);
            Btn_PrepareWar_ButtonEx.gameObject.SetActive(show);
            Btn_Battle_ButtonEx.gameObject.SetActive(show);
        }

        public void SetTitleText(string text)
        {
            TitleText_LocalizationText.text = text;
        }
    }
}
