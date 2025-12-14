using ETHotfix;
using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix
{
    public class WorldMapViewNode : UIControllerBase
    {
        [UIFieldInit("ItemButton")]
        public List<UnityEngine.UI.Image> ItemButton_Image;
        [UIFieldInit("ItemButton")]
        public List<WorldMapViewItem> ItemButton_WorldMapViewItem;
        [UIFieldInit("ItemButton")]
        public List<ButtonEx> ItemButton_ButtonEx;


        protected override void OnAwake()
        {
            
        }

        protected override void OnShow()
        {
           
        }

        public void SetData(List<MainLineMission> mainLines)
        {
            for (int i = 0; i < mainLines.Count; i++)
            {
                if (i < ItemButton_WorldMapViewItem.Count)
                {
                    ItemButton_WorldMapViewItem[i].SetChapter(mainLines[i]);
                }
            }

        }

        protected override void OnHide()
        {
           
        }
    }
}