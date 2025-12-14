using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using UnityEngine;

public class BattleRegion
{
    private BattleLogic _battleLogic;
    private Transform _trans;
    private SpriteRenderer _sp;

    private const string PREFAB_NAME = "BattleRegion";
    public BattleRegion(BattleLogic battleLogic)
    {
        _battleLogic = battleLogic;
    }

    private void Init()
    {
        if (_trans == null)
        {
            var prefab = ResourcesHelper.LoadSingleAsset(PREFAB_NAME, AssetType.Misc) as GameObject;
            _trans = GameObject.Instantiate(prefab).transform;
            _sp = _trans.GetComponent<SpriteRenderer>();
            GameObject.DontDestroyOnLoad(_trans);
        }
    }

    public void Dispose()
    {
        if (_trans != null)
        {
            UnityEngine.Object.Destroy(_trans.gameObject);
            _trans = null;
            _sp = null;
            ResourcesHelper.UnloadBundle(PREFAB_NAME, AssetType.Misc);
        }
        _battleLogic = null;
    }

    public void Show(float relativeX, float width, Color color)
    {
        Init();
        _trans.gameObject.SetActive(true);
        float height = (float)(_battleLogic.PathContext.EndPosZ - _battleLogic.PathContext.StartPosZ) / FightMapSetting.XZ_RATIO;
        float x = (float)_battleLogic.SelfBattleLineX2 + relativeX;
        float y = (float)_battleLogic.PathContext.MiddlePosZ / FightMapSetting.XZ_RATIO;
        _trans.localPosition = new Vector3(x, y);
        _sp.size = new Vector2(width, height);
        _sp.color = color;
    }

    public void Hide()
    {
        _trans?.gameObject.SetActive(false);
    }
}
