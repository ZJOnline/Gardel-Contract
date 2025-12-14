using ETHotfix;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using UnityEngine;
using UnityEngine.UI;

public class HudItemHp : BaseHudItem
{
    private Image _bgImg;
    private Image _curHpImg;
    private Image _curMaxHpImg;
    private Image _initMaxHpImg;
    private Image _curHpCachImg;
    private GameObject _qualityGo;
    private Image _qualityIconImg;
    private GameObject _qualityHighBg;
    private GameObject _coreQualityGo;
    private Image _coreQualityIconImg;


    private float _initWidth;
    private float _initHeight;

    private float _curHp;
    private float _curMaxHp;
    private float _initMaxHp;
    private float _cachCurHp;
    private bool _isTween;
    private float _tweenSpeed;
    protected override void OnInit()
    {
        _bgImg = _rectTransform.Find("Bg").GetComponent<Image>();
        _curHpImg = _rectTransform.Find("CurHp").GetComponent<Image>();
        _curMaxHpImg = _rectTransform.Find("CurMaxHp").GetComponent<Image>();
        _initMaxHpImg = _rectTransform.Find("InitMaxHp").GetComponent<Image>();
        _curHpCachImg = _rectTransform.Find("CachCurHp").GetComponent<Image>();
        _qualityGo = _rectTransform.Find("Quality").gameObject;
        _qualityIconImg = _rectTransform.Find("Quality/QualityIcon").GetComponent<Image>();
        _qualityHighBg = _rectTransform.Find("Quality/QualityHignBg").gameObject;
        _coreQualityGo = _rectTransform.Find("Quality_Core").gameObject;
        _coreQualityIconImg = _rectTransform.Find("Quality_Core/QualityIcon_Core").GetComponent<Image>();

        _initWidth = _initMaxHpImg.rectTransform.sizeDelta.x;
        _initHeight = _initMaxHpImg.rectTransform.sizeDelta.y;
        SetBg();
        SetHpImg();
        SetQuality();
    }

    protected override void OnDispose()
    {
        _curHpImg = null;
        _curMaxHpImg = null;
        _initMaxHpImg = null;
        _curHpCachImg = null;
        _isTween = false;
    }

    private void SetBg()
    {
        if (IsCorePet)
        {
            FightViewer.SetSprite(_bgImg, "zhandou_xuetiao_di4");
            _bgImg.rectTransform.sizeDelta = new Vector2(137, 26);
        }
        else
        {
            FightViewer.SetSprite(_bgImg, "zhandou_xuetiao_di");
            _bgImg.rectTransform.sizeDelta = new Vector2(123, 17);
        }
    }

    private void SetHpImg()
    {
        CampEnum camp = _ctrl.UnitLive.Camp;
        if (camp == _ctrl.UnitLive.LogicLiveObject.BattleLogic.SelfCamp)
        {
            if (_ctrl.UnitLive.UnitType == UnitType.Basement)
            {
                FightViewer.SetSprite(_curHpImg, "zhandou_xuetiao_jidixuetiao");
                FightViewer.SetSprite(_curHpCachImg, "zhandou_xuetiao_jidicanxue");
            }
            else
            {
                FightViewer.SetSprite(_curHpImg, "zhandou_xuetiao_wofangxuetiao");
                FightViewer.SetSprite(_curHpCachImg, "zhandou_xuetiao_wofangcanxue");
            }
        }
        else
        {
            if (IsBoss)
            {
                FightViewer.SetSprite(_curHpImg, "zhandou_xuetiao_bossxuetiao");
            }
            else
            {
                FightViewer.SetSprite(_curHpImg, "zhandou_xuetiao_difangxuetiao");
            }
            FightViewer.SetSprite(_curHpCachImg, "zhandou_xuetiao_wofangcanxue");
        }
    }

    private void SetQuality()
    {
        if (_ctrl.UnitLive.UnitType == UnitType.Basement)
        {
            _qualityGo.SetActive(false);
            _coreQualityGo.SetActive(false);
        }
        else
        {
            if (IsCorePet)
            {
                _qualityGo.SetActive(false);
                _coreQualityGo.SetActive(true);
                RarityConfig rarityConfig = GetRarityConfig(_ctrl.UnitLive.LogicLiveObject.Rarity);
                FightViewer.SetSprite(_coreQualityIconImg, rarityConfig.fighticon);
            }
            else
            {
                _qualityGo.SetActive(true);
                _coreQualityGo.SetActive(false);
                RarityConfig rarityConfig = GetRarityConfig(_ctrl.UnitLive.LogicLiveObject.Rarity);
                FightViewer.SetSprite(_qualityIconImg, rarityConfig.fighticon);
                _qualityHighBg.SetActive(rarityConfig.ishigh);
            }
        }
    }

    public void Refresh()
    {
        _curHp = (float)_ctrl.UnitLive.LogicLiveObject.CurHp;
        _curMaxHp = (float)_ctrl.UnitLive.LogicLiveObject.AvaiableMaxHp;
        _initMaxHp = (float)_ctrl.UnitLive.LogicLiveObject.MaxHp;
        _cachCurHp = Mathf.Min(_cachCurHp, _curMaxHp);
        SetFillValue(_curHpImg, _curHp);
        SetFillValue(_curMaxHpImg, _curMaxHp);

        if (_curHp >= _cachCurHp)
        {
            SetCachCurHp(_curHp);
        }
        else
        {
            _isTween = true;
            _tweenSpeed = (_cachCurHp - _curHp);
        }
    }

    private void SetCachCurHp(float cachValue)
    {
        _cachCurHp = cachValue;
        SetFillValue(_curHpCachImg, _cachCurHp);
    }

    private void SetFillValue(Image image, float value)
    {
        float deltaX = _initWidth * value / (Mathf.Max(_initMaxHp, _curMaxHp));
        image.rectTransform.sizeDelta = new Vector2(deltaX, _initHeight);
    }

    public override float GetHeight()
    {
        return 20f;
    }

    public override void Update(float deltaTime)
    {
        base.Update(deltaTime);
        if (_isTween)
        {
            var newCachCurHp = _cachCurHp - _tweenSpeed * deltaTime;
            if (newCachCurHp <= _curHp)
            {
                SetCachCurHp(_curHp);
                _isTween = false;
            }
            else
            {
                SetCachCurHp(newCachCurHp);
            }
        }
    }

    private RarityConfig GetRarityConfig(int rarity)
    {
        var configs = LogicConfigManager.Instance.RarityConfig_key;
        RarityConfig config = configs[rarity];
        if (config == null)
        {
            config = configs[1];
        }
        return config;
    }

    private bool IsBoss => _ctrl.UnitLive.LogicLiveObject is LogicPet logicPet && logicPet.IsBoss;
    private bool IsCorePet => _ctrl.UnitLive.LogicLiveObject is LogicPet logicPet && logicPet.PetConfig.petcore == LogicConfigManager.Instance.GameConfig.bestpetcoretype;
}
