using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("TrainingNpcEventTipsView", EnumUIType.Window)]
    public partial class TrainingNpcEventTipsView : UIViewModelBase
    {
        private int curEventId;
        private int firstEventId;
        public List<ButtonEx> choseBtns = new List<ButtonEx>();
        private bool isOver;
        private List<int> choiceIndexs = new List<int>();

        protected override void OnAwake()
        {
            GoBtn_ButtonEx.onClick.AddListener(Hide);
            FullMask_ButtonEx.onClick.AddListener(OnClickFullMask);
            
            GoBtn_ButtonEx.gameObject.SetActiveEx(false);
            
            LeftName.text = GameDocument.Instance.StrLib[9400];
        }

        protected override void OnShow()
        {
            choiceIndexs.Clear();
        }

        private void OnClickFullMask()
        {
            if (isOver)
            {
                GameDocument.Instance.TrainingManager.ReqTrainNpcEventResult(choiceIndexs);
                Hide();
                return;
            }
        }
        
        private Text GetButtonText(int idx)
        {
            if (idx < choseBtns.Count)
            {
                var btn1 = choseBtns[idx];
                btn1.gameObject.SetActiveEx(true);
                return choseBtns[idx].GetComponentInChildren<Text>();
            }
            var btn = GameObject.Instantiate(GoBtn_ButtonEx, GoBtn_ButtonEx.transform.parent);
            choseBtns.Add(btn);
            btn.gameObject.SetActiveEx(true);
            btn.onClick.Add(OnClickSelect, idx);
            var text = btn.GetComponentInChildren<Text>();
            return text;
        }

        private void OnClickSelect(object[] args)
        {
            if (isOver)
            {
                GameDocument.Instance.TrainingManager.ReqTrainNpcEventResult(choiceIndexs);
                Hide();
                return;
            }
            var idx = (int) args[0];
            var evtCfg = LogicConfigManager.Instance.TrainingMapEvent_id[curEventId];
            var evtId = evtCfg.events[idx];
            SetEvent(evtId,idx);
        }

        private void SetEvent(int id,int evtIdx=-1)
        {
            if (evtIdx != -1)
            {
                choiceIndexs.Add(evtIdx);
            }
            
            curEventId = id;
            var evtCfg = LogicConfigManager.Instance.TrainingMapEvent_id[id];
            dialogueText.text = GameDocument.Instance.StrLib[evtCfg.tips];

            for (int i = 0; i < choseBtns.Count; i++)
            {
                var btn = choseBtns[i];
                btn.gameObject.SetActiveEx(false);
            }

            if (!string.IsNullOrEmpty(evtCfg.npcheadimg))
            {
                LeftRes.SetSprite(evtCfg.npcheadimg);
                LeftRes.SetNativeSize();
            }

            if (evtCfg.npcname > 0)
            {
                LeftName.text = GameDocument.Instance.StrLib[evtCfg.npcname];
            }
            
            isOver = true;
            bool hasText = false;
            for (int i = 0; i < evtCfg.events.Count; i++)
            {
                isOver = false;
                var evtId = evtCfg.events[i];
                var evt = LogicConfigManager.Instance.TrainingMapEvent_id[evtId];
                if (evt.btntext > 0)
                {
                    GetButtonText(i).text = GameDocument.Instance.StrLib[evt.btntext];
                    hasText = true;
                }
                else
                {
                    GetButtonText(i).text = GameDocument.Instance.StrLib[1];
                }
            }

            FullMask_ButtonEx.gameObject.SetActiveEx(isOver);
            // if (isOver)
            // {
            //     GetButtonText(0).text = GameDocument.Instance.StrLib[1];
            // }
        }
        
        public void SetData(int data)
        {
            Image_DOTweenAnimation.DOPlay();
            firstEventId = data;
            SetEvent(data);
        }
    }
}