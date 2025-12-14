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
    public partial class PetMissionLvlStarItem : UIControllerBase, IUIPool<Vector2Int>
    {
        [UIFieldInit("PetLevelStar")]
        public ETHotfix.PetLevelStar PetLevelStar_PetLevelStar;
        [UIFieldInit("PetLevelStar")]
        public UnityEngine.UI.HorizontalLayoutGroup PetLevelStar_HorizontalLayoutGroup;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        public void PoolSetData(Vector2Int data)
        {
            if (data.x == 0)
            {
                PetLevelStar_PetLevelStar.Hide();
                Text.gameObject.SetActive(false);
            }
            else
            {
                PetLevelStar_PetLevelStar.Show();
                Text.gameObject.SetActive(true);
                PetLevelStar_PetLevelStar.SetStar(data.x);
                Text.text = string.Format(GameDocument.Instance.StrLib[1840], data.y);
            }
        }
    }
}