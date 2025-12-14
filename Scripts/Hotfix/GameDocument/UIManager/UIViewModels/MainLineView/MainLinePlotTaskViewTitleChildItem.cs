using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using GPCommon;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MainLinePlotTaskViewTitleChildItem : UIControllerBase,IUIPool<int>
    {
        [UIFieldInit("reward")]
        public CImage reward;
        [UIFieldInit("complete")]
        public CImage complete;
        [UIFieldInit("text")]
        public UnityEngine.UI.Text textCom;
        [UIFieldInit("child")]
        public Toggle child_toggle;
        [UIFieldInit("child")]
        public CImage child_Image;
        [UIFieldInit("Item")]
        public MainLinePlotTaskViewItem item;

        private int curKeyNodeID;
        private MainLineManager manager;
        private KeyNodeConfig keyNodeConfig;
        private MainLineCheckPoint mainLineCheckPoint;
        private int curKeyNodeIndex => this.manager.GetKeyNodeListByChapterId(this.keyNodeConfig.mainlinemissionid).IndexOf(this.curKeyNodeID);
        private bool isCompleted;
        private bool IsCompleted 
        {
            get { return this.isCompleted; }
            set
            {
                this.isCompleted = value;
                this.complete.enabled = isCompleted;
                if (!this.child_toggle.isOn)
                {
                    //没有选中时，才处理；选中的toggle需要特殊处理
                    this.SetCompenontState(this.isCompleted);
                }
            }
        }
        private enum RewardIcon { None = 0, Pet, Artifact }

        public void PoolSetData(int curKeyNodeID)
        {
            this.curKeyNodeID = curKeyNodeID;
            this.keyNodeConfig = this.manager.GetKeyNodeConfigById(curKeyNodeID);
            this.mainLineCheckPoint = this.manager.GetConfigByCheckPointId(this.keyNodeConfig.mainlinenodeid);

            //设置奖励icon
            this.reward.enabled = true;
            if (this.keyNodeConfig.rewardicon == (int)RewardIcon.Artifact)
            {
                this.reward.SetSprite(UISpriteLoader.MainLinePlotTaskView._zxrwxg_tb_4);
            }
            else if(this.keyNodeConfig.rewardicon == (int)RewardIcon.Pet)
            {
                this.reward.SetSprite(UISpriteLoader.MainLinePlotTaskView._zxrwxg_tb_2);
            }
            else
            {
                this.reward.enabled = false;
            }

            //设置默认选中的toggle
            if (this.curKeyNodeID == this.manager.CurKeyNodeId)
            {
                this.child_toggle.isOn = true;
                this.child_Image.SetSprite(UISpriteLoader.MainLinePlotTaskView._zxrwxg_tp_1);
                this.SetCompenontState(true);
            }
            else
            {
                this.child_toggle.isOn = false;
                this.child_Image.SetSprite(UISpriteLoader.MainLinePlotTaskView._zxrwxg_tp_0);//默认底图
            }


            this.textCom.text = GameDocument.Instance.StrLib[this.keyNodeConfig.title];
            //设置与完成状态相关的数据
            this.IsCompleted = this.CheckMissionsComplete();
        }

        private void OnToggleValueChanged(bool isOn)
        {
            if (isOn)
            {
                //选中后，无论完成与否，都显示高亮图片
                this.child_Image.SetSprite(UISpriteLoader.MainLinePlotTaskView._zxrwxg_tp_1);
                this.SetCompenontState(true);
                item.SetData(this.keyNodeConfig.mainlinemissionid, this.keyNodeConfig.id);

                this.manager.OnChangeKeyNodeByToggle?.Invoke(this.curKeyNodeIndex, this.curKeyNodeID);
            }
            else
            {
                //取消选中后，若没有完成，需要置灰
                this.child_Image.SetSprite(UISpriteLoader.MainLinePlotTaskView._zxrwxg_tp_0);
                if (!this.isCompleted)
                {
                    this.SetCompenontState(false);
                }
            }
        }

        /// <summary>
        /// 玩家点击箭头切换任务时，toggle状态也要随之切换
        /// </summary>
        /// <param name="keyNodeId"></param>
        private void OnSelectedKeyNodeChanged(int keyNodeId)
        {
            if (keyNodeId == this.curKeyNodeID && this.child_toggle.isOn == false)
            {
                this.child_toggle.isOn = true;
            }
        }

        /// <summary>
        /// 设置图片置灰、还原
        /// </summary>
        /// <param name="isActive"></param>
        private void SetCompenontState(bool isActive)
        {
            if (isActive)
            {
                this.child_Image.Recovery();
                this.reward.Recovery();
                this.textCom.text = $"<color=#ffc17f>{GameDocument.Instance.StrLib[this.keyNodeConfig.title]}</color>";
            }
            else
            {
                this.child_Image.SetUIGray();
                this.reward.SetUIGray();
                this.textCom.text = $"<color=#ababab>{GameDocument.Instance.StrLib[this.keyNodeConfig.title]}</color>";
            }
        }

        /// <summary>
        /// 检查keyNode的所有任务是否完成
        /// </summary>
        /// <param name="keyNodeId"></param>
        /// <returns></returns>
        private bool CheckMissionsComplete()
        {
            //List<PlotInfoMssion> missions = this.manager.GetKeyNodeMissionInfoByKeyNodeId(this.curKeyNodeID);
            //PlotInfoMssion mission = missions.FirstOrDefault(m => m.MissionStatus == MissionStatusEnum.MseUnFinished);//查找未完成的任务
            //if(mission == null)
            //{
            //    return true;//没有未完成的任务，即所有任务都已完成
            //}
            //else
            //{
            //    return false;
            //}
            return this.curKeyNodeID < this.manager.CurKeyNodeId;
        }


        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.MainLineManager;
            this.child_toggle.onValueChanged.Add(this.OnToggleValueChanged);
        }

        protected override void OnShow()
        {
            this.manager.OnChangeKeyNodeByArrow += this.OnSelectedKeyNodeChanged;
        }
        protected override void OnHide()
        {
            this.manager.OnChangeKeyNodeByArrow -= this.OnSelectedKeyNodeChanged;
        }
    }
}
