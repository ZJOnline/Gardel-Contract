using System;
using UnityEngine;

public abstract class AvatarFlashWrap
{
    private bool _isEnable;
    protected bool IsActive { get; private set; }
    protected bool AutoClear { get; private set; }
    protected float Time { get; private set; }
    protected float Tick { get; private set; }
    protected AvatarModel AvatarModel { get; private set; }
    public int MainType { get; set; }
    public int FlashType { get; set; }

    protected abstract void ClearMat();
    protected abstract void OnResume(object data);
    protected abstract void OnUpdate(float deltaTime);

    private object _data;


    public bool IsEnable
    {
        get
        {
            return _isEnable;
        }
        set
        {
            if (_isEnable != value)
            {
                _isEnable = value;
                if (_isEnable)
                {
                    OnEnable();
                }
                else
                {
                    OnDisable();
                }
            }
        }
    }

    public void Awake(AvatarModel avatarModel, float duration, bool autoClear, object data)
    {
        if (!IsActive)
        {
            IsActive = true;
            AvatarModel = avatarModel;
            Tick = Time = duration;
            AutoClear = autoClear;
            _data = data;
        }
    }

    private void OnEnable()
    {
        Resume(AvatarModel);
    }

    private void OnDisable()
    {
        ClearMat();
    }

    public void Resume(AvatarModel avatarModel)
    {
        if (IsActive)
        {
            SetAvatarModel(avatarModel);
            if (IsEnable)
            {
                OnResume(_data);
            }
        }
    }

    public void Resume(AvatarModel avatarModel, float duration, bool autoClear, object data)
    {
        if (IsActive)
        {
            SetAvatarModel(avatarModel);
            AutoClear = autoClear;
            Tick = Time = duration;
            _data = data;
            if (IsEnable)
            {
                OnResume(_data);
            }
        }
    }

    private void SetAvatarModel(AvatarModel avatarModel)
    {
        if (AvatarModel != avatarModel)
        {
            ClearMat();
            AvatarModel = avatarModel;
        }
    }

    public bool Update(float deltaTime)
    {
        if (IsActive)
        {
            if (Tick > 0)
            {
                Tick -= deltaTime;
                if (Tick < 0)
                {
                    Tick = 0;
                }
                OnUpdate(deltaTime);
            }
            if (Tick <= 0 && AutoClear)
            {
                Dispose();
                return true;
            }
        }
        return false;
    }
    public void Dispose()
    {
        if (IsActive)
        {
            IsActive = false;
            IsEnable = false;
            AvatarModel = null;
        }
    }
}


public class AvatarFlash_Buff : AvatarFlashWrap
{
    protected override void OnResume(object data)
    {
        Material replace = new Material(ShaderManager.Instance.Find(ShaderManager.SHADER_SKELETON_TINT));
        Texture texture = AvatarModel.OriginalMat.mainTexture;
        replace.mainTexture = texture;
        replace.SetColor(ShaderManager.Instance.SHADER_PROPERTY_ID_COLOR, AvatarFlashManager.GetFlashColor(FlashType));
        AvatarModel.SkeletonAnimation.CustomMaterialOverride[AvatarModel.OriginalMat] = replace;
    }

    protected override void OnUpdate(float deltaTime)
    {

    }

    protected override void ClearMat()
    {
        if (AvatarModel != null && AvatarModel.SkeletonAnimation != null)
        {
            AvatarModel.SkeletonAnimation.CustomMaterialOverride.Clear();
        }
    }
}


public class AvatarFlash_Petrify : AvatarFlashWrap
{
    protected override void OnResume(object data)
    {
        Material replace = new Material(ShaderManager.Instance.Find(ShaderManager.SHADER_SKELETON_GRAYSCALE));
        Texture texture = AvatarModel.OriginalMat.mainTexture;
        replace.mainTexture = texture;
        AvatarModel.SkeletonAnimation.CustomMaterialOverride[AvatarModel.OriginalMat] = replace;
    }

    protected override void OnUpdate(float deltaTime)
    {
    }

    protected override void ClearMat()
    {
        if (AvatarModel != null && AvatarModel.SkeletonAnimation != null)
        {
            AvatarModel.SkeletonAnimation.CustomMaterialOverride.Clear();
        }
    }
}

public class AvatarFlash_FadeOut : AvatarFlashWrap
{
    protected override void OnResume(object data)
    {

    }

    protected override void ClearMat()
    {
        if (AvatarModel != null && AvatarModel.SkeletonAnimation != null)
        {
            AvatarModel.SkeletonAnimation.Skeleton.A = 1;
        }
    }

    protected override void OnUpdate(float deltaTime)
    {
        if (AvatarModel != null && AvatarModel.SkeletonAnimation != null)
        {
            AvatarModel.SkeletonAnimation.Skeleton.A = Tick / Time;
        }
    }
}


public class AvatarFlash_BrightZ : AvatarFlashWrap
{
    protected async override void OnResume(object data)
    {
        try
        {
            await new WaitUntil(() => AvatarModel == null || AvatarModel.OriginalMat != null);

            if (AvatarModel == null) return;

            Material replace = new Material(ShaderManager.Instance.Find(ShaderManager.SHADER_SKELETON));
            Texture texture = AvatarModel.OriginalMat.mainTexture;
            replace.mainTexture = texture;
            replace.EnableKeyword(ShaderManager.SHADER_KEYWORD_BRIGHTZ_ON);
            replace.SetFloat(ShaderManager.Instance.SHADER_PROPERTY_ID_BRIGHTZ, (float)data);
            replace.SetInt(ShaderManager.Instance.SHADER_PROPERTY_ID_BRIGHTZ_ON, 1);
            AvatarModel.SkeletonAnimation.CustomMaterialOverride[AvatarModel.OriginalMat] = replace;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    protected override void ClearMat()
    {
        if (AvatarModel != null && AvatarModel.SkeletonAnimation != null)
        {
            AvatarModel.SkeletonAnimation.CustomMaterialOverride.Clear();
        }
    }

    protected override void OnUpdate(float deltaTime)
    {
    }
}