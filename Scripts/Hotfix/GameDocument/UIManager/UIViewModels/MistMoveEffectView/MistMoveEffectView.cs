using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    [UIViewModel("MistMoveEffectView", EnumUIType.Window)]
    public partial class MistMoveEffectView : UIViewModelBase
    {
        private MistMoveEffectManager manager;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(this.Hide);
            this.manager = GameDocument.Instance.MistMoveEffectManager;
        }

        protected override void OnShow()
        {
            this.manager.OnReceiveInfo += this.OnReceiveInfo;
            this.manager.OnChooseEffectSucc += this.OnChooseSucc;

            this.manager.RequestMoveEffectInfo();

            //²âÊÔ¡ý
            //this.ScrollRect_LoopListView.UpdateList<MistMoveEffectConfig, MistMoveEffectItem>(this, this.manager.effectConfigs.ToList());
        }

        private void OnReceiveInfo()
        {
            this.ScrollRect_LoopListView.UpdateList<MistMoveEffectConfig, MistMoveEffectItem>(this, this.manager.effectConfigs.ToList());
        }

        private void OnChooseSucc(int selectedId)
        {
            this.ScrollRect_LoopListView.UpdateList<MistMoveEffectConfig, MistMoveEffectItem>(this, this.manager.effectConfigs.ToList());
        }

        protected override void OnHide()
        {
            this.manager.OnReceiveInfo -= this.OnReceiveInfo;
            this.manager.OnChooseEffectSucc -= this.OnChooseSucc;
        }
    }
}
