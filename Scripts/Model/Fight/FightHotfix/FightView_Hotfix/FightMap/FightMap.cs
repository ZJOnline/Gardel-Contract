using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Hotfix.Scripts.Data;
using UnityEngine;
using Object = UnityEngine.Object;

public class FightMap
{
    private BattleLogic _battleLogic;
    private string _assetPath;

    private bool _isDispose;
    private bool _isClickDown;

    private GameObject _mapGo;
    private FightMapMono _fightMapMono;

    private BattlelLine _battleLine;
    private BattleRegion _battleRegion;

    public async void Init(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
        _isDispose = false;
        _assetPath = "FightMap_" + battleLogic.FightMakeConfig.mapid;
        //PlayBgm();
        var prefab = await ResourcesHelper.LoadSingleAssetAsync(_assetPath, AssetType.FightMap);
        if (_isDispose)
        {
            Unload();
        }
        else
        {
            Load(prefab);
        }

    }

    public void Dispose()
    {
        _isDispose = true;
        PauseBgm();
        Unload();
    }

    private void PlayBgm()
    {
        EventManager.Dispatch(EventId.PlayBgm, _battleLogic.MapConfig.audioid);
    }

    private void PauseBgm()
    {
        EventManager.Dispatch(EventId.PauseBgm);
    }

    private void Load(UnityEngine.Object prefab)
    {
        _mapGo = GameObject.Instantiate(prefab) as GameObject;
        Object.DontDestroyOnLoad(_mapGo);
        _fightMapMono = _mapGo.GetComponent<FightMapMono>();
        _fightMapMono.backLayer.Init(FightViewer.FightCamera.CameraTrans, _fightMapMono.battleLayerSpeed, _fightMapMono.backLayerSpeed);
        _fightMapMono.frontLayer.Init(FightViewer.FightCamera.CameraTrans, _fightMapMono.battleLayerSpeed, _fightMapMono.frontLayerSpeed);

        FightViewer.FightCamera.EnterBattle(_battleLogic, _fightMapMono);
        _battleLine = new BattlelLine(_battleLogic);
    }

    private void Unload()
    {
        FightViewer.FightCamera.ExitBattle();
        if (_mapGo != null)
        {
            Object.Destroy(_mapGo);
            _mapGo = null;
            _fightMapMono = null;
        }
        if (!string.IsNullOrEmpty(_assetPath))
        {
            ResourcesHelper.UnloadBundle(_assetPath, AssetType.FightMap);
            _assetPath = null;
        }

        if(_battleLine != null)
        {
            _battleLine.Dispose();
            _battleLine = null;
        }

        if(_battleRegion != null)
        {
            _battleRegion.Dispose();
            _battleRegion = null;
        }
    }

    public void OnUpdate(float deltaTime)
    {
        if (_fightMapMono == null)
        {
            return;
        }
        _battleLine?.Update(deltaTime);
    }

    public void SetBattleLineTempShow(bool isShow)
    {
        _battleLine?.SetBattleLineTempShow(isShow);
    }

    public void ShowBattleRegion(float relativeX, float width, Color color)
    {
        if(_battleRegion == null)
        {
            _battleRegion = new BattleRegion(_battleLogic);
        }
        _battleRegion.Show(relativeX, width, color);
    }

    public void HideBattleRegion()
    {
        _battleRegion?.Hide();
    }
}
