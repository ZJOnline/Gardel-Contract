using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    [UIViewModel("CompareFightCreateView", EnumUIType.Window)]
    public partial class CompareFightCreateView : UIViewModelBase
    {
        CompareFightManager manager => GameDocument.Instance.CompareFightManager;

        private int luckyIn
        {
            get
            {
                return Dropdown_Dropdown.value - 1;
            }
        }
        private int levelMax = 999;
        private string roomId = "";

        private List<PetBaseProperties> disableList = new List<PetBaseProperties>();

        private int currentLevelMax
        {
            get
            {
                return int.Parse(InputLevelMax_InputField.text);
            }
        }
        private int currentLevelMin
        {
            get
            {
                return int.Parse(InputLevelMin_InputField.text);
            }
        }

        Color32 inputcolor = new Color32(255, 193, 127, 255);

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            //Btn_Close.onClick.Add(()=>
            //{
            //    GameDocument.Instance.TempTeamManager.RemoveTempData(TeamNumEnum.TneQiecuo);
            //    Hide();
            //});
            //ButtonSet_ButtonEx.onClick.Add(OnClick_SetTeam);
            foreach (var btn in PetDisableItems_CFPetDisableItem)
            {
                btn.clickAction = OnClick_Disable;
            }
            ButtonSure_ButtonEx.onClick.Add(OnClick_Sure);
            InputLevelMax_InputField.onEndEdit.AddListener((str) =>
            {
                if (long.TryParse(str, out long n))
                {
                    if (n < GameDocument.Instance.PlayerManager.PlayerLv)
                    {
                        goto TAB_INVALID;
                    }
                    return;
                }
                else
                {
                    goto TAB_INVALID;
                }
                TAB_INVALID:
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010059]);
                InputLevelMax_InputField.text = levelMax.ToString();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate += OnPrepareWarTeamNumUpdate;
            GoldSetting.SetActive(manager.OpenLucky);
        }

        /// <summary>
        /// roomid 不为空代表是房主自己重设房间信息
        /// </summary>
        public void InitUI(string roomid = "")
        {
            roomId = roomid;
            if (string.IsNullOrEmpty(roomId))
            {
                disableList.Clear();
                //LayoutLeft.SetInfo(TeamNumEnum.TneQiecuo);
                //彩头处理
                ShowDropDown();

                //默认计算出战力上下限并显示出来
                long selfpower = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteCrossArenaPvp);
                levelMax = GameDocument.Instance.PlayerManager.PlayerLv;
                InputLevelMax_InputField.text = levelMax.ToString();
                InputLevelMin_InputField.text = $"{Mathf.Max(1, GameDocument.Instance.PlayerManager.PlayerLv - 10)}";
                //禁用显示
                ShowDisableList();
            }
            else
            {
                //不为空代表是房主从房间点击重设返回此界面
                disableList.Clear();
                foreach (var petid in manager.SelfRoom.Blackpet)
                {
                    disableList.Add(GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petid]);
                }
                //这里使用房间的编队
                //LayoutLeft.SetInfo(manager.SelfRoom.Owner.TeamInfo, manager.GetPetDic(manager.SelfRoom.Owner.Pet));
                //彩头处理
                ShowDropDown(manager.SelfRoom.CostIndex);

                levelMax = manager.SelfRoom.MaxLv;
                InputLevelMax_InputField.text = levelMax.ToString();
                InputLevelMin_InputField.text = manager.SelfRoom.MinLv.ToString();
                //禁用显示
                ShowDisableList();
            }
        }

        private void ShowDropDown(int index = 0)
        {
            if (index == -1)
            {
                index = 0;
            }
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
            for (int i = 0; i < manager.LuckyList.Count; i++)
            {
                options.Add(new Dropdown.OptionData(manager.LuckyList[i].rewardView.Num.ToString()));
            }
            Dropdown_Dropdown.options = options;
            Dropdown_Dropdown.value = index;
        }

        private void ShowDisableList()
        {
            for (int i = 0; i < PetDisableItems_CFPetDisableItem.Count; i++)
            {
                if (i < disableList.Count)
                {
                    PetDisableItems_CFPetDisableItem[i].SetData(disableList[i]);
                    PetDisableItems_CFPetDisableItem[i].gameObject.SetActive(true);
                }
                else if(i >= manager.DisableNum)
                {
                    PetDisableItems_CFPetDisableItem[i].gameObject.SetActive(false);
                }
                else
                {
                    PetDisableItems_CFPetDisableItem[i].SetNull();
                    PetDisableItems_CFPetDisableItem[i].gameObject.SetActive(true);
                }
            }
        }

        private void OnClick_SetTeam()
        {
            GameDocument.Instance.UIManager.ShowUI<TempTeamView>().Init(BattleSubTypeEnum.BsteCrossArenaPvp, TeamNumEnum.TneQiecuo, OnSaveTempData, OnSetTeamClose);
        }

        private void OnClick_Disable()
        {
            TeamInfo teamInfo = GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo];
            GameDocument.Instance.UIManager.ShowUI<CompareFightDisableView>().InitUI(teamInfo, OnDisableSelected, disableList);
        }

        private async void OnClick_Sure()
        {
            var tempdata = GameDocument.Instance.TempTeamManager.GetTempTeamData(TeamNumEnum.TneQiecuo);
            //if (currentPowerMax < currentPowerMin || currentPowerMax > powerMax || currentPowerMax < powerMin || currentPowerMin > powerMax || currentPowerMin < powerMin)
            //{
            //    long _power = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteCrossArenaPvp);
            //    if (tempdata != null)
            //    {
            //        _power = tempdata.power;
            //    }
            //    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[100010060], _power, powerMin, powerMax));
            //    return;
            //}
            if (currentLevelMax < currentLevelMin)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010061]);
                return;
            }
            List<int> blackpet = new List<int>();
            for (int i = 0; i < disableList.Count; i++)
            {
                blackpet.Add(disableList[i].petid);
            }
            blackpet.Sort();

            //获取保存队伍信息
            RepeatedField<PositionPetMap> petMap = manager.GetSelfPetMap();
            RepeatedField<SkillMap> skillMap = manager.GetSelfSkillMap();

            if (string.IsNullOrEmpty(roomId))
            {
                var b = await manager.Send_CS_CrossArenaOpen(luckyIn, currentLevelMax, blackpet, roomId, petMap, skillMap);
                if (b)
                {
                    //跳转到房间信息
                    GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                    GameDocument.Instance.TempTeamManager.RemoveTempData(TeamNumEnum.TneQiecuo);        //新建房间队伍是保存了的，直接删除
                    Hide();
                }
            }
            else
            {
                bool petSame = true;
                if (blackpet.Count == manager.SelfRoom.Blackpet.Count)
                {
                    for (int i = 0; i < blackpet.Count; i++)
                    {
                        if (blackpet[i] != manager.SelfRoom.Blackpet[i])
                        {
                            petSame = false;
                            break;
                        }
                    }
                }
                else
                {
                    petSame = false;
                }
                if (manager.SelfRoomOwner && manager.SelfRoom.CostIndex == luckyIn && manager.SelfRoom.MaxLv == currentLevelMax && manager.SelfRoom.MinLv == currentLevelMin && petSame && tempdata != null)
                {
                    //没有修改，直接跳转到房间信息
                    GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                    Hide();
                }
                else if (tempdata != null)
                {
                    //编队有改动
                    var b = await manager.Send_CS_CrossArenaOpen(luckyIn, currentLevelMax, blackpet, roomId, tempdata.petMap, tempdata.skillMap);
                    if (b)
                    {
                        //这里重新保存编队信息到服务器
                        await GameDocument.Instance.TempTeamManager.SaveTeamDataToServer(tempdata.teamNum);
                        //跳转到房间信息
                        GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                        Hide();
                    }
                }
                else
                {
                    var b = await manager.Send_CS_CrossArenaOpen(luckyIn, currentLevelMax, blackpet, roomId, petMap, skillMap);
                    if (b)
                    {
                        //跳转到房间信息
                        GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                        Hide();
                    }
                }
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate -= OnPrepareWarTeamNumUpdate;
        }

        private void OnPrepareWarTeamNumUpdate(TeamNumEnum typenum)
        {
            //LayoutLeft.SetInfo(typenum);
        }

        private void OnDisableSelected(List<PetBaseProperties> list)
        {
            disableList = list;
            ShowDisableList();
        }

        //private void SetInputColor(InputField input, Color color)
        //{
        //    input.textComponent.color = color;
        //}

        #region 成员重新编队临时数据
        private bool OnSaveTempData(TeamNumEnum teamnum, RepeatedField<PositionPetMap> petmap, RepeatedField<SkillMap> skillmap, long power)
        {
            List<int> petidInMap = new List<int>();
            bool backPet = false;
            if (manager.SelfRoom == null)
            {
                //还没有创建房间修改阵容
                foreach (var pmap in petmap)
                {
                    var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(pmap.PetIdx);
                    if(petinfo != null)
                    {
                        petidInMap.Add(petinfo.Id);
                    }
                }
                foreach (var dis in disableList)
                {
                    if (backPet) break;
                    foreach (var id in petidInMap)
                    {
                        if(dis.petid == id)
                        {
                            backPet = true;
                            break;
                        }
                    }
                }
            }
            else
            {
                foreach (var pmap in petmap)
                {
                    foreach (var pet in manager.SelfRoom.Owner.Pet)
                    {
                        if (pmap.PetIdx == pet.Id)
                        {
                            petidInMap.Add(pet.PetBookId);
                            break;
                        }
                    }
                }
                for (int i = 0; i < petidInMap.Count; i++)
                {
                    if (manager.SelfRoom.Blackpet.Contains(petidInMap[i]))
                    {
                        backPet = true;
                        break;
                    }
                }
            }
            if (backPet)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010084]);
                return false;
            }
            //临时编队变化
            TeamInfo teaminfo = GameDocument.Instance.TempTeamManager.GetSaveTeamInfo(teamnum, petmap, skillmap);
            Dictionary<string, PetInfo> petdic = new Dictionary<string, PetInfo>();
            foreach (var pet in petmap)
            {
                var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(pet.PetIdx);
                petdic[pet.PetIdx] = petinfo;
            }
            //LayoutLeft.SetInfo(teaminfo, petdic);
            if (manager.SelfRoom == null)
            {
                //还没有创建房间，直接保存队伍信息
                GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(teamnum, petmap, skillmap);
            }
            return true;
        }

        private async void OnSetTeamClose()
        {
            //自己的房间，点确定再处理
        }
        #endregion
    }
}
