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
    [UIViewModel("LimitDisPatchPetView", EnumUIType.Window)]
    public partial class LimitDisPatchPetView : UIViewModelBase
    {
        private TaskInfo taskInfos;
        private List<string> selectPetItemSave;
        private PetInfo[] petInfos;

        private PetDelegateManager petDelegateManager;
        private StrLib strLib;

        private int needPetCount = 0;
        RewardView rewardView = null;
        protected override void OnAwake()
        {
            petDelegateManager = GameDocument.Instance.PetDelegateManager;
            strLib = GameDocument.Instance.StrLib;
            selectPetItemSave = new List<string>();
            petInfos = new PetInfo[3];

            quality.button.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<SelectPet>().LoadSelectViewPet(TaskLoadPet.Quality, taskInfos, petInfos, OnSelectedPet); });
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
            quality.commPetItem.gameObject.SetActive(false);

            CommItem.Hide();
            LimitMark.gameObject.SetActive(true);
            LimitNum_LocalizationText.text = taskInfo.petmission.Reward.Count.ToString();


            if (taskInfo.petmission.RequiredPetRarity != 0)
            {
                int rarity = taskInfo.petmission.RequiredPetRarity;
                quality.gameObject.SetActive(true);
                quality.add.gameObject.SetActive(true);
                qualityImg.SetSprite(rarity.GetQualityDiamonIcon());
                quality.gameObject.SetActive(true);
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
                    if (selectPetItem != null)
                    {
                        quality.commPetItem.SetPet(selectPetItem);
                        quality.add.gameObject.SetActive(true);
                        quality.commPetItem.gameObject.SetActive(true);
                        quality.commPetItem.SetPet(selectPetItem);
                        CommItem.Show();
                        if (rewardView != null)
                        {
                            rewardView.SetView(Proto.RewardTypeEnum.RtePetFragment, selectPetItem.PetConfig.petdebrisid, taskInfos.petmission.Reward.Count);
                        }
                        else
                        {
                            rewardView = new RewardView(Proto.RewardTypeEnum.RtePetFragment, selectPetItem.PetConfig.petdebrisid, taskInfos.petmission.Reward.Count);
                        }
                        CommItem.SetRewardView(rewardView);
                        LimitMark.gameObject.SetActive(false);
                    }
                    else
                    {
                        quality.add.gameObject.SetActive(false);
                        quality.commPetItem.gameObject.SetActive(false);
                        CommItem.Hide();
                        LimitMark.gameObject.SetActive(true);
                        LimitNum_LocalizationText.text = taskInfos.petmission.Reward.Count.ToString();
                    }
                    petInfos[0] = selectPetItem;
                    break;
            }
        }


    }
}