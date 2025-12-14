using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using UnityEngine;

public class MistUnitAutoSayWord
{
    private int _wordCfgId;
    private MistUnitWord _wordConfig;
    private MistUnit _host;

    private int _sayWordIndex;
    private float _sayWordTick;

    public void SetData(MistUnit host, int wordCfgId)
    {
        if (wordCfgId == 0)
        {
            Dispose();
            return;
        }

        _host = host;
        if (_wordCfgId != wordCfgId)
        {
            _wordCfgId = wordCfgId;
            _sayWordIndex = 0;
            _sayWordTick = 0.05f;
            _wordConfig = LogicConfigManager.Instance.ExcelLoader.GetExcelData<MistUnitWord>()["id"][wordCfgId];
        }
    }

    public void Dispose()
    {
        _host = null;
        _wordCfgId = 0;
        _wordConfig = null;
        _sayWordTick = 0;
        _sayWordIndex = 0;
    }

    public void Update()
    {
        if (_wordConfig != null)
        {
            if (_sayWordTick <= 0)
            {
                _sayWordTick = _wordConfig.interval;
                int strResId = _wordConfig.words[_sayWordIndex];
                if (_sayWordIndex >= _wordConfig.words.Count - 1)
                {
                    _sayWordIndex = 0;
                }
                else
                {
                    _sayWordIndex++;
                }
                _host.ShowText(strResId, _wordConfig.duration);
            }
            else if (_host.CanLocalPlayerSeeHud)
            {
                _sayWordTick -= Time.deltaTime;
            }
        }
    }
}
