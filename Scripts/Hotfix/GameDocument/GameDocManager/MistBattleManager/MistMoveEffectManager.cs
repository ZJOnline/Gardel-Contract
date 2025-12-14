using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using ETModel;
using System;
using Excel;
using ExcelModelBase;
using UnityEngine;
using System.Linq;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 迷雾森林玩家移动拖尾特效
    /// </summary>
    public class MistMoveEffectManager : GameDocManagerBase
    {
        /// <summary> 拖尾配置表 </summary>
        public MultiKeyDictionary<MistMoveEffectConfig> effectConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<MistMoveEffectConfig>();
        /// <summary> 迷雾森林buff配置表 </summary>
        public MultiKeyDictionary<MistBuffConfig> buffConfigs => GameDocument.Instance.ExcelLoader.GetExcelData<MistBuffConfig>();

        #region 对外属性
        public bool ShowAll { get; private set; }
        /// <summary> 当前装备的拖尾 </summary>
        public int CurMoveEffectId { get; private set; }
        /// <summary> 协议的对象 </summary>
        public RepeatedField<MistMoveEffectInfo> MoveEffectInfos { get; private set; }
        #endregion

        #region 事件
        public Action OnReceiveInfo;
        public Action<int> OnChooseEffectSucc;//参数为拖尾特效id
        #endregion

        #region 协议相关
        /// <summary>
        /// 获取拖尾信息，当前装备的拖尾特效和过期时间
        /// </summary>
        public void RequestMoveEffectInfo()
        {
            MessageSendHelper.CsShowmoveeffectinfo(new CS_ShowMoveEffectInfo());
        }

        /// <summary>
        /// 接收拖尾信息协议
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_ShowMoveEffectInfo)]
        private void ReceiveMoveEffectInfo(SC_ShowMoveEffectInfo response)
        {
            this.ShowAll = response.ShowAll;
            this.CurMoveEffectId = response.CurMoveEffectId;
            this.MoveEffectInfos = response.MoveEffectInfo;
            this.OnReceiveInfo?.Invoke();
        }

        /// <summary>
        /// 选择拖尾特效，可能为激活或卸下
        /// </summary>
        /// <param name="effectId"></param>
        /// <returns></returns>
        public async ETTask RequestChooseMoveEffect(int effectId)
        {
            var response = await MessageSendHelper.CsChoosecurmoveeffect(new CS_ChooseCurMoveEffect() { ChosenEffectId = effectId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                this.CurMoveEffectId = effectId;

                this.OnChooseEffectSucc?.Invoke(effectId);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        #endregion

        #region 查询相关

        /// <summary>
        /// 根据id在拖尾配置表中查找对象
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MistMoveEffectConfig GetEffectById(int id)
        {
            var result = this.effectConfigs["id"][id];
            if (result == null)
            {
                Debug.LogError($"查找的拖尾特效在配置表中不存在，id {id}");
            }
            return result;
        }

        /// <summary>
        /// 根据id查找迷雾森林buff配置表对象
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MistBuffConfig GetBuffById(int id)
        {
            var result = this.buffConfigs["id"][id];
            if (result == null)
            {
                Debug.LogError($"查找的buff在配置表中不存在，id {id}");
            }
            return result;
        }

        /// <summary>
        /// 根据id查找协议对象，当返回为空时说明玩家未拥有
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MistMoveEffectInfo GetInfoById(int id)
        {
            if (this.MoveEffectInfos == null || this.MoveEffectInfos.Count <= 0)
                return null;
            return this.MoveEffectInfos.FirstOrDefault(info => info.MoveEffectId == id);

        }

        #endregion



        public override void Reset()
        {
            this.ShowAll = false;
            this.CurMoveEffectId = -1;
            this.MoveEffectInfos = null;
        }
    }

}
