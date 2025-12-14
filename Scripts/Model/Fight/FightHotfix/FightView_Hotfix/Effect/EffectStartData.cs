using UnityEngine;

public class EffectStartData
{
    /// <summary>
    /// 特效ID
    /// </summary>
    public string effectName;
    /// <summary>
    /// 特效释放者gid
    /// </summary>
    public long casterGid;
    /// <summary>
    /// 特效持有者gid
    /// </summary>
    public long hostGid;
    /// <summary>
    /// 播放时间
    /// </summary>
    public float playTime;
    /// <summary>
    /// 模型特效挂载点
    /// </summary>
    public int modelEffectPointIndex = -999;
    /// <summary>
    /// 特效跟随点
    /// </summary>
    public Transform followPoint;
    /// <summary>
    /// 绑定目标的Rotation
    /// </summary>
    public bool isFollowRotation;
    /// <summary>
    /// 是否更新位置
    /// </summary>
    public bool isFollowPosition = true;
    /// <summary>
    /// 初始位置
    /// </summary>
    public Vector3? initPosition;
    /// <summary>
    /// 初始旋转角度
    /// </summary>
    public Vector3? initEulerAngles;
    /// <summary>
    /// 是否跟随持有者显示隐藏
    /// </summary>
    public bool isFollowVisible = true;
    /// <summary>
    /// 时间缩放
    /// </summary>
    public float timeScale;
    /// <summary>
    /// 是否忽略播放时间域
    /// </summary>
    public EffectTimeSpaceType timeSpaceType;
}

public enum EffectTimeSpaceType
{
    FollowHost,
    FollowCaster,
    Ignor,
}