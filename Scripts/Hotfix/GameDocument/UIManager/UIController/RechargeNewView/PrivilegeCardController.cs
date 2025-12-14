using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using GameClass.UI;

namespace ETHotfix
{
    public class PrivilegeCardController : UIControllerBase, IRevertableUI
    {
        [UIFieldInit("CardItem")]
        public List<ETHotfix.PrivilegeCardItem> CardItem;

        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {
            GameDocument.Instance.MonthlyCardManager.action_UpdatePrivilegeCard += OnUpdateUI;
            GameDocument.Instance.MonthlyCardManager.Send_CS_ClaimPrivilegedCard();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MonthlyCardManager.action_UpdatePrivilegeCard -= OnUpdateUI;
        }

        public void OnUpdateUI()
        {
            var configlist = GameDocument.Instance.ExcelLoader.GetExcelData<PrivilegedCardCfg>().ToList();
            for (int i = 0; i < CardItem.Count; i++)
            {
                if(i < configlist.Count)
                {
                    CardItem[i].SetData(configlist[i]);
                    CardItem[i].gameObject.SetActive(true);
                }
                else
                {
                    CardItem[i].gameObject.SetActive(false);
                }
            }
        }

        public void RevertUI()
        {
            GameDocument.Instance.MonthlyCardManager.Send_CS_ClaimPrivilegedCard();
        }
    }
}
