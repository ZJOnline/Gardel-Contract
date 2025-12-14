using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using System.Linq;

namespace ETHotfix
{
    public class CFBattleArray : UIControllerBase
    {
        [UIFieldInit("ResonanceController")]
        public ETHotfix.ResonanceController ResonanceController;
        [UIFieldInit("BondController")]
        public ETHotfix.BondController BondController;
        [UIFieldInit("CurrentGrid")]
        public UnityEngine.UI.GridLayoutGroup CurrentGrid;
        [UIFieldInit("SkillGrid")]
        public UnityEngine.UI.GridLayoutGroup SkillGrid;
        [UIFieldInit("BondControllerInfo")]
        public List<UnityEngine.UI.Text> BondControllerInfo;
        [UISerializable]
        private bool ShowBondInfo = true;
        [UISerializable]
        private bool CanSetSkill = true;

        private Dictionary<int, PVPWarItem> PetItemDic = new Dictionary<int, PVPWarItem>();
        private Dictionary<int, PrepareWarSkillItem> SkillItemDic = new Dictionary<int, PrepareWarSkillItem>();
        private List<PrepareWarSkillItem> SkillItemList = new List<PrepareWarSkillItem>();
        private List<PetInfo> inbattlePetIdList = new List<PetInfo>();
        List<IBasePet> resonanceList = new List<IBasePet>();
        List<VibrationInfo> enableVibrationInfoList = new List<VibrationInfo>();
        List<VibrationInfo> disableVibrationInfoList = new List<VibrationInfo>();

        protected override void OnAwake()
        {
            InitGrid();
        }

        protected override void OnShow()
        {
            BondController.TurnOff();
            BondController.isShowEffect = false;
        }

        private void InitGrid()
        {
            for (int i = (int)TeamPetPositionEnum.TppePosition1; i <= (int)TeamPetPositionEnum.TppePosition15; i++)
            {
                PVPWarItem item = CreateChildController<PVPWarItem>(AssetList.PVPWarItem, CurrentGrid.transform);
                item.InitPos(i);
                PetItemDic.Add(i, item);
            }
            for (TeamSkillPositionEnum i = TeamSkillPositionEnum.TspePosition1; i <= TeamSkillPositionEnum.TspePosition2; i++)
            {
                var skillItem = CreateChildController<PrepareWarSkillItem>(AssetList.PrepareWarSkillItem, SkillGrid.transform);
                skillItem.InitPos((int)i);
                skillItem.Interactable = CanSetSkill;
                SkillItemDic.Add((int)i, skillItem);
                SkillItemList.Add(skillItem);
            }
        }

        public void ShowDefauleUI()
        {
            foreach (var item in PetItemDic)
            {
                item.Value.SetData(null);
            }
            foreach (var item in SkillItemDic)
            {
                item.Value.setSkill(0, SkillItemList);
            }
        }

        public void SetInfo(TeamNumEnum teamNum)
        {
            TeamInfo teaminfo = null;
            if (GameDocument.Instance.PrepareWarManager.AllTeams.ContainsKey(teamNum))
            {
                teaminfo = GameDocument.Instance.PrepareWarManager.AllTeams[teamNum];
            }
            //else
            //{
            //    switch (teamNum)
            //    {
            //        case TeamNumEnum.TneOfferReward:
            //            teaminfo = GameDocument.Instance.PrepareWarManager.OfferRewardTeamInfo;
            //            break;
            //        default:
            //            break;
            //    }
            //}

            if(teaminfo != null)
            {
                inbattlePetIdList.Clear();
                foreach (var item in PetItemDic.Values)
                {
                    item.SetData(null);
                }
                foreach (var Petitem in teaminfo.PetMap)
                {
                    if (PetItemDic.ContainsKey(Petitem.Position))
                    {
                        PetInfo info = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(Petitem.PetIdx);
                        if(info != null)
                        {
                            inbattlePetIdList.Add(info);
                        }
                        PetItemDic[Petitem.Position].SetData(info);
                    }
                    else
                    {
                        Debug.LogError("位置超过UI");
                    }
                }

                if (SkillItemDic.Count == 2)
                {
                    SkillItemDic[1].setSkill(teaminfo.LinkSkillId1, SkillItemList);
                    SkillItemDic[2].setSkill(teaminfo.LinkSkillId2, SkillItemList);
                }

                getTeamResonance();
                BondControInit();
            }
        }

        public void SetInfo(TeamInfo teaminfo, Dictionary<string, Pet> petdic)
        {
            Dictionary<string, PetInfo> petinfoDic = new Dictionary<string, PetInfo>();
            foreach (var pet in petdic)
            {
                petinfoDic[pet.Key] = new PetInfo(pet.Value);
            }
            SetInfo(teaminfo, petinfoDic);
        }

        public void SetInfo(TeamInfo teaminfo, Dictionary<string, PetInfo> petdic)
        {
            inbattlePetIdList.Clear();
            foreach (var item in PetItemDic.Values)
            {
                item.SetData(null);
            }
            foreach (var Petitem in teaminfo.PetMap)
            {
                if (PetItemDic.ContainsKey(Petitem.Position))
                {
                    if (petdic.ContainsKey(Petitem.PetIdx))
                    {
                        PetInfo info = petdic[Petitem.PetIdx];
                        inbattlePetIdList.Add(info);
                        PetItemDic[Petitem.Position].SetData(info);
                    }
                    else
                    {
                        Debug.LogError("petdic中不存在petid=" + Petitem.PetIdx + "的宠物");
                    }
                }
                else
                {
                    Debug.LogError("位置超过UI");
                }
            }

            if (SkillItemDic.Count == 2)
            {
                SkillItemDic[1].setSkill(teaminfo.LinkSkillId1, SkillItemList);
                SkillItemDic[2].setSkill(teaminfo.LinkSkillId2, SkillItemList);
            }

            getTeamResonance();
            BondControInit();
        }

        /// <summary>
        /// 共鸣
        /// </summary>
        private void getTeamResonance()
        {
            resonanceList.Clear();
            enableVibrationInfoList = VibrationManager.Ins.GetTeamVibration(inbattlePetIdList, disableVibrationInfoList);
            foreach (var item in enableVibrationInfoList)
            {
                foreach (var pet in item.Pets)
                {
                    resonanceList.Add(pet);
                }
            }
            foreach (var item in PetItemDic.Values)
            {
                if(item.petInfo == null)
                {
                    item.SetResonanceFlag(false);
                }
                else
                {
                    item.SetResonanceFlag(resonanceList.FirstOrDefault((s) => (s.Id == item.petInfo.Id && s.Rarity <= item.petInfo.Rarity)) != null);
                }
            }
        }

        private void BondControInit()
        {
            Dictionary<PetType, int> bondData = new Dictionary<PetType, int>();
            bondData.Clear();
            for (int i = (int)PetType.Nature; i <= (int)PetType.Hell; i++)
            {
                var count = PetItemDic.Values.Where(s => s.petInfo != null && s.petInfo.PetType == i).Count();
                bondData[(PetType)i] = count;
            }
            BondController.SetData(bondData);
            if (ShowBondInfo)
            {
                for (PetType i = PetType.Nature; i <= PetType.Hell; i++)
                {
                    var level = BondController.GetCurrentLevel(i);
                    var config = PetBondUtil.GetPetBondConfig((int)i, level);
                    if (((int)i - 1) < BondControllerInfo.Count)
                    {
                        BondControllerInfo[(int)i - 1].gameObject.SetActive(config != null);
                        if (config != null)
                        {
                            BondControllerInfo[(int)i - 1].text = GameDocument.Instance.StrLib[config.desc3];
                        }
                    }
                }
            }
            ResonanceController.SetData(enableVibrationInfoList, disableVibrationInfoList);
        }
    }
}
