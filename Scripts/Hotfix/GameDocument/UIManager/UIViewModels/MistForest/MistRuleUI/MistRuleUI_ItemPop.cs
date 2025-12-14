using System;
using System.Collections;
using System.Collections.Generic;
using ETModel.Proto;
using Excel;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MistRuleUI_ItemPop : UIControllerBase
    {
        [UIFieldInit("itemDes")]
        public Text ItemDes;
        [UIFieldInit("itemName")]
        public Text ItemName;

        public void SetItemData(int itemId, Vector3 position)
        {
            if (itemId == 0)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);

            var itemConfig =
                GameDocument.Instance.ExcelLoader.GetExcelData<MistItem>()["itemid"][itemId];

            ItemName.text = GameDocument.Instance.StrLib[itemConfig.itemname];
            ItemDes.text = GameDocument.Instance.StrLib[itemConfig.itemdes];
            ItemName.color = itemConfig.quality.GetQualityColor();
            gameObject.transform.position = position;
            gameObject.transform.localPosition += new Vector3(0, 60);
        }
    }
}
