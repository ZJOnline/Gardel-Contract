using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("InsufficientView", EnumUIType.Window)]
    public partial class InsufficientView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() =>
            {
                Hide();
            });
        }

        protected override void OnShow()
        {

        }


        protected override void OnHide()
        {

        }

        public void SetPetGemInfo(PetGemInfo petGemInfo)
        {
            var item = new RewardView(Proto.RewardTypeEnum.RteGem, petGemInfo.petGemConfig.id, 0,new PetGemInfoExtraParameter(){ isTemp=true, isShowStart=false});
            CommItem.SetData(item);
            Name.text = item.Name;
            Desc.text = item.Desc;
            var infos = GameDocument.Instance.TargetManager.PetGemDropInfos();
            GoScrollView_LoopListView.UpdateList<InsufficientInfo, InsufficientViewItem>(this, infos);
        }
        public void SetData(int type, int id)
        {
            var infos = GameDocument.Instance.TargetManager.FindByItem(type, id);
            GoScrollView_LoopListView.UpdateList<InsufficientInfo, InsufficientViewItem>(this, infos);
            var item = new RewardView(type, id, 0);
            Name.text = item.Name;
            CommItem.SetData(item);
            Desc.text = item.Desc;
        }
    }

}
