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
    public partial class PetMissProgressItem : UIControllerBase, IUIPool<Vector2Int>
    {
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider;
        [UIFieldInit("Describe")]
        public UnityEngine.UI.Text Describe;
        [UIFieldInit("progressNumber")]
        public UnityEngine.UI.Text progressNumber_Text;
        [UIFieldInit("progressNumber")]
        public UnityEngine.UI.Outline progressNumber_Outline;

        PetDelegateManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetDelegateManager;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data">x star  y progress  </param>
        public void PoolSetData(Vector2Int data)
        {
            int star = data.x;
            int progress = data.y;
            PetMissionLevel cfg = manager.GetPetMissionLvlCfgByLvl(manager.CurrentLvl);
            List<int> list = cfg.uptarget.FirstOrDefault(s => data.x == s[0]);
            if (list == null)
            {
                Debug.LogError("服务器或者配置有问题");
                return;
            }
            float maxProgress = list[1];
            progressNumber_Text.text = progress + "/" + maxProgress;
            if (star == 0)
            {
                Describe.text = string.Format(GameDocument.Instance.StrLib[1846], maxProgress);
            }
            else
            {
                Describe.text = string.Format(GameDocument.Instance.StrLib[1842], maxProgress, star);
            }
            progressSlider.value = progress / maxProgress;
        }
    }
}