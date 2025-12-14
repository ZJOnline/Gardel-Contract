using FightLogic_Hotfix.Scripts.Data;
using UnityEngine;

public class FightHudAttributeData : FightHudDataBase
{
    public int attributeId { private set; get; }
    protected override void OnInit(FIGHT_HUD_PLAYER_TYPE playerType, FIGHT_HUD_TYPE hudType, params object[] datas)
    {
        if (datas.Length > 0)
        {
            attributeId = (int)datas[0];
        }
        else
        {
            attributeId = -1;
        }
    }
}

public class FightHudAttributeItem : FightHudItem
{
    public FightHudAttributeItem(GameObject go, GameObject parent) : base(go, parent)
    {
    }

    protected override void SetText(FightHudDataBase data)
    {
        FightHudAttributeData hudAttrData = data as FightHudAttributeData;
        _sb.Length = 0;
        if (hudAttrData.attributeId > 0)
        {
            _sb.Append(FightHudManager.Instance.GetStringByPic(GetWordByLanguage(_fightHudConfig) + hudAttrData.attributeId));
        }
        else
        {
            _sb.Append(FightHudManager.Instance.GetStringByPic(GetWordByLanguage(_fightHudConfig)));
        }

        if (!string.IsNullOrEmpty(_fightHudConfig.sign))
        {
            _sb.Append(FightHudManager.Instance.GetStringByPic(_fightHudConfig.sign));
        }

        SetText(_sb.ToString());
    }

    //protected override async void Tween()
    //{
    //    _tween = _rectTrans.DOScale(1, TweenScaleDuration);
    //    await (TweenScaleDuration + 0.5f);
    //    _tween = _text.DOFade(0, TweenAlphaDuration);
    //    _tween.OnCompleteEx(() =>
    //    {
    //        FightHudManager.Instance.Reclaim(this);
    //    });
    //}
}
