using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System;
using System.Collections.Generic;

namespace GameClass
{
    public class MistDynamicBtnSystem : MistSystemBase
    {
        public bool IsShowBtn => _dataList.Count > 0;
        public MistDynamicBtnData CurBtnData => _dataList[0];

        private List<MistDynamicBtnData> _dataList;
        public MistDynamicBtnSystem(MistBattleEnvironment env) : base(env)
        {
            _dataList = new List<MistDynamicBtnData>();
            EventManager.Regist(EventId.OnMistShowDynamicBtn, OnMistShowDynamicBtn);
        }

        public override void Reactive()
        {
            _dataList.Clear();
        }

        protected override void OnDispose()
        {
            _dataList.Clear();
            _dataList = null;
            EventManager.UnRegist(EventId.OnMistShowDynamicBtn, OnMistShowDynamicBtn);
        }

        private void OnMistShowDynamicBtn(object[] paramList)
        {
            bool isShow = (bool)paramList[0];
            MistDynamicBtnData data = new MistDynamicBtnData()
            {
                type = (MistDynamicBtnType)paramList[1],
                subType = (int)paramList[2],
                data = paramList[3],
            };

            if (isShow)
            {
                if (!_dataList.Contains(data))
                {
                    _dataList.Insert(0, data);
                    EventManager.Dispatch(EventId.OnMistDynamicBtnChange);
                }
            }
            else
            {
                if (_dataList.Remove(data))
                {
                    EventManager.Dispatch(EventId.OnMistDynamicBtnChange);
                }
            }
        }

        public static MistDynamicBtn GetConfig(MistDynamicBtnType type, int subType)
        {
            int key = (int)type * 1000 + subType;
            return LogicConfigManager.Instance.GetExcelData<MistDynamicBtn>()["id"][key];
        }

        public static bool CanTriggerDynamicBtn(MistDynamicBtnType type, int subType)
        {
            return GetConfig(type, subType) != null;
        }
    }

    public struct MistDynamicBtnData : IEquatable<MistDynamicBtnData>
    {
        public MistDynamicBtnType type;
        public int subType;
        public object data;

        public static bool operator ==(MistDynamicBtnData left, MistDynamicBtnData right)
        {
            return left.type == right.type && left.subType == right.subType && left.data == right.data;
        }

        public static bool operator !=(MistDynamicBtnData left, MistDynamicBtnData right)
        {
            return !(left == right);
        }

        public bool Equals(MistDynamicBtnData other)
        {
            return this == other;
        }

        public override bool Equals(object obj)
        {
            if (obj is MistDynamicBtnData data)
            {
                return Equals(data);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }

    public enum MistDynamicBtnType
    {
        None,
        Cell,
        Unit,
        ClientUnit,
    }
}
