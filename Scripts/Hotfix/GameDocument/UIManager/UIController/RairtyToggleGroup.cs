/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/2 16:13:17
* 文件名：RairtyToggleGroup
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    /// <summary>
    /// 品质筛选toggle组
    /// </summary>
    public class RairtyToggleGroup : UIControllerBase
    {
        [UIFieldInit("toggleGroup")]
        public UnityEngine.UI.HorizontalLayoutGroup toggleGroup_HorizontalLayoutGroup;
        [UIFieldInit("toggleGroup")]
        public ETHotfix.UIControlPool toggleGroup_UIControlPool;
        /// <summary>
        /// 是否比较品质的index，即为3和4是同一组
        /// </summary>
        private bool isCompareIndex = true;
        List<CommToggleData> runeToggleDatas = new List<CommToggleData>();
        HashSet<int> choesedRairtyHash = new HashSet<int>();
        public event Action ChoesChange;
        public bool IsCompareIndex
        {
            set
            {
                isCompareIndex = true;
            }
            get => isCompareIndex;
        }

        /// <summary>
        /// 是否有目标品质
        /// </summary>
        /// <param name="targetRarity"></param>
        /// <returns></returns>
        public bool HasTargetRairty(int targetRarity)
        {
            targetRarity = targetRarity.ClampRarity() > 10 ? 10 : targetRarity;
            return choesedRairtyHash.Contains(targetRarity);
        }
        public void InitRarity(List<int> raritys)
        {
            foreach (var rarity in raritys)
            {
                string name = GameDocument.Instance.StrLib[rarity.GetRarityInfo().Cfg.tag];
                name = CommonTools.SetNameByQuality(name, rarity);
                CommToggleData commToggle = new CommToggleData()
                {
                    Name = name,
                    parameter = rarity
                };
                runeToggleDatas.Add(commToggle);
            }
            toggleGroup_UIControlPool.UpdateList<CommToggleData, SimpleToggle>(runeToggleDatas, (s) =>
            {
                s.ChoesAction = OnChoesRuneRarity;
                s.ChoesIt();
                AddRarity((int)s.parameter);
            });
            ChoesChange?.Invoke();
        }

        /// <summary>
        /// 通用初始化
        /// </summary>
        public void CommonInit()
        {
            List<int> raritys = new List<int>();
            for (int i = 1; i <= 5; i++)
            {
                int rarity = 2 * i - 1;
                raritys.Add(rarity);
            }
            InitRarity(raritys);
        }

        private void OnChoesRuneRarity(object arg1, bool arg2)
        {
            if (arg1 is int rarity)
            {
                if (arg2)
                {
                    AddRarity(rarity);
                }
                else
                {
                    RemoveRarity(rarity);
                }
            }
            ChoesChange?.Invoke();
        }
        public void AddRarity(int rairty)
        {
            if (isCompareIndex)
            {
                choesedRairtyHash.Add(rairty + 1);
            }
            choesedRairtyHash.Add(rairty);
        }
        public void RemoveRarity(int rairty)
        {
            if (isCompareIndex)
            {
                choesedRairtyHash.Remove(rairty + 1);
            }
            choesedRairtyHash.Remove(rairty);
        }
    }
}