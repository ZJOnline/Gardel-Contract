using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("StoneRiftSkillView", EnumUIType.Page)]
    public partial class StoneRiftSkillView : UIViewModelBase
    {

        private StoneRiftSkillItem selectItem = null;

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(OnClick_Hide);
            CurrencyBar.SetType(MoneyType.Item, null, 666001);
            CurrencyBar1.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            Image_FloatTipInvoker.OnClick += OnClick_BG;
            Viewport_FloatTipInvoker.OnClick += OnClick_BG;
            SkillTree.Init(OnClick_Skill);
            if(selectItem == null)
            {
                SkillDetail.gameObject.SetActive(false);
            }
            else
            {
                SkillDetail.gameObject.SetActive(true);
            }
        }

        protected override void OnHide()
        {
            Image_FloatTipInvoker.OnClick -= OnClick_BG;
            Viewport_FloatTipInvoker.OnClick -= OnClick_BG;
            selectItem = null;
        }

        private void OnClick_Hide()
        {
            Hide();
        }


        private void OnClick_Skill(StoneRiftSkillItem item)
        {
            if(selectItem != null)
            {
                selectItem.SetSelect(false);
            }
            if(item == null)
            {
                SkillDetail.gameObject.SetActive(false);
                selectItem = item;
            }
            else
            {
                selectItem = item;
                selectItem.SetSelect(true);
                SkillDetail.gameObject.SetActive(true);
                //…Ë÷√œÍœ∏–≈œ¢
                SkillDetail.SetData(item.info);
            }
        }

        private void OnClick_BG()
        {
            //OnClick_Skill(null);
        }
    }
}
