using Excel;
using GameClass;
using UnityEngine;

public class MistUnitHudItem_NewTitle : MistUnitHudItem
{
    private GameObject _newTitleGo;

    protected override void OnDispose()
    {
        if (_newTitleGo != null)
        {
            MistBattleEnvironment.UIEffectReleaser(_newTitleGo);
            _newTitleGo = null;
        }
    }

    public void SetTitle(int newTitleId)
    {
        var config = MistBattleEnvironment.ExcelGetter.GetExcelData<NewTitleSytemConfig>()["id"][newTitleId];
        _newTitleGo = MistBattleEnvironment.UIEffectGetter(config.bigprefab, _trans);
    }
}
