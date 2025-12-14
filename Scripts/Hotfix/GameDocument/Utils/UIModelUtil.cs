using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class UIModelUtil
{
    private Dictionary<RawImage, int> _dataDic = new Dictionary<RawImage, int>();
    private Dictionary<RawImage, Material> _matDic = new Dictionary<RawImage, Material>();
    private Dictionary<RawImage, SpineShower> _showerDic = new Dictionary<RawImage, SpineShower>();
    private Dictionary<RawImage, UnitUIModel> _modelDic = new Dictionary<RawImage, UnitUIModel>();
    private Dictionary<RawImage, string> _animationDic = new Dictionary<RawImage, string>();

    private static UIModelUtil _instance;

    public static UIModelUtil Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new UIModelUtil();
            }
            return _instance;
        }
    }
    public UIModelUtil()
    {
        SpineShower.OnAwakeAction = OnSpineShowerAwake;
        SpineShower.OnEnableAction = OnSpineShowerEnable;
        SpineShower.OnDisableAction = OnSpineShowerDisable;
        SpineShower.OnDestroyAction = OnSpineShowerDestroy;
    }

    public void ShowUIModel(RawImage rawImage, int spineId)
    {
        _dataDic[rawImage] = spineId;
        //添加SpineShower
        AddSpineShower(rawImage);
        if (rawImage.gameObject.activeInHierarchy && _showerDic[rawImage].isActiveAndEnabled)
        {
            AddUIModel(rawImage);
        }
    }

    public void SetUIModelAnimation(RawImage rawImage, string animationName)
    {
        if (_modelDic.TryGetValue(rawImage, out UnitUIModel unitUIModel))
        {
            unitUIModel.SetAnimation(animationName);
        }
        _animationDic[rawImage] = animationName;
    }

    public void UseSkill(RawImage rawImage)
    {
        //if (_modelDic.TryGetValue(rawImage, out UnitUIModel unitUIModel))
        //{
        //    if (unitUIModel.LogicUIModel != null)
        //    {
        //        EffectManager.Instance.DisposeAllEffect();

        //        int petId = unitUIModel.LogicUIModel.PetId;
        //        var petConfig = PetConfigUtil.GetPetConfig(petId);
        //        var skillList = petConfig.uiskills;
        //        int skillCount = skillList.Count;
        //        if (skillCount <= 0)
        //        {
        //            unitUIModel.SetAnimation(AnimationName.Action);
        //        }
        //        else if (skillCount == 0)
        //        {
        //            unitUIModel.LogicUIModel.UseSkill(skillList[0]);
        //        }
        //        else
        //        {
        //            var index = Random.Range(0, skillCount);
        //            var skillId = skillList[index];
        //            unitUIModel.LogicUIModel.UseSkill(skillList[index]);
        //        }
        //    }
        //}
    }

    private void AddSpineShower(RawImage rawImage)
    {
        if (!_showerDic.ContainsKey(rawImage))
        {
            //ActionHelper.AddListener(rawImage, UnityEngine.EventSystems.EventTriggerType.PointerClick, OnClick);
            SpineShower spineShower = rawImage.gameObject.AddComponent<SpineShower>();
            _showerDic[rawImage] = spineShower;
        }
    }

    private void OnClick(BaseEventData obj)
    {
        RawImage rawImage = (obj as PointerEventData).pointerPress.GetComponent<RawImage>();
        if (_modelDic.TryGetValue(rawImage, out UnitUIModel unitUIModel))
        {
            unitUIModel.SetAnimation(AnimationName.Action);
        }
    }

    private void AddUIModel(RawImage rawImage)
    {
        int spineId = _dataDic[rawImage];
        SpineShower spineShower = _showerDic[rawImage];
        //添加宠物
        if (_modelDic.TryGetValue(rawImage, out UnitUIModel unitUIModel))
        {
            if (unitUIModel.LogicUIModel == null || unitUIModel.LogicUIModel.SpineId != spineId)
            {
                RemoveUIModel(rawImage);
            }
            else
            {
                return;
            }
        }
        
        unitUIModel = NonBattleObjectManager.Instance.CreateUIModel(spineId);
        _modelDic.Add(rawImage, unitUIModel);
        if (_animationDic.TryGetValue(rawImage, out string animationName))
        {
            unitUIModel.SetAnimation(animationName);
        }

        PetSpineConfig spineConfig = PetConfigUtil.GetSpineConfig(spineId);
        Vector2 offset = spineConfig.uioffset.Count < 2 ? Vector2.zero : new Vector2(spineConfig.uioffset[0], spineConfig.uioffset[1]);
        spineShower.SetSpine(unitUIModel.GameObject, offset);
    }

    public void RemoveUIModel(RawImage rawImage)
    {
        if (_modelDic.TryGetValue(rawImage, out UnitUIModel unitUIModel))
        {
            NonBattleObjectManager.Instance.DisposeUIModel(unitUIModel);
            _modelDic.Remove(rawImage);
        }
    }

    private void OnSpineShowerAwake(RawImage rawImage, SpineShower spineShower)
    {
        Shader shader = ShaderManager.Instance.Find("Custom/UI/RenderTexture");
        Material mat = new Material(shader);
        rawImage.material = mat;
        var stageTemplate = ResourcesHelper.LoadSingleAsset("SpineStage", AssetType.Misc) as GameObject;
        spineShower.SpineStageTemplate = stageTemplate;
        _matDic.Add(rawImage, mat);
        _showerDic[rawImage] = spineShower;
    }

    private void OnSpineShowerDestroy(RawImage rawImage)
    {
        RemoveUIModel(rawImage);
        if (_showerDic.TryGetValue(rawImage, out SpineShower spineShower))
        {
            if (_matDic.TryGetValue(rawImage, out Material mat))
            {
                _matDic.Remove(rawImage);
                Object.Destroy(mat);
            }
            _dataDic.Remove(rawImage);
            _showerDic.Remove(rawImage);
            _animationDic.Remove(rawImage);
        }
    }

    private void OnSpineShowerEnable(RawImage rawImage)
    {
        AddUIModel(rawImage);
    }

    private void OnSpineShowerDisable(RawImage rawImage)
    {
        RemoveUIModel(rawImage);
    }
}


public static class UIModelUtilExtension
{
    public static void ShowUIModel(this RawImage rawImage, int petId, int evolutionLvl = 0)
    {
        int spineId = PetConfigUtil.GetSpineId(petId, evolutionLvl);
        UIModelUtil.Instance.ShowUIModel(rawImage, spineId);
    }

    public static void RemoveUIModel(this RawImage rawImage)
    {
        UIModelUtil.Instance.RemoveUIModel(rawImage);
    }
    public static void SetUIModelAnimation(this RawImage rawImage, string animationName)
    {
        UIModelUtil.Instance.SetUIModelAnimation(rawImage, animationName);
    }

    public static void UIModelUseSkill(this RawImage rawImage)
    {
        UIModelUtil.Instance.UseSkill(rawImage);
    }
}