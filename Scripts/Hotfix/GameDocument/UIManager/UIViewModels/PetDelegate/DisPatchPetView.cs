using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using GameClass;
using System.Linq;
using UnityEngine.UI;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("DisPatchPetView", EnumUIType.Window)]
    public partial class DisPatchPetView : UIViewModelBase
    {
        private TaskInfo taskInfos;
        private List<string> selectPetItemSave;
        private PetInfo[] petInfos;

        private PetDelegateManager petDelegateManager;
        private PetViewManager petViewManager;
        private StrLib strLib;
        private Image qualityImg;
        private Image typeImg;

        private int needPetCount = 0;
        /// <summary>
        /// 所有符合条件的宠物
        /// </summary>
        Dictionary<PetInfo, List<int>> allEligibilityPets = new Dictionary<PetInfo, List<int>>();
        /// <summary>
        /// 按照满足条件的按个数升序排列
        /// </summary>
        List<PetInfo> sortEBPets = new List<PetInfo>();
        protected override void OnAwake()
        {
            petDelegateManager = GameDocument.Instance.PetDelegateManager;
            petViewManager = GameDocument.Instance.PetViewManager;
            strLib = GameDocument.Instance.StrLib;
            selectPetItemSave = new List<string>();
            petInfos = new PetInfo[3];


            qualityImg = quality.load.transform.GetChild(0).GetComponent<Image>();
            typeImg = type.load.transform.GetChild(0).GetComponent<Image>();

            //lvl.button.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<SelectPet>().LoadSelectViewPet(TaskLoadPet.Star, taskInfos, petInfos, OnSelectedPet); });
            quality.button.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<SelectPet>().LoadSelectViewPet(TaskLoadPet.Quality, taskInfos, petInfos, OnSelectedPet); });
            type.button.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<SelectPet>().LoadSelectViewPet(TaskLoadPet.Type, taskInfos, petInfos, OnSelectedPet); });
            Close.onClick.Add(() => { this.Hide(); });
            Ok_ButtonEx.onClick.Add((System.Action)(() =>
            {
                selectPetItemSave.Clear();
                foreach (var data in petInfos)
                {
                    if (data != null)
                    {
                        selectPetItemSave.Add(data.petProto.Id);
                    }
                }
                foreach (var it in selectPetItemSave)
                {
                    var p = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(it);
                    Debug.Log($"insId:{p.InsId} id: {p.PetConfig.petid} rarity:{p.Rarity} pety:{p.PetConfig.pettype}");
                }
                if (needPetCount == selectPetItemSave.Count)
                {
                    petDelegateManager.PetMissionAccept(taskInfos.petmission.MissionId, selectPetItemSave.ToList());
                    this.Hide();
                }
                else
                {
                    TipsView.ShowTipsView(strLib[907]);
                }
            }));
            Cancel_ButtonEx.onClick.Add(() =>
            {
                OneKeyDispatch();
            });
        }
        protected override void OnShow()
        {
            needPetCount = 0;
        }
        protected override void OnClickMask()
        {
            base.OnClickMask();

        }
        private void ClearPetInfos()
        {
            for (int i = 0; i < petInfos.Length; i++)
            {
                petInfos[i] = null;
            }
        }

        public void LoadTaskInfo(TaskInfo taskInfo)
        {
            needPetCount = 0;
            Debug.Log(taskInfo.petmission.RequiredPetRarity + "品质" + taskInfo.petmission.RequiredPetType + "类型");
            ClearPetInfos();

            quality.gameObject.SetActive(false);
            type.gameObject.SetActive(false);
            quality.commPetItem.gameObject.SetActive(false);
            type.commPetItem.gameObject.SetActive(false);

            if (taskInfo.petmission.RequiredPetRarity != 0)
            {
                int rarity = taskInfo.petmission.RequiredPetRarity;
                quality.gameObject.SetActive(true);
                quality.add.gameObject.SetActive(true);
                qualityImg.SetSprite(rarity.GetQualityDiamonIcon());
                quality.gameObject.SetActive(true);
                needPetCount++;
            }

            if (taskInfo.petmission.RequiredPetType != 0)
            {
                int petType = taskInfo.petmission.RequiredPetType;
                type.add.gameObject.SetActive(true);
                type.gameObject.SetActive(true);
                typeImg.SetNotCornerPetType(petType);
                type.gameObject.SetActive(true);
                needPetCount++;
            }
            taskInfos = taskInfo;
        }

        void OnSelectedPet(int index, List<PetInfo> petInfos)
        {
            TaskLoadPet taskLoadPet = (TaskLoadPet)index;
            PetInfo selectPetItem = petInfos.Count > 0 ? petInfos[0] : null;
            LoadPetInfo(selectPetItem, taskLoadPet);
        }
        public void LoadPetInfo(PetInfo selectPetItem, TaskLoadPet taskLoadPet)
        {
            switch (taskLoadPet)
            {
                case TaskLoadPet.Quality:
                    quality.add.gameObject.SetActive(selectPetItem == null);
                    quality.commPetItem.gameObject.SetActive(selectPetItem != null);
                    if (selectPetItem != null)
                        quality.commPetItem.SetPet(selectPetItem);
                    petInfos[0] = selectPetItem;
                    break;
                case TaskLoadPet.Type:
                    type.add.gameObject.SetActive(selectPetItem == null);
                    type.commPetItem.gameObject.SetActive(selectPetItem != null);
                    if (selectPetItem != null)
                        type.commPetItem.SetPet(selectPetItem);
                    petInfos[1] = selectPetItem;
                    break;
                //case TaskLoadPet.Star:
                //    lvl.add.gameObject.SetActive(selectPetItem == null);
                //    lvl.commPetItem.gameObject.SetActive(selectPetItem != null);
                //    if (selectPetItem != null)
                //        lvl.commPetItem.SetPet(selectPetItem);
                //    petInfos[2] = selectPetItem;
                    break;
            }
        }


        void AddEBPet(PetInfo info, TaskLoadPet taskLoadPet, int value)
        {
            if (allEligibilityPets.ContainsKey(info))
            {
                allEligibilityPets[info][0] = allEligibilityPets[info][0] + 1;
                allEligibilityPets[info][1] = value;
            }
            else
            {
                allEligibilityPets.Add(info, new List<int> { 1, value });
            }
        }
        /// <summary>
        /// 一键派遣
        /// </summary>
        private void OneKeyDispatch()
        {
            int choesPetCount = 0;
            ClearPetInfos();
            allEligibilityPets.Clear();

            TaskDataSave(taskInfos.petmission.RequiredPetRarity, 0, TaskLoadPet.Quality);

            TaskDataSave(taskInfos.petmission.RequiredPetType, 1, TaskLoadPet.Type);

            //TaskDataSave(taskInfos.petmission.RequiredPetStar, 2, TaskLoadPet.Star);

            sortEBPets = allEligibilityPets.Keys.ToList();
            sortEBPets = sortEBPets.OrderBy((x) => allEligibilityPets[x][0] * 10 + allEligibilityPets[x][1]).ToList();

            GetTaskData(taskInfos.petmission.RequiredPetRarity, 0, TaskLoadPet.Quality);

            GetTaskData(taskInfos.petmission.RequiredPetType, 1, TaskLoadPet.Type);

            //GetTaskData(taskInfos.petmission.RequiredPetStar, 2, TaskLoadPet.Star);

            foreach (var data in petInfos)
            {
                if (data != null)
                {
                    choesPetCount++;
                }
            }
            if (needPetCount > choesPetCount)
            {
                TipsView.ShowTipsView(strLib[909]);
            }
        }
        private void GetTaskData(int number, int index, TaskLoadPet taskType)
        {
            if (number != 0)
            {
                foreach (var data in sortEBPets)
                {
                    if (petInfos.Contains(data))
                    {
                        continue;
                    }
                    switch (taskType)
                    {
                        case TaskLoadPet.Quality:
                            if (data.Rarity >= number && data.petProto.PetMissionStatus == 0 && petInfos[index] == null)
                            {
                                LoadPetInfo(data, TaskLoadPet.Quality);
                                return;
                            }
                            break;
                        case TaskLoadPet.Type:
                            if (data.PetConfig.pettype == number && data.petProto.PetMissionStatus == 0 && petInfos[index] == null)
                            {
                                LoadPetInfo(data, TaskLoadPet.Type);
                                return;
                            }
                            break;
                    }
                }
            }
        }

        private void TaskDataSave(int number, int index, TaskLoadPet taskType)
        {
            if (number != 0)
            {
                foreach (var data in petViewManager.PetDataInfoDic)
                {
                    switch (taskType)
                    {
                        case TaskLoadPet.Quality:

                            if (data.Value.Rarity >= number && data.Value.petProto.PetMissionStatus == 0 && petInfos[index] == null)
                            {
                                AddEBPet(data.Value, TaskLoadPet.Quality, data.Value.Rarity * 10 + data.Value.petProto.PetLvl);
                            }
                            break;
                        case TaskLoadPet.Type:
                            if (data.Value.PetConfig.pettype == number && data.Value.petProto.PetMissionStatus == 0 && petInfos[index] == null)
                            {
                                AddEBPet(data.Value, TaskLoadPet.Type, data.Value.Rarity * 10 + data.Value.petProto.PetLvl);
                            }
                            break;
                    }
                }

            }
        }
    }
}