using System.Collections.Generic;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    public static class ContestArenaUtil
    {
        /// <summary>
        /// 擂台屏幕下表,1开始
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public static int GetScreenId(this CrossArenaOneInfo info)
        {
            return (info.TableSort - 1) / ContestArenaConst.ONE_SCREEN_CONTEST_COUNT + 1;
        }

        /// <summary>
        /// 一屏的擂台下标,0开始
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public static int GetTableIdx(this CrossArenaOneInfo info)
        {
            return (info.TableSort - 1) % ContestArenaConst.ONE_SCREEN_CONTEST_COUNT;
        }

        public static int GetSceneId(this CrossArenaOneInfo info)
        {
            return GetSceneIdByTableId(info.TableId);
        }

        public static int GetSceneIdByTableId(int tableId)
        {
            return tableId / ContestArenaConst.TABLE_ID_CONST;
        }
        
        public static int GetTableSortByTableId(int tableId)
        {
            return tableId % ContestArenaConst.TABLE_ID_CONST;
        }
        
        public static int GetScreenIdBySort(int tableSort)
        {
            return (tableSort - 1) / ContestArenaConst.ONE_SCREEN_CONTEST_COUNT + 1;
        }

        public static bool IsQueueFull(this CrossArenaOneInfo info)
        {
            var sceneCfg =
                LogicConfigManager.Instance.CrossArenaScene_id[
                    GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId];
            return info.Queue.Count >= sceneCfg.queuenum;
        }
        // public static string GetResImage(this CrossArenaState state)
        // {
        //     switch (state)
        //     {
        //         case CrossArenaState.Idle:
        //             return UISpriteLoader.ContestArenaView._leitai_img_x1;
        //         case CrossArenaState.Wait:
        //             return UISpriteLoader.ContestArenaView._leitai_img_x2;
        //         case CrossArenaState.Ready:
        //         case CrossArenaState.Settle:
        //         case CrossArenaState.Fight:
        //             return UISpriteLoader.ContestArenaView._leitai_img_x2;
        //     }
        //
        //     return UISpriteLoader.ContestArenaView._leitai_img_x1;
        // }
        public static string GetText(this CrossArenaState state)
        {
            switch (state)
            {
                case CrossArenaState.Idle:
                    return GameDocument.Instance.StrLib[82006];
                case CrossArenaState.Wait:
                    return GameDocument.Instance.StrLib[7717];
                case CrossArenaState.Ready:
                    return GameDocument.Instance.StrLib[82007];
                case CrossArenaState.Fight:
                    return GameDocument.Instance.StrLib[6638];
                case CrossArenaState.Settle:
                    return GameDocument.Instance.StrLib[82008];
            }

            return GameDocument.Instance.StrLib[9207];
        }

        public static void SetWinning(CImage image, Text text, int count)
        {
            if (image == null)
            {
                return;
            }
            var cfg = LogicConfigManager.Instance.WinningStreakConfig_wincount[count];
            if (cfg == null)
            {
                for (int i = 0; i < 100; i++)
                {
                    var tmpCfg = LogicConfigManager.Instance.WinningStreakConfig_wincount[i];

                    if (tmpCfg == null)
                    {
                        break;
                    }

                    cfg = tmpCfg;
                }
            }

            if (text != null)
            {
                text.text = count.ToString();//GameDocument.Instance.StrLib[cfg.name];
            }
            image.SetSprite(cfg.icon);
        }

        /// <summary>
        /// 通过荣誉等级获取荣誉名字
        /// </summary>
        /// <param name="lv"></param>
        /// <returns></returns>
        public static string GetTitleNameByLv(int lv)
        {
            var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[lv];
            if (cfg != null)
            {
                return GameDocument.Instance.StrLib[cfg.name];
            }

            return string.Empty;
        }
        
        public static List<int> GetScoreItem(int evtId)
        {
            var scoreItem = LogicConfigManager.Instance.CrossArenaCfg.awardgrade;
            var cfg = LogicConfigManager.Instance.CrossArenaEvent_id[evtId];
            if (cfg == null)
            {
                return null;
            }

            // List<int> scores = new List<int>(){scoreItem[0],scoreItem[1],0};
            //
            // for (int i = 0; i < cfg.award.Count; i++)
            // {
            //     var award = cfg.award[i];
            //     if (award[0] == scoreItem[0] && award[1]==scoreItem[1])
            //     {
            //         scores[2] += award[2];
            //     }
            // }
            //
            // return scores;

            if (cfg.award.Count == 0)
            {
                return null;
            }

            return cfg.award[0];
        }
        
        public static int WeightRandom(List<List<int>> rawData)
        {
            int totalWeight = 0;
            List<List<int>> weight = new List<List<int>>();
            for (int i = 0; i < rawData.Count; i++)
            {
                weight.Add(new List<int>(){totalWeight,totalWeight + rawData[i][1],rawData[i][0]});
                totalWeight += rawData[i][1];
            }

            int r = UnityEngine.Random.Range(0, totalWeight);
            var wei = weight.Find(w => w[0] <= r && r < w[1]);
            return wei[2];
        }

        public static int RewardScore(this CrossArenaWinTask cfg)
        {
            var rewardConfig = LogicConfigManager.Instance.RewardConfig_rewardid[cfg.reward];
            
            for (int i = 0; i < rewardConfig.showreward.Count; i++)
            {
                if (rewardConfig.showreward[i][0] == 28)
                {
                    return rewardConfig.showreward[i][2];
                }
            }

            return 0;
        }
    }
}