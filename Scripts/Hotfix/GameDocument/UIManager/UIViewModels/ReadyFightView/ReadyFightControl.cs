using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public partial class ReadyFightControl : UIControllerBase
    {

        [UIFieldInit("comboBox")]
        public ETHotfix.DropBtn comboBox;
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.Outline TitleText_Outline;
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.Text TitleText_Text;
        [UIFieldInit("TitleText")]
        public UnityEngine.UI.ContentSizeFitter TitleText_ContentSizeFitter;
        [UIFieldInit("Provocative")]
        public UnityEngine.UI.Image Provocative_Image;
        [UIFieldInit("Provocative")]
        public UnityEngine.UI.Button Provocative_Button;
        [UIFieldInit("Challenge")]
        public UnityEngine.UI.Image Challenge_Image;
        [UIFieldInit("Challenge")]
        public UnityEngine.UI.Button Challenge_Button;
        [UIFieldInit("Btn_BattlePreparation")]
        public UnityEngine.UI.Button Btn_BattlePreparation;
        [UIFieldInit("Btn_Close")]
        public UnityEngine.UI.Button Btn_Close;
        [UIFieldInit("TeamSelect")]
        public ETHotfix.DropBtn TeamSelect;
        [UIFieldInit("EnemyItem")]
        public List<ETHotfix.ReadyFightViewPetItem> EnemyItem;
        [UIFieldInit("WinDesc")]
        public UnityEngine.UI.Text WinDesc_Text;
        [UIFieldInit("WinDesc")]
        public UnityEngine.UI.ContentSizeFitter WinDesc_ContentSizeFitter;
        [UIFieldInit("CommItem")]
        public List<ETHotfix.CommItem> CommItem;
        [UIFieldInit("RaidersBtn")]
        public UnityEngine.UI.Image RaidersBtn_Image;
        [UIFieldInit("RaidersBtn")]
        public UnityEngine.UI.Button RaidersBtn_Button;
        [UIFieldInit("Number")]
        public Text NumberText;
        [UIFieldInit("unknownText")]
        public Text unknownText;
        [UIFieldInit("EnemyLoopList")]
        public SuperScrollView.LoopListView EnemyLoopList_LoopListView;
        [UIFieldInit("CommentController")]
        public CommentController commentController;

        [UIFieldInit("SkillBtnGroup")]
        public SkillBtnGroupController SkillBtnGroup;
        [UIFieldInit("PoolGrid")]
        public UIControlPool controlPool;

        private string iBattleIdx;
        private Proto.BattleSubTypeEnum battleType;
        private string[] values;
        public System.Action HideAction;

        private CommentTypeEnum CommentType;
        private int CommentLinkId;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                HideAction?.Invoke();
            });
            Btn_BattlePreparation.onClick.Add(() =>
            {
                TeamTypeEnum team = battleType == BattleSubTypeEnum.BsteBreaveChallenge ? TeamTypeEnum.TteCourageTrial : TeamTypeEnum.TteCommon;
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(battleType, team);
            });
            TeamSelect.OnClickItem += TeamSelect_OnClickItem;

            //挑衅
            Provocative_Button.onClick.Add(() =>
            {
                if (battleType == BattleSubTypeEnum.BstePatrol)//服务器记录了当前在哪个点 只需要告诉是0挑战  1挑衅
                {
                    SetValues(1);
                    GameDocument.Instance.FightManager.TosFightEnter(battleType, false, values);
                }
                HideAction?.Invoke();
            });
            //挑战
            Challenge_Button.onClick.Add(() =>
            {
                if (battleType == BattleSubTypeEnum.BstePatrol)
                {
                    SetValues(0);
                    GameDocument.Instance.FightManager.TosFightEnter(battleType, false, values);
                }
                else
                {
                    GameDocument.Instance.FightManager.TosFightEnter(battleType, false, values);
                }
                HideAction?.Invoke();
            });

            RaidersBtn_Button.onClick.Add(() =>
            {
                var view = GameDocument.Instance.UIManager.ShowUI<MainLinePassRole>();
                view.SetData(battleType, values);
            });
        }
        private void TeamSelect_OnClickItem(DropBtnItem sender)
        {
            var prepareWarManager = GameDocument.Instance.PrepareWarManager;
            prepareWarManager.Selection = sender.Index;
            InitDrop();
        }

        protected override void OnShow()
        {
            Challenge_Button.gameObject.SetActive(true);
            Provocative_Button.gameObject.SetActive(false);
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
            GameDocument.Instance.CommentManager.OnCommentCountUpdate += CommentManager_OnCommentCountUpdate;
        }

        private void CommentManager_OnCommentCountUpdate(int commentCount)
        {
            Debug.Log("评论数：" + commentCount);
        }

        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            InitDrop();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
            GameDocument.Instance.CommentManager.OnCommentCountUpdate -= CommentManager_OnCommentCountUpdate;
        }
        private void InitDrop()
        {
            var prepareWarManager = GameDocument.Instance.PrepareWarManager;
            if (prepareWarManager != null && prepareWarManager.TeamInfos != null)
            {
                var select = prepareWarManager.Selection;
                List<string> names = new List<string>();
                for (int i = 0; i < prepareWarManager.TeamInfos.Count; i++)
                {
                    names.Add(prepareWarManager.TeamInfos[i].GetTeamName());
                }
                TeamSelect.InitStr(names, select, false, DropBtn.AssetList.DropBtnItemReady, false, () => { TipsView.ShowTipsView(GameDocument.Instance.StrLib[2336]); });


            }
        }
        public void SkillClickAction(PrepareWarSkillItem skillItem)
        {
            if (skillItem.SkillId == 0)
            {
                TeamTypeEnum team = TeamTypeEnum.TteCommon;
                switch (battleType)
                {
                    case BattleSubTypeEnum.BsteBreaveChallenge:
                        team = TeamTypeEnum.TteCourageTrial;
                        break;
                    case BattleSubTypeEnum.BsteTraining:
                    case BattleSubTypeEnum.BstePatrol:
                        GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(battleType);
                        return;
                }
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(battleType, team);
            }
            else
            {

            }
        }
        public void SetServerData(BattleSubTypeEnum type, List<BattlePetData> enemys, List<RewardView> reward, string boosId, params string[] paramList)
        {
            List<FightControlEnemyItemInfo> couargeItems = new List<FightControlEnemyItemInfo>();
            string title = string.Empty;
            string desc = string.Empty;
            long sumFight = 0;
            foreach (var it in enemys)
            {
                sumFight += it.Ability;
                bool isFind = false;
                bool isBosss = boosId == it.PetId;
                Dictionary<AttributeEnum, Fix64> valueDic = new Dictionary<AttributeEnum, Fix64>();
                for (int i = 0; i < it.PropDict.Keys.count; i++)
                {
                    valueDic.Add((AttributeEnum)it.PropDict.Keys[i], (Fix64)it.PropDict.Values[i]);
                }
                FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData logicPetData = BattleDataConverter.GetLogicPetDataByConfig
                    (it.PetCfgId, it.PetLevel, it.PetRarity, 0, isBosss, valueDic);

                switch (type)
                {
                    case BattleSubTypeEnum.BsteBreaveChallenge:
                        foreach (var boss in GameDocument.Instance.CourageTrialManager.ChallengeProgress.Boss)
                        {
                            if (boss.PetId == it.PetId)
                            {
                                isFind = true;
                                couargeItems.Add(new FightControlEnemyItemInfo() { blood = boss.RemainHpRate, data = logicPetData, battleSubTypeEnum = type });
                                break;
                            }
                        }
                        int progress = int.Parse(paramList[0]);
                        Excel.BraveChallengePoint pointCfg = GameDocument.Instance.CourageTrialManager.GetChallengePointCfg(progress);
                        title = GameDocument.Instance.StrLib[pointCfg.title];
                        desc = GameDocument.Instance.StrLib[pointCfg.windesc];
                        break;
                }
                if (!isFind)
                {
                    couargeItems.Add(new FightControlEnemyItemInfo() { blood = 1000, data = logicPetData, battleSubTypeEnum = type });
                }
            }
            SetDataBase(type, couargeItems, reward, desc, title, sumFight, paramList);
        }
        public void SetData(BattleSubTypeEnum type, int FightMakeId, params string[] paramList)
        {
            var fight = GameDocument.Instance.FightManager;
            var fightConfigManager = GameDocument.Instance.FightConfigManager;
            List<RewardView> rewards = null;
            string desc = string.Empty;
            List<FightControlEnemyItemInfo> couargeItems = new List<FightControlEnemyItemInfo>();
            string title = string.Empty;
            float sumFightValue = 0;
            if (fight != null)
            {
                int dynamicLvl = 1;
                switch (type)
                {
                    case BattleSubTypeEnum.BstePatrol:
                        dynamicLvl = fight.MonsterDifficultyDic[EnumFunction.Patrol].Level;
                        //dynamicStar = fight.MonsterDifficultyDic[EnumFunction.Patrol].Star;
                        break;
                    case BattleSubTypeEnum.BsteForeignInvasion:
                        dynamicLvl = fight.MonsterDifficultyDic[EnumFunction.ForeignInvasion].Level;
                        //dynamicStar = fight.MonsterDifficultyDic[EnumFunction.ForeignInvasion].Star;
                        break;

                }
                rewards = fightConfigManager.GetWinRewards(FightMakeId);

                desc = fightConfigManager.GetWinConditionDes(FightMakeId);
                var enemys = fightConfigManager.GetFightMakeEnemyForUI(FightMakeId, dynamicLvl);
                foreach (var it in enemys)
                {
                    if (type == BattleSubTypeEnum.BsteBreaveChallenge)
                    {
                        bool isFind = false;
                        foreach (var boss in GameDocument.Instance.CourageTrialManager.ChallengeProgress.Boss)
                        {
                            if (boss.PetId == it.petIndex)
                            {
                                isFind = true;
                                couargeItems.Add(new FightControlEnemyItemInfo() { blood = boss.RemainHpRate, data = it, battleSubTypeEnum = type });
                                break;
                            }
                        }
                        if (!isFind)
                        {
                            couargeItems.Add(new FightControlEnemyItemInfo() { blood = 1000, data = it, battleSubTypeEnum = type });
                        }
                    }
                    else
                    {
                        couargeItems.Add(new FightControlEnemyItemInfo() { blood = -1, data = it, battleSubTypeEnum = type });
                    }
                }
                if (type == BattleSubTypeEnum.BsteBreaveChallenge)
                {
                    couargeItems = couargeItems.OrderByDescending(s => s.blood * 10000 + s.data.petCfgId).ToList();
                }

                sumFightValue = FightPowerUtils.GetFightMakeSumFight(FightMakeId, dynamicLvl);//总战力
                title = GameDocument.Instance.FightConfigManager.GetFightMakeName(FightMakeId);
            }
            SetDataBase(type, couargeItems, rewards, desc, title, sumFightValue, paramList);

        }
        /// <summary>
        /// 基础接口
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enemys"></param>
        /// <param name="reward"></param>
        /// <param name="desc"></param>
        /// <param name="title"></param>
        /// <param name="sumFightValue"></param>
        /// <param name="paramList"></param>
        public void SetDataBase(BattleSubTypeEnum type, List<FightControlEnemyItemInfo> enemys, List<RewardView> reward, string desc, string title, float sumFightValue, params string[] paramList)
        {
            RaidersBtn_Button.gameObject.SetActive(type == BattleSubTypeEnum.BsteMainLineCheckPoint);
            Provocative_Button.gameObject.SetActive(type == BattleSubTypeEnum.BstePatrol);
            comboBox.gameObject.SetActive(type != BattleSubTypeEnum.BsteBreaveChallenge);
            //commentController.gameObject.SetActive(type == BattleSubTypeEnum.BsteMainLineCheckPoint || type == BattleSubTypeEnum.BsteEndlessSpire ||
            //    type == BattleSubTypeEnum.BsteBreaveChallenge);
            commentController.gameObject.SetActive(false);
            if (commentController.gameObject.activeSelf)
            {
                CommentType = CommentTypeEnum.CteMainLine;
                if (type == BattleSubTypeEnum.BsteEndlessSpire)
                {
                    CommentType = CommentTypeEnum.CteEndlessSpire;
                }
                else if (type == BattleSubTypeEnum.BsteBreaveChallenge)
                {
                    CommentType = CommentTypeEnum.CteBraveChallenge;
                }
                if (paramList.Length > 0)
                {
                    CommentLinkId = 0;
                    bool flag = int.TryParse(paramList[0], out CommentLinkId);
                    if (flag && CommentLinkId != 0)
                    {
                        commentController.SetData(CommentType, CommentLinkId);
                    }
                }
            }
            battleType = type;
            values = paramList;
            var fight = GameDocument.Instance.FightManager;
            var fightConfigManager = GameDocument.Instance.FightConfigManager;
            if (fight != null)
            {
                if (type == BattleSubTypeEnum.BsteResourceCopy)
                {
                    foreach (var item in reward)
                    {
                        item.Num = (int)(item.Num * (1 + GameDocument.Instance.PlayerManager.VipAddition.rescopyexaddtion / 100.0f));
                    }
                }
                controlPool.UpdateList<RewardView, CommItem>(reward);
                //for (int i = 0; i < reward.Count; i++)
                //{
                //    CommItem item = TryGetAwardItem(i);
                //    item.gameObject.SetActive(i < reward.Count);
                //    if (i < reward.Count)
                //    {
                //        item.SetRewardView(reward[i]);
                //    }
                //}

                WinDesc_Text.text = desc;
                EnemyLoopList_LoopListView.UpdateList<FightControlEnemyItemInfo, ReadyFightControlEnemyItem>(this, enemys);
                EnemyLoopList_LoopListView.MovePanelToItemIndex(0, 0);

                NumberText.gameObject.SetActive(sumFightValue > 0);
                NumberText.text = sumFightValue.ToKMString();
                unknownText.gameObject.SetActive(sumFightValue <= 0);
                unknownText.text = "?";
                TitleText_Text.text = title;
            }
            TeamTypeEnum teamType = GameDocument.Instance.PrepareWarManager.GetTeamTypeByBattleSubType(battleType);
            SkillBtnGroup.SetData(teamType, battleType);
            InitDrop();
        }
        private void SetValues(int number)
        {
            var value = values.ToList();
            value.Add(number.ToString());
            values = value.ToArray();
        }
        //private CommItem TryGetAwardItem(int index)
        //{
        //    if (CommItem.Count <= index)
        //    {
        //        CommItem item = CreateChildController<CommItem>(AssetList.CommItem, CommItem[0].gameObject.transform.parent);
        //        CommItem.Add(item);
        //    }
        //    return CommItem[index];
        //}
        public void EnableBtn(bool enable)
        {
            Challenge_Button.interactable = enable;
            //if (enable)
            //{
            //    commentController.Show();
            //}
            //else
            //{
            //    commentController.Hide();
            //}
        }
    }
}
