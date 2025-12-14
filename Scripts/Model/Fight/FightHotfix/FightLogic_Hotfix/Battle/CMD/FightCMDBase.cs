using ETModel;
using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Data;
using Google.Protobuf;
using IMessage = Google.Protobuf.IMessage;
public abstract class FightCMDBase<T> : IFightCMD where T : class, IMessage
{
    protected CampEnum _camp;
    protected BattleFrameTypeEnum _frameType;
    protected T _frameParam;

    protected abstract void OnSetParam(params object[] data);
    protected abstract void OnSetParam(ByteString byteString);
    protected abstract void OnExcute(BattleLogic battleLogic);
    public abstract bool CanExcute(BattleLogic battleLogic);

    public void SetParam(CampEnum camp, params object[] data)
    {
        _camp = camp;
        _frameParam = (T)MessagePool.Instance.Fetch(typeof(T));
        OnSetParam(data);
    }

    public void SetParam(BattleOperation operation)
    {
        _camp = (CampEnum)operation.Camp;
        OnSetParam(operation.FramParam);
    }

    public BattleOperation ToOperation()
    {
        BattleOperation operation = MessagePool.Instance.Fetch<BattleOperation>();
        operation.Camp = (int)_camp;
        operation.FramType = _frameType;
        if (_frameParam == null)
        {
            _frameParam = (T)MessagePool.Instance.Fetch(typeof(T));
        }
        operation.FramParam = _frameParam.ToByteString();
        return operation;
    }

    public void Excuete(BattleLogic battleLogic, bool isReady)
    {
        if (CanExcute(battleLogic))
        {
            OnExcute(battleLogic);
        }
    }

    public virtual bool CheckExternalInput(BattleLogic battleLogic)
    {
        return battleLogic.CanManual(_camp);
    }

    public void Dispose()
    {
        if (_frameParam != null)
        {
            MessagePool.Instance.Recycle(_frameParam);
            _frameParam = null;
        }
    }

    public void SetFrameType(BattleFrameTypeEnum type)
    {
        _frameType = type;
    }

    BattleFrameTypeEnum IFightCMD.FrameType => _frameType;

    public CampEnum Camp => _camp;
}
