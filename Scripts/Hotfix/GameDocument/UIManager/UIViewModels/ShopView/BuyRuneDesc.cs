using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System.Text;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class BuyRuneDesc : UIControllerBase, IBuyItemDesc
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name;
        [UIFieldInit("desc")]
        public GameClass.UI.LocalizationText desc;
        [UIFieldInit("properties")]
        public ETHotfix.UIControlPool properties_UIControlPool;
        [UIFieldInit("properties")]
        public UnityEngine.UI.VerticalLayoutGroup properties_VerticalLayoutGroup;


        StringBuilder stringBuilder = new StringBuilder();


        public void SetShopInfo(ShopSell shopSell)
        {
            if (shopSell.cargo[0] != (int)RewardTypeEnum.RteRune)
                return;
            name.text = GameDocument.Instance.StrLib[shopSell.name];
            RewardView rewardView = new RewardView(shopSell.cargo);
            SetData(rewardView);
        }
        public void SetItemInfo(RewardView rewardView)
        {
            if (rewardView.Type != RewardTypeEnum.RteRune)
                return;
            name.text = rewardView.Name;
            SetData(rewardView);
        }
        /// <summary>
        /// 底层方法
        /// </summary>
        /// <param name="rewardView"></param>
        private void SetData(RewardView rewardView)
        {
            stringBuilder.Clear();
            CommItem_CommItem.SetRewardView(rewardView);
            PetRuneProperties petRune = GameDocument.Instance.RuneManager.PetRuneBaseFindId(rewardView.Id);
            var buffIds = GameDocument.Instance.RuneManager.GetRuneBuffid(petRune.runesuit);
            PetRuneExp petRuneExp = GameDocument.Instance.RuneManager.GetPetRuneExpCfg(petRune.runetype, petRune.runerarity, 1);
            Debug.Log("runetype==>" + petRune.runetype);
            var properties = petRuneExp.baseproperties.FirstOrDefault((it) => it[0] == petRune.runetype);
            properties_UIControlPool.UpdateList<List<int>, PetPropertyItem>(petRuneExp.baseproperties);
            for (int i = 0; i < buffIds.Count; i++)
            {
                List<int> list = buffIds[i];
                BuffDisplayCfg buffDisplay = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][list[1]];
                var str = string.Format(GameDocument.Instance.StrLib[1611], list[0], buffDisplay.GetBuffDesc());
                stringBuilder.AppendLine(str);
            }
            desc.text = stringBuilder.ToString();
        }
    }
}