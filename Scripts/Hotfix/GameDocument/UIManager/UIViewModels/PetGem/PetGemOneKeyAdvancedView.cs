using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;
using System.Collections;
using GameClass.UI;
namespace ETHotfix
{
    [UIViewModel("PetGemOneKeyAdvancedView", EnumUIType.Window)]
    public partial class PetGemOneKeyAdvancedView : UIViewModelBase,IRevertableUI
    {
        Dictionary<int, int> currentRes = new Dictionary<int, int>();
        private List<string> UserPetGemIdList = new List<string>();
        List<PetGemInfo> materialInfoList = new List<PetGemInfo>();
        List<List<int>> costSum = new List<List<int>>();
        RepeatedField<GemStarUp> gemStarUps = new RepeatedField<GemStarUp>();
        List<PetGemOnekeyData> onekeys = new List<PetGemOnekeyData>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            Btn_Advance_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.TryUseResNotShowTips(costSum))
                    GameDocument.Instance.PetGemManager.PetGemOneKeyStarUp(gemStarUps);
            });

            SelectAllToggle.onValueChanged.Add((isOn) =>
            {
                    Init(SelectCanAdvance.isOn, isOn);
            });

            SelectCanAdvance.onValueChanged.Add((isOn) =>
            {
                Init(isOn, SelectAllToggle.isOn);
            });
        }

        protected override void OnShow()
        {
            //GameDocument.Instance.PetGemManager.OnPetGemStarUpDate += PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
            SelectAllToggle.isOn = true;
            SelectCanAdvance.isOn = false;
            Init(SelectCanAdvance.isOn, SelectAllToggle.isOn);
        }


        private void PetGemManager_OnPetGemUpDate()
        {
            StopAllCoroutines();
            Init();
        }
        public List<PetGemInfo> allPetGem = new List<PetGemInfo>();
        private void Init(bool selectCanAdvance =false,bool isSelectAll=true)
        {
            allPetGem.Clear();
            allPetGem.AddRange(GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort);
            currentRes.Clear();
            onekeys.Clear();
            UserPetGemIdList.Clear();
            costSum.Clear();
            gemStarUps.Clear();
            Btn_Advance_ButtonEx.interactable = false;
            list_LoopListView.gameObject.SetActive(false);
            NoItemTip.gameObject.SetActive(false);
            dddd(selectCanAdvance, isSelectAll);

        }
        List<List<int>> Consume = new List<List<int>>();
        private void dddd(bool selectCanAdvance, bool isSelectAll)
        {
            var count = 0;
            Consume.Clear();
            for (int i = 0; i < allPetGem.Count; i++)
            {
                var item = allPetGem[i];
                if (item == null)
                {
                    continue;
                }
                bool isFind = false;
                if (!UserPetGemIdList.Contains(item.Id) && (item.Rarity < PetGemManager.MaxRarity || item.Star < PetGemManager.MaxStar))
                {
                    materialInfoList.Clear();
                    foreach (var material in item.AdvancesConfig.advancegemconsume)
                    {
                        if (material.Count == 2)
                        {
                            //自己是否拥有材料
                            var materialInfos = GameDocument.Instance.PetGemManager.GetOwnOnePetGemByRarityStar(material[0], material[1]);
                            if (materialInfos != null)
                            {
                                foreach (var materialItem in materialInfos)
                                {
                                    if (materialItem != null && materialItem.gem.GemLockStatus==0 && !UserPetGemIdList.Contains(materialItem.Id) && item.Id != materialItem.Id && string.IsNullOrEmpty(materialItem.GemPet))
                                    {
                                        materialInfoList.Add(materialItem);
                                        isFind = true;
                                        break;
                                    }
                                }
                            }
                        }
                        if (isFind)
                        {
                            break;
                        }

                    }
                    if (isFind)
                    {
                        var OnekeyList = new List<PetGemInfo>();
                        UserPetGemIdList.Add(item.Id);
                        foreach (var material in materialInfoList)
                        {
                            UserPetGemIdList.Add(material.Id);
                        }
                        OnekeyList.Add(item);
                        OnekeyList.AddRange(materialInfoList);
                        Consume.AddRess(OnekeyList[0].AdvancesConfig.advancesourceconsume);
                        bool select = false;
                        if (selectCanAdvance)
                        {
                            select= GameDocument.Instance.PlayerManager.PlayerLv >= OnekeyList[0].petGemConfig.advanceneedplayerlv && isSelectAll&& ResUtil.EnoughRes(Consume);
                        }
                        else
                        {
                            select = GameDocument.Instance.PlayerManager.PlayerLv >= OnekeyList[0].petGemConfig.advanceneedplayerlv && isSelectAll;
                        }

                        var temp = new PetGemOnekeyData() { PetGemInfos = OnekeyList, Selected = select };
                        onekeys.Add(temp);
                        count++;
                        OneAction(temp);
                        if (count == GameDocument.Instance.GameConfig.petgemonekeymaxnum)
                        {
                            break;
                        }
                     
                        //yield return new WaitForEndOfFrame();
                    }
                }
            }

            list_LoopListView.UpdateList<PetGemOnekeyData, PetGemOneKeyAdvancedItem>(this, onekeys, (item111) =>
            {
                item111.action = toggleAction;
                item111.CurAction = clickCurAction;
            }, false);
            list_LoopListView.gameObject.SetActive(onekeys.Count > 0);
            NoItemTip.gameObject.SetActive(onekeys.Count == 0);
            toggleAction();
            
        }

        protected override void OnHide()
        {
            //GameDocument.Instance.PetGemManager.OnPetGemStarUpDate -= PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate -= PetGemManager_OnPetGemUpDate;
            StopAllCoroutines();
        }

        private void PetGemManager_OnPetGemStarUpDate()
        {
            Init();
        }


        private void OneAction(PetGemOnekeyData petGemOnekey)
        {
            if (petGemOnekey.Selected)
            {
                AddCurrendRes(petGemOnekey);
                UpdateConsumeGrid();
                Btn_Advance_ButtonEx.interactable = true;
            }
        }



        private void toggleAction()
        {
            currentRes.Clear();
            costSum.Clear();
            gemStarUps.Clear();

            var SelectedCount = 0;
            foreach (var item in onekeys)
            {
                if (item.Selected)
                {
                    SelectedCount++;
                    AddCurrendRes(item);
                }
            }
            UpdateConsumeGrid();
            Btn_Advance_ButtonEx.interactable = SelectedCount > 0;
            //SelectAllToggle.isOn = SelectedCount > 0;
            //SelectAllTip.text = SelectedCount > 0 ? "取消选择" : "全选";
        }

        private void AddCurrendRes(PetGemOnekeyData oneItem)
        {
            gemStarUps.Add(new GemStarUp() { UpGemId = oneItem.PetGemInfos[0].Id, MaterialGem = new RepeatedField<string>() { oneItem.PetGemInfos[1].Id } });
            foreach (var it in oneItem.PetGemInfos[0].AdvancesConfig.advancesourceconsume)
            {
                int type = it[0];
                if (it.Count > 2)
                {
                    int num = it[2];
                    if (type == (int)RewardTypeEnum.RteGold || type == (int)RewardTypeEnum.RteDiamond)//金币 钻石
                    {
                        if (!currentRes.ContainsKey(type))
                        {
                            currentRes[type] = 0;
                        }
                        currentRes[type] += num;
                    }
                    else if (type == (int)RewardTypeEnum.RteItem)//物品
                    {
                        int itemCfgId = it[1];
                        if (!currentRes.ContainsKey(itemCfgId))
                        {
                            currentRes[itemCfgId] = 0;
                        }
                        currentRes[itemCfgId] += num;
                    }
                }
            }
        }

        private void UpdateConsumeGrid()
        {
            List<RewardView> res = new List<RewardView>();

            foreach (var kv in currentRes)
            {
                int item = kv.Key;
                int value = kv.Value;
                if (item == (int)RewardTypeEnum.RteGold)
                {
                    res.Insert(0, new RewardView(RewardTypeEnum.RteGold, 0, value));
                    List<int> cost = new List<int>();
                    cost.Add((int)RewardTypeEnum.RteGold);
                    cost.Add(0);
                    cost.Add(value);
                    costSum.Add(cost);
                }
                else if (item == (int)RewardTypeEnum.RteDiamond)
                {
                    List<int> cost = new List<int>();
                    res.Insert(1, new RewardView(RewardTypeEnum.RteDiamond, 0, value));
                    cost.Add((int)RewardTypeEnum.RteDiamond);
                    cost.Add(0);
                    cost.Add(value);
                    costSum.Add(cost);
                }
                else
                {
                    List<int> cost = new List<int>();
                    res.Add(new RewardView(RewardTypeEnum.RteItem, item, value));
                    cost.Add((int)RewardTypeEnum.RteItem);
                    cost.Add(item);
                    cost.Add(value);
                    costSum.Add(cost);
                }
            }
            consumeGrid_UIControlPool.UpdateList<RewardView, ConsumeBar>(res);
            
        }

        private void clickCurAction(PetGemInfo gemInfo)
        {
            GameDocument.Instance.UIManager.ShowUI<PetGemAttributeTip>().SetData(gemInfo);

        }

        public void RevertUI()
        {
            Init();
        }
    }
}
