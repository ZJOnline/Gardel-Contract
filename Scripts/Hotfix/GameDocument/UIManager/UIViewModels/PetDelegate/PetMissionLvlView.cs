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

namespace ETHotfix
{
    /// <summary>
    /// 委托等级界面
    /// </summary>
    [UIViewModel("PetMissionLvlView", EnumUIType.Window)]
    public partial class PetMissionLvlView : UIViewModelBase
    {
        PetDelegateManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetDelegateManager;
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
            CurrentLvlItem.SetLevel(manager.CurrentLvl);
            NextLvlItem.SetLevel(Mathf.Min(manager.MaxMissionLvl, manager.CurrentLvl + 1));
            List<Vector2Int> vector2s = new List<Vector2Int>();
            PetMissionLevel cfg = manager.GetPetMissionLvlCfgByLvl(manager.CurrentLvl);
            if (cfg.uptarget.Count > 0)
            {
                foreach (var item in cfg.uptarget)
                {
                    int star = item[0];
                    int pro = manager.GetLevelPro(star);
                    Vector2Int vector = new Vector2Int(star, pro);
                    vector2s.Add(vector);
                }
                Progresss_UIControlPool.Show();
                Progresss_UIControlPool.UpdateList<Vector2Int, PetMissProgressItem>(vector2s);
                MaxLvlItem.gameObject.SetActive(false);
            }
            else
            {
                MaxLvlItem.gameObject.SetActive(true);
                Progresss_UIControlPool.Hide();
            }
        }
    }
}