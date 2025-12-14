using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistMoveEffectItem : UIControllerBase,ILoopListItem<MistMoveEffectConfig>
    {
        [UIFieldInit("MistMoveEffectMark")]
        public ETHotfix.MistMoveEffectMark MistMoveEffectMark;
        [UIFieldInit("MoveEffectDesText")]
        public UnityEngine.UI.Text MoveEffectDesText;
        [UIFieldInit("MoveEffectBuffsNode")]
        public ETHotfix.UIControlPool MoveEffectBuffsNode_UIControlPool;
        [UIFieldInit("MoveEffectBuffsNode")]
        public UnityEngine.UI.HorizontalLayoutGroup MoveEffectBuffsNode_HorizontalLayoutGroup;
        [UIFieldInit("Button")]
        public CImage Button_Image;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("ButtonText")]
        public GameClass.UI.LocalizationText ButtonText;
        [UIFieldInit("RewardViewFloatInvoker")]
        public ETHotfix.RewardViewFloatInvoker RewardViewFloatInvoker;



        private MistMoveEffectManager manager;
        private MistMoveEffectConfig config;//配置表对象
        private MistMoveEffectInfo info;//协议对象
        private enum ButtonState { Unactivated,Equip,Remove};//当前按钮点击后所触发的操作；Uncativated表示不可点击（未激活）
        private ButtonState buttonState;

        public bool IsOwn { get => this.info != null; }//该拖尾特效是否是玩家已拥有的
        public bool IsEquipped { get => this.info != null && this.manager.CurMoveEffectId == this.info.MoveEffectId; }//该拖尾特效是否是已装备的

        public void SetData(MistMoveEffectConfig config)
        {
            this.config = config;
            this.info = this.manager.GetInfoById(config.id);

            this.MistMoveEffectMark.SetData(config);//特效组件

            this.MoveEffectDesText.text = GameDocument.Instance.StrLib[this.config.qualify];

            this.SetButtonState();

            this.MoveEffectBuffsNode_UIControlPool.UpdateList<List<int>, MistMoveEffectAmount>(config.showadditionamount);

            this.RewardViewFloatInvoker.SetRewardView(new RewardView(RewardTypeEnum.RteMistMoveEffect, config.id, 1), true);
        }

        private void SetButtonState()
        {
            if (this.IsOwn)
            {
                this.Button_ButtonEx.interactable = true;
                if (this.IsEquipped)
                {
                    //已装备，点击按钮表示卸下
                    this.ButtonText.text = GameDocument.Instance.StrLib[560];
                    this.buttonState = ButtonState.Remove;
                }
                else
                {
                    //未装备，点击按钮表示装备
                    this.ButtonText.text = GameDocument.Instance.StrLib[3520];
                    this.buttonState = ButtonState.Equip;
                }

            }
            else
            {
                //未拥有
                this.Button_ButtonEx.interactable = false;
                this.ButtonText.text = GameDocument.Instance.StrLib[9003];
                this.buttonState = ButtonState.Unactivated;
            }

        }

        private async void OnClickButton()
        {
            switch (this.buttonState)
            {
                case ButtonState.Equip:
                    await this.manager.RequestChooseMoveEffect(this.config.id);
                    break;
                case ButtonState.Remove:
                    await this.manager.RequestChooseMoveEffect(this.config.id);
                    break;
            }
        }

        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.MistMoveEffectManager;
            this.Button_ButtonEx.onClick.Add(this.OnClickButton);
        }

    }
}
