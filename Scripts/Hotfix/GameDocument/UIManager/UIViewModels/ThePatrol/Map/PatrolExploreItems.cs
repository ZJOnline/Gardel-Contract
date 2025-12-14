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
    public partial class PatrolExploreItems : UIControllerBase
    {
        [UIFieldInit("exploreItems")]
        public List<ExploreItem> exploreItems;
        [UIFieldInit("layoutGroup")]
        public HorizontalLayoutGroup layoutGroup;
        private float xOffset = 157f;
        
        public ExploreItem GetExploreItem(int index)
        {
            return exploreItems[index];
        }
        public void SetLineIndex(int lineCount)
        {
            layoutGroup.padding.left = (int)((lineCount + 1) % 2 * xOffset);
        }
        public float GetItemDistance()
        {
            return layoutGroup.spacing;
        }
    }
}