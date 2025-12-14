using FightLogic_Hotfix.Scripts.Data;
using System;
using System.Collections.Generic;

public class ReserveBulletData : LOEBaseData
{
    public enum SetType
    {
        Clear,
        Full,
        ChangeNum,
        SetNum,
        SetMaxNum,
        SetCurNum,
    }

    private int _maxNum;
    private int _curNum;

    public int MaxNum => _maxNum;
    public int CurNum => _curNum;

    public void SetData(List<float> data)
    {
        int count = data.Count;
        SetData((SetType)data[0], count > 1 ? (int)data[1] : 0, count > 2 ? (int)data[2] : 0);
    }

    public void SetData(SetType type, int value1, int value2)
    {
        switch (type)
        {
            case SetType.Clear:
                Clear();
                break;
            case SetType.Full:
                Full();
                break;
            case SetType.ChangeNum:
                ChangeNum(value1, value2);
                break;
            case SetType.SetNum:
                SetNum(value1, value2);
                break;
            case SetType.SetMaxNum:
                SetMaxNum(value1);
                break;
            case SetType.SetCurNum:
                SetCurNum(value1);
                break;
        }
        _caster.CastEvent(LogicObjectEvent.ReserveBulletNumChange);
    }

    private void Clear()
    {
        _curNum = 0;
    }

    private void Full()
    {
        _curNum = _maxNum;
    }

    private void ChangeNum(int changeMaxNum, int changeCurNum)
    {
        _maxNum += changeMaxNum;
        _curNum = Math.Min(_maxNum, _curNum + changeCurNum);
    }

    private void SetNum(int maxNum, int curNum)
    {
        _maxNum = maxNum;
        _curNum = Math.Min(_maxNum, curNum);
    }

    private void SetMaxNum(int maxNum)
    {
        _maxNum = maxNum;
        _curNum = Math.Min(_maxNum, _curNum);
    }

    private void SetCurNum(int curNum)
    {
        _curNum = Math.Min(_maxNum, curNum);
    }
}
