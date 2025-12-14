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
using ETHotfix.PetUtils;
using ETModel;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public partial class ArenaSelfPlayerItem : UIControllerBase
    {
        public enum FightEditorModel
        {
            Null,//未进入编辑模式
            FirstStep,// 编辑阶段1
            SecondStep
        }

        [UIFieldInit("CancleChangeOrderBtn")]
        private ButtonEx CancleChangeOrderBtn;
        [UIFieldInit("ChangeOrderBtn")]
        private ButtonEx ChangeOrderBtn;
        [UIFieldInit("TeamToggles1")]
        private GameObject TeamToggles1;
        [UIFieldInit("TeamToggles2")]
        private GameObject TeamToggles2;
        [UIFieldInit("ChangeTeamToggle1s")]
        private List<Toggle> ChangeTeamToggle1s;
        [UIFieldInit("ChangeTeamToggle2s")]
        private List<Toggle> ChangeTeamToggle2s;

        [UIFieldInit("headIcon")]
        private AvatarController headIcon;
        [UIFieldInit("Toggles")]
        private List<Toggle> Toggles;
        [UIFieldInit("TeamToggles")]
        private GameObject TeamToggles;
        [UIFieldInit("DanName")]
        private Text DanName;
        [UIFieldInit("PetGrid")]
        private UIControlPool Pool;
        [UIFieldInit("BattlePower")]
        private Text BattlePower;
        [UIFieldInit("Name")]
        private Text Name;
        [UIFieldInit("RankNumber")]
        private Text RankNumber;
        [UIFieldInit("NotRankList")]
        private GameObject NotRankList;
        [UIFieldInit("RankItem")]
        private GameObject RankItem;
        [UISerializable]
        private bool IsAttack = false;
        [UISerializable]
        private bool IsControl = false;
        PlayerManager playerManager;
        List<CommPetItem> commPetItems = new List<CommPetItem>();
        List<IPetDisplay> petInfos = new List<IPetDisplay>();
        Dictionary<TeamNumEnum, List<IPetDisplay>> teamsInfo = new Dictionary<TeamNumEnum, List<IPetDisplay>>();
        double fighting = 0;
        ArenaPlayerSimpleInfo playerInfo;
        ArenaManager manager;
        FightEditorModel editorModel;
        TeamNumEnum startIndex;
        public int index = 0;
        public TeamNumEnum CurrentTeam => startIndex + index;
        public FightEditorModel EditorModel
        {
            get => editorModel; set
            {
                editorModel = value;
                UpdateModel();
            }
        }
        /// <summary>
        /// 第一步编辑模式选中的Index
        /// </summary>
        int firstStepChoesIndex;
        /// <summary>
        /// 第二步编辑模式选中的Index
        /// </summary>
        int secondStepChoesIndex;


        protected override void OnAwake()
        {
            playerManager = GameDocument.Instance.PlayerManager;
            manager = GameDocument.Instance.ArenaManager;
            foreach (var it in Toggles)
            {
                it.onValueChanged.Add((s) =>
                {
                    if (s)
                        OnTeam(it.gameObject.transform.GetSiblingIndex());
                });
            }
            foreach (var it in ChangeTeamToggle2s)
            {
                it.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnSet2);
            }
            foreach (var it in ChangeTeamToggle1s)
            {
                it.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnSet1);
            }
            ChangeOrderBtn.onClick.Add(OnChangeOrderClick);
            CancleChangeOrderBtn.onClick.Add(OnCancleEditor);
        }

        private void OnCancleEditor()
        {
            EditorModel = FightEditorModel.Null;
        }

        private void OnChangeOrderClick()
        {
            EditorModel = FightEditorModel.FirstStep;
        }

        private void OnSet1(BaseEventData eventData)
        {
            if (eventData is PointerEventData pData)
            {
                firstStepChoesIndex = ((PointerEventData)eventData).pointerPress.transform.GetSiblingIndex();
                Debug.Log("firstStepChoesIndex==>> " + firstStepChoesIndex);
                EditorModel = FightEditorModel.SecondStep;
            }
        }
        private void OnSet2(BaseEventData eventData)
        {
            if (eventData is PointerEventData pData)
            {
                secondStepChoesIndex = ((PointerEventData)eventData).pointerPress.transform.GetSiblingIndex();
                if (secondStepChoesIndex == firstStepChoesIndex)
                    return;
                ChangeOrder();
                EditorModel = FightEditorModel.Null;
            }
        }

        void UpdateModel()
        {
            switch (EditorModel)
            {
                case FightEditorModel.Null:
                    TeamToggles1.SetActive(false);
                    TeamToggles2.SetActive(false);
                    TeamToggles.SetActive(manager.IsSelfHasMultipleTeams());
                    ChangeOrderBtn.gameObject.SetActive(manager.IsSelfHasMultipleTeams());
                    CancleChangeOrderBtn.gameObject.SetActive(false);
                    SynchronizeToggles();
                    break;
                case FightEditorModel.FirstStep:
                    TeamToggles1.SetActive(true);
                    TeamToggles2.SetActive(false);
                    TeamToggles.SetActive(false);
                    ChangeOrderBtn.gameObject.SetActive(false);
                    CancleChangeOrderBtn.gameObject.SetActive(true);
                    SynchronizeToggles();
                    //SetPets();

                    break;
                case FightEditorModel.SecondStep:
                    TeamToggles1.SetActive(false);
                    TeamToggles2.SetActive(true);
                    TeamToggles.SetActive(false);
                    ChangeOrderBtn.gameObject.SetActive(false);
                    CancleChangeOrderBtn.gameObject.SetActive(true);
                    index = firstStepChoesIndex;
                    Debug.Log("index==>>" + firstStepChoesIndex);
                    SynchronizeToggles();
                    for (int i = 0; i < ChangeTeamToggle2s.Count; i++)
                    {
                        ChangeTeamToggle2s[i].transform.Find("Image").gameObject.SetActive(i != firstStepChoesIndex);
                    }
                    break;
            }
        }
        /// <summary>
        /// 同步toggle状态
        /// </summary>
        void SynchronizeToggles()
        {
            Debug.Log("index ===>>" + index);
            for (int i = 0; i < Toggles.Count; i++)
            {
                ChangeTeamToggle1s[i].isOn = index == i;
                ChangeTeamToggle2s[i].isOn = index == i;
                Toggles[i].isOn = index == i;
            }
        }
        private void ChangeOrder()
        {
            GameDocument.Instance.PrepareWarManager.ChangeTeamOrder(TeamNumEnum.TneArenaAttack1 + firstStepChoesIndex, TeamNumEnum.TneArenaAttack1 + secondStepChoesIndex);
        }



        public void SetPets()
        {
            Pool.UpdateList<IPetDisplay, CommPetItem>(teamsInfo[CurrentTeam]);

        }
        private void OnTeam(int obj)
        {
            index = obj;
            Debug.Log("index==>>" + index);
            SetPets();
        }

        protected override void OnShow()
        {
            InitSelf();
            SetSelf();
            Debug.Log("Regist HotfixEventId.TeamConfigSaved");
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
        }

        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            if (typeEnum == TeamTypeEnum.TteArena)
            {
                EditorModel = FightEditorModel.Null;
                SetTeam();
            }
        }

        const string empty = "  ";
        List<TeamInfo> list = null;
        void InitSelf()
        {
            index = 0;
            teamsInfo.Clear();
            if (IsAttack)
            {
                startIndex = TeamNumEnum.TneArenaAttack1;
                list = GameDocument.Instance.PrepareWarManager.ArenaAttackTeams;
                teamsInfo.Add(TeamNumEnum.TneArenaAttack1, new List<IPetDisplay>());
                teamsInfo.Add(TeamNumEnum.TneArenaAttack2, new List<IPetDisplay>());
                teamsInfo.Add(TeamNumEnum.TneArenaAttack3, new List<IPetDisplay>());
            }
            else
            {
                startIndex = TeamNumEnum.TneArenaDefense1;
                list = GameDocument.Instance.PrepareWarManager.ArenaDefendTeams;
                teamsInfo.Add(TeamNumEnum.TneArenaDefense1, new List<IPetDisplay>());
                teamsInfo.Add(TeamNumEnum.TneArenaDefense2, new List<IPetDisplay>());
                teamsInfo.Add(TeamNumEnum.TneArenaDefense3, new List<IPetDisplay>());
            }
            EditorModel = FightEditorModel.Null;
        }

        private void SetTeam()
        {
            foreach (var it in teamsInfo)
            {
                it.Value.Clear();
            }
            foreach (var it in list)
            {
                foreach (var s in it.PetMap)
                {
                    PetInfo petInfo = GameDocument.Instance.PetViewManager.PetDataInfoDic[s.PetIdx];
                    teamsInfo[it.TeamNum].Add(petInfo);
                }
            }
            SetPets();
        }

        public void SetSelf()
        {
            DanName.text = GameDocument.Instance.StrLib[manager.GetArenaDan(manager.dan).arenaname];
            SetTeam();

            Name.text = GameDocument.Instance.PlayerManager.PlayerName + empty + (string.IsNullOrEmpty(LoginManager.CurServInfo.serverName) ? string.Empty : LoginManager.CurServInfo.serverName);

            long sum = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteArena, IsAttack);
            BattlePower.text = sum.ToKMString();

            NotRankList.SetActive(manager.PlayerRanking <= 0);
            RankItem.SetActive(manager.PlayerRanking > 0);
            RankNumber.text = manager.PlayerRanking.ToString();
            headIcon.SetSelfData();
            ChangeOrderBtn.gameObject.SetActive(manager.IsSelfHasMultipleTeams());
        }
    }
}