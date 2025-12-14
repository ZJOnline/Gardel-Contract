using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using UnityEngine;

public class BattlelLine
{
    private BattleLogic _battleLogic;

    private GameObject _dragDropAreaGo;
    private Transform _dragDropAreaTrans;
    private const float DRAG_AREA_WIDTH = 6;
    private const float DRAG_AREA_SPEED = 8;
    private bool _isUpdateBattleLine;

    private bool _isShowBattleLineByDrag;
    private bool _isShowBattleLineTemp;
    private bool _isShowBattleLineAlways;

    private const string PREFAB_NAME = "BattleDragDropArea";
    public BattlelLine(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
        _isShowBattleLineAlways = LogicConfigManager.Instance.GameConfig.isalwaysshowbattleline;
        Load();
        UpdateDragAreaVisible();
        AddListeners();
    }

    public void Dispose()
    {
        _battleLogic = null;
        if (_dragDropAreaGo != null)
        {
            UnityEngine.Object.Destroy(_dragDropAreaGo);
            _dragDropAreaGo = null;
            _dragDropAreaTrans = null;
            ResourcesHelper.UnloadBundle(PREFAB_NAME, AssetType.Misc);
        }
        RemoveListeners();
    }

    private void Load()
    {
        var prefab = ResourcesHelper.LoadSingleAsset(PREFAB_NAME, AssetType.Misc) as GameObject;
        _dragDropAreaGo = GameObject.Instantiate(prefab);
        _dragDropAreaTrans = _dragDropAreaGo.transform;
        if (_battleLogic.SelfCamp == CampEnum.Blue)
        {
            _dragDropAreaTrans.localScale = Vector3.one;
        }
        else
        {
            _dragDropAreaTrans.localScale = new Vector3(-1, 1, 1);
        }
        SpriteRenderer greenRender = _dragDropAreaTrans.Find("Green").GetComponent<SpriteRenderer>();
        SpriteRenderer redRender = _dragDropAreaTrans.Find("Red").GetComponent<SpriteRenderer>();
        greenRender.sortingOrder = DepthConst.AREA_RANGE_VISUAL;
        redRender.sortingOrder = DepthConst.AREA_RANGE_VISUAL;
        float HalfWidth = DRAG_AREA_WIDTH / 2;
        float mapMiddleY = (float)_battleLogic.PathContext.MiddlePosZ / FightMapSetting.XZ_RATIO;
        float mapHeight = (float)(_battleLogic.PathContext.EndPosZ - _battleLogic.PathContext.StartPosZ) / FightMapSetting.XZ_RATIO;
        greenRender.transform.localPosition = new Vector3(-HalfWidth, mapMiddleY, 0);
        redRender.transform.localPosition = new Vector3(HalfWidth, mapMiddleY, 0);
        greenRender.size = new Vector2(6, mapHeight);
        redRender.size = new Vector2(6, mapHeight);

        UnityEngine.Object.DontDestroyOnLoad(_dragDropAreaGo);
    }

    private void AddListeners()
    {
        EventManager.Regist(ETModel.EventId.FightBeginDragCard, OnBeginDragPet);
        EventManager.Regist(ETModel.EventId.FightEndDragCard, OnEndDragPet);
        EventManager.Regist(ETModel.EventId.FightCancelDragCard, OnEndDragPet);
        EventManager.Regist(ETModel.EventId.UpdateBattleLinePos, OnUpdateBattleLinePos);
    }

    private void RemoveListeners()
    {
        EventManager.UnRegist(ETModel.EventId.FightBeginDragCard, OnBeginDragPet);
        EventManager.UnRegist(ETModel.EventId.FightEndDragCard, OnEndDragPet);
        EventManager.UnRegist(ETModel.EventId.FightCancelDragCard, OnEndDragPet);
        EventManager.UnRegist(ETModel.EventId.UpdateBattleLinePos, OnUpdateBattleLinePos);
    }

    public void Update(float deltaTime)
    {
        if (!_isUpdateBattleLine)
            return;
        if (_dragDropAreaGo.activeSelf)
        {
            float distance = (float)_battleLogic.SelfBattleLineX2 - _dragDropAreaTrans.position.x;
            if (distance == 0)
            {
                _isUpdateBattleLine = false;
                return;
            }
            float moveStep = DRAG_AREA_SPEED * deltaTime;
            if (Mathf.Abs(distance) <= moveStep)
            {
                _dragDropAreaTrans.position = new Vector3((float)_battleLogic.SelfBattleLineX2, 0, 0);
                _isUpdateBattleLine = false;
            }
            else
            {
                var offset = (float)_battleLogic.SelfBattleLineX2 >= _dragDropAreaTrans.position.x ? moveStep : -moveStep;
                _dragDropAreaTrans.position = new Vector3(_dragDropAreaTrans.position.x + offset, 0);
            }
        }
        else
        {
            _isUpdateBattleLine = false;
        }
    }

    private void OnUpdateBattleLinePos()
    {
        _isUpdateBattleLine = true;
    }

    private void UpdateDragAreaVisible()
    {
        bool isShow = _isShowBattleLineAlways || _isShowBattleLineByDrag || _isShowBattleLineTemp;
        if (isShow)
        {
            _dragDropAreaTrans.position = new Vector3((float)_battleLogic.SelfBattleLineX2, 0, 0);
            _dragDropAreaGo.SetActive(true);
        }
        else
        {
            _dragDropAreaGo.SetActive(false);
        }
    }

    private void OnBeginDragPet(object data)
    {
        _isShowBattleLineByDrag = true;
        UpdateDragAreaVisible();
    }

    private void OnEndDragPet(object data)
    {
        _isShowBattleLineByDrag = false;
        UpdateDragAreaVisible();
    }

    public void SetBattleLineTempShow(bool isShow)
    {
        _isShowBattleLineTemp = isShow;
        UpdateDragAreaVisible();
    }
}
