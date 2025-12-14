using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class TreasureChestItem
    {
        private List<TreasureChestShowItemData> mustAwards = new List<TreasureChestShowItemData>();
        private List<TreasureChestShowItemData> randomAwards = new List<TreasureChestShowItemData>();
        /// <summary>
        /// 共享随机奖励
        /// </summary>
        private List<TreasureChestShowItemData> shareRandomAwards = new List<TreasureChestShowItemData>();
        private List<TreasureChestShowItemData> tempAwards = new List<TreasureChestShowItemData>();
        private List<TreasureChestShowItemData> lvlAwards = new List<TreasureChestShowItemData>();
        /// <summary>
        /// 盲盒奖励
        /// </summary>
        private List<TreasureChestShowItemData> blindBoxAwards = new List<TreasureChestShowItemData>();
        public List<RewardView> ChooesAwards { get; private set; } = new List<RewardView>();
        private Dictionary<Vector2Int, List<List<int>>> randomRewardDic = new Dictionary<Vector2Int, List<List<int>>>();
        private Dictionary<Vector2Int, List<List<int>>> shareRandomRewardDic = new Dictionary<Vector2Int, List<List<int>>>();
        private Dictionary<Vector2Int, List<List<int>>> lvlRandomRewardDic = new Dictionary<Vector2Int, List<List<int>>>();
        private Dictionary<Vector2Int, List<List<int>>> blindBoxRewardDic = new Dictionary<Vector2Int, List<List<int>>>();
        bool isLvlReward = false;
        public bool IsChooesAward { get; private set; } = false;
        public Item item;
        public int title;
        public TreasureChestItem(Item item)
        {
            this.item = item;
            title = item.name;
            foreach (List<int> list in item.mustreward)
            {
                mustAwards.Add(new TreasureChestShowItemData(list[0], list[1], list[2], TreasureChestTag.Must, list[2], list[2]));
            }
            SetRandomList(item.randomrewards, shareRandomRewardDic, ref shareRandomAwards);
            switch (item.paramname)
            {
                case ItemParamName.chooseReward:
                    IsChooesAward = true;
                    foreach (List<int> list in item.paramstr)
                    {
                        TreasureChestShowItemData data = new TreasureChestShowItemData(list[0], list[1], list[2], TreasureChestTag.None, list[2], list[2]);
                        mustAwards.Add(data);
                        ChooesAwards.Add(data.RewardView);
                    }
                    break;
                case ItemParamName.lvReward:
                    isLvlReward = true;
                    break;
                case ItemParamName.mustRandom:
                    SetRandomList(item.paramstr, randomRewardDic, ref randomAwards);
                    break;
                case ItemParamName.blindBox:
                    SetblindBoxList(item.paramstr, blindBoxRewardDic, ref blindBoxAwards);
                    break;
            }
            mustAwards = mustAwards.OrderByDescending((s) => s.RewardView.Quality).ToList();
        }
        private void SetRandomList(List<List<int>> listList, Dictionary<Vector2Int, List<List<int>>> randomRewardDic,ref List<TreasureChestShowItemData> randomAwards)
        {
            foreach (List<int> list in listList)//随机
            {
                Vector2Int key = new Vector2Int(list[0], list[1]);
                if (!randomRewardDic.ContainsKey(key))
                {
                    randomRewardDic.Add(key, new List<List<int>>());
                }
                randomRewardDic[key].Add(list);
            }
            foreach (var keyPair in randomRewardDic)
            {
                var keyIntList = keyPair.Value.OrderBy((it) => it[2]);
                int minNumber = keyIntList.First()[2];
                int maxNumber = keyIntList.Last()[2];
                TreasureChestShowItemData data = new TreasureChestShowItemData(keyPair.Key.x, keyPair.Key.y, 0, TreasureChestTag.Random, minNumber, maxNumber);
                randomAwards.Add(data);
            }
            randomAwards = randomAwards.OrderByDescending((s) => s.RewardView.Quality).ToList();
        }
        private void SetblindBoxList(List<List<int>> listList, Dictionary<Vector2Int, List<List<int>>> blindBoxRewardDic, ref List<TreasureChestShowItemData> blindBoxAwards)
        {
            foreach (List<int> list in listList)//随机
            {
                Vector2Int key = new Vector2Int(list[0], list[1]);
                if (!blindBoxRewardDic.ContainsKey(key))
                {
                    blindBoxRewardDic.Add(key, new List<List<int>>());
                }
                blindBoxRewardDic[key].Add(list);
            }
            foreach (var keyPair in blindBoxRewardDic)
            {
                var keyIntList = keyPair.Value.OrderBy((it) => it[2]);
                int minNumber = keyIntList.First()[2];
                int maxNumber = keyIntList.Last()[2];
                TreasureChestShowItemData data = new TreasureChestShowItemData(keyPair.Key.x, keyPair.Key.y, 0, TreasureChestTag.Random, minNumber, maxNumber);
                blindBoxAwards.Add(data);
            }
            blindBoxAwards = blindBoxAwards.OrderByDescending((s) => s.RewardView.Quality).ToList();
        }
        public List<TreasureChestShowItemData> GetShowAwards()
        {
            tempAwards.Clear();
            lvlAwards.Clear();
            lvlRandomRewardDic.Clear();
            if (isLvlReward)
            {
                var playerLv = GameDocument.Instance.PlayerManager.PlayerLv;
                foreach (var it in item.paramstr)
                {
                    if (it[0] <= playerLv && it[1] >= playerLv)
                    {
                        int rewardId = it[2];
                        RewardConfig rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][rewardId];
                        foreach (var reward in rewardConfig.showreward)
                        {
                            lvlAwards.Add(new TreasureChestShowItemData(reward[0], reward[1], reward[2], TreasureChestTag.Must, reward[2], reward[2]));
                        }
                        foreach (List<int> list in rewardConfig.randomreward)//随机
                        {
                            Vector2Int key = new Vector2Int(list[0], list[1]);
                            if (!lvlRandomRewardDic.ContainsKey(key))
                            {
                                lvlRandomRewardDic.Add(key, new List<List<int>>());
                            }
                            lvlRandomRewardDic[key].Add(list);
                        }
                        foreach (var keyPair in lvlRandomRewardDic)
                        {
                            var keyIntList = keyPair.Value.OrderBy((s) => s[2]);
                            int minNumber = keyIntList.First()[2];
                            int maxNumber = keyIntList.Last()[2];
                            TreasureChestShowItemData data = new TreasureChestShowItemData(keyPair.Key.x, keyPair.Key.y, 0, TreasureChestTag.Random, minNumber, maxNumber);
                            lvlAwards.Add(data);
                        }
                    }
                }
                tempAwards.AddRange(lvlAwards);
                tempAwards.AddRange(mustAwards);
                tempAwards.AddRange(shareRandomAwards);
                tempAwards = tempAwards.OrderByDescending((s) => s.RewardView.Quality).ToList();
                tempAwards.AddRange(randomAwards);
                tempAwards.AddRange(blindBoxAwards);
            }
            else
            {
                tempAwards.AddRange(mustAwards);
                tempAwards.AddRange(shareRandomAwards);
                tempAwards.AddRange(randomAwards);
                tempAwards.AddRange(blindBoxAwards);
            }
            return tempAwards;
        }

    }
}
