using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using GPCommon;

namespace ETHotfix
{
    public class PetFightSettleView_StarBar : UIControllerBase
    {
        [UIFieldInit("StarList")]
        public List<GameObject> StarGoList;

        public async void SetData(Dictionary<int, bool> starDict)
        {
            int starCount = 0;
            foreach (var starRes in starDict.Values)
            {
                starCount += starRes ? 1 : 0;
            }

            for (int i = 0; i < StarGoList.Count; i++)
            {
                StarGoList[i].SetActiveEx(false);
            }

            for (int i = 0; i < StarGoList.Count; i++)
            {
                await 0.5f;
                StarGoList[i].SetActiveEx(i < starCount);
            }
        }
    }
}
