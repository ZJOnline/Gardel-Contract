using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using System;
using UnityEngine;

public class FightHudHpData : FightHudDataBase
{
    public int value { private set; get; }
    public bool isRestraint { private set; get; }
    protected override void OnInit(FIGHT_HUD_PLAYER_TYPE playerType, FIGHT_HUD_TYPE hudType, params object[] datas)
    {
        value = (int)datas[0];
        isRestraint = (bool)datas[1];
    }
}

public class FightHudHpItem : FightHudItem
{
    public FightHudHpItem(GameObject go, GameObject parent) : base(go, parent)
    {
    }

    protected override void SetText(FightHudDataBase data)
    {
        FightHudHpData hudData = data as FightHudHpData;
        int value = hudData.value;
        int absValue = Mathf.Abs(value);
        _sb.Length = 0;
        FightHud fightHudConfig = FightHudManager.Instance.GetFightHudConfig(hudData.playerType, hudData.hudType);

        if (!string.IsNullOrEmpty(fightHudConfig.word))
        {
            _sb.Append(FightHudManager.Instance.GetStringByPic(GetWordByLanguage(fightHudConfig)));
        }

        bool isRestraint = !string.IsNullOrEmpty(fightHudConfig.restraint) && hudData.isRestraint;
        if(isRestraint)
        {
            string sign = value >= 0 ? "+" : "-";
            _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.restraint + sign));

            int[] valueArr = DataValueToArray(absValue, out int length);
            for (var i = 0; i < length; i++)
            {
                _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.restraint + valueArr[i].ToString()));
            }

            int restraintValue = (int)((LogicConfigManager.Instance.FightFormulaFactor.racerestraint - 1) * absValue);
            if (restraintValue > 0)
            {
                _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.restraint + "("));
                _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.restraint + "-"));
                int[] restraintValueArr = DataValueToArray(restraintValue, out int restraintLength);
                for (var i = 0; i < restraintLength; i++)
                {
                    _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.restraint + restraintValueArr[i].ToString()));
                }
                _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.restraint + ")"));
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(fightHudConfig.sign))
            {
                string sign = value >= 0 ? "+" : "-";
                _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.sign + sign));
            }

            if (!string.IsNullOrEmpty(fightHudConfig.value))
            {
                int[] valueArr = DataValueToArray(Mathf.Abs(value), out int length);
                for (var i = 0; i < length; i++)
                {
                    _sb.Append(FightHudManager.Instance.GetStringByPic(fightHudConfig.value + valueArr[i].ToString()));
                }
            }
        }

        SetText(_sb.ToString());
    }


    private static int[] _result = new int[16];
    private int[] DataValueToArray(int value, out int length)
    {
        //int[] result = Enumerable.Range(1, value > 0 ? (int)Math.Log10((double)value) + 1 : (value == 0 ? 1 : (int)Math.Log10((double)-value) + 1))
        //    .Select(x => (int)((value % Math.Pow(10.0, (double)x) - value % Math.Pow(10.0, (double)x - 1)) / Math.Pow(10.0, (double)(x - 1))))
        //    .Reverse().ToArray();
        int count = (int)Math.Log10(value);
        length = count + 1;
        int powValue = 0;
        int leftValue = value;
        for (int i = count; i >= 0; i--)
        {
            powValue = (int)Math.Pow(10, i);
            _result[count - i] = leftValue / powValue;
            leftValue = leftValue % powValue;
        }
        return _result;
    }
}
