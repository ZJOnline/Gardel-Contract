using System.Collections.Generic;

public class AvatarFlash
{
    private bool _isActive { get; set; }
    private AvatarFlashWrap _curFlashWrap { get; set; }

    private List<AvatarFlashWrap> _flashWrapList = new List<AvatarFlashWrap>();

    public void OnReset()
    {
        if (!_isActive)
        {
            _isActive = true;
        }
    }

    public void OnUpdate(float deltaTime)
    {
        if (_isActive)
        {
            for (var i = _flashWrapList.Count - 1; i >= 0; i--)
            {
                var flashWrap = _flashWrapList[i];
                if (flashWrap.Update(deltaTime))
                {
                    RemoveFlashWrap(flashWrap);
                }
            }
        }
    }

    public void OnDispose()
    {
        if (_isActive)
        {
            _isActive = false;
            for (var i = 0; i < _flashWrapList.Count; i++)
            {
                var flashWrap = _flashWrapList[i];
                AvatarFlashManager.Dispose(flashWrap);
            }
            _flashWrapList.Clear();
            _curFlashWrap = null;
        }
    }

    public void StartFlash(AvatarModel avatarModel, int mainType, int type, float duration, bool autoClear, object data)
    {
        if (_isActive)
        {
            AvatarFlashWrap flashWrap = null;
            for (var i = 0; i < _flashWrapList.Count; i++)
            {
                flashWrap = _flashWrapList[i];
                if (flashWrap.MainType == mainType)
                {
                    if(flashWrap.FlashType == type)
                    {
                        flashWrap.Resume(avatarModel, duration, autoClear, data);
                        return;
                    }
                    else
                    {
                        RemoveFlashWrap(flashWrap);
                        break;
                    }
                }
            }

            flashWrap = NewFlash(avatarModel, mainType, type, duration, autoClear, data);
            AddFlashWrap(flashWrap);
        }
    }

    public void StopFlash(int mainType, int type)
    {
        if (_isActive)
        {
            var flashWrap = GetFlashWrap(mainType, type);
            RemoveFlashWrap(flashWrap);
        }
    }

    private void AddFlashWrap(AvatarFlashWrap flashWrap)
    {
        if (flashWrap == null)
            return;
        _flashWrapList.Add(flashWrap);
        RefreshCurFlashWrap();
    }

    private void RemoveFlashWrap(AvatarFlashWrap flashWrap)
    {
        if (flashWrap == null)
            return;
        _flashWrapList.Remove(flashWrap);
        AvatarFlashManager.Dispose(flashWrap);
        RefreshCurFlashWrap();
    }

    private void RefreshCurFlashWrap()
    {
        var oldCurFlashWrap = _curFlashWrap;
        int count = _flashWrapList.Count;
        if (count == 0)
        {
            _curFlashWrap = null;
        }
        else
        {
            if (count > 1)
            {
                _flashWrapList.Sort(AvatarFlashManager.SortFlashWrap);
            }
            _curFlashWrap = _flashWrapList[0];
            if(oldCurFlashWrap != null && _curFlashWrap != oldCurFlashWrap)
            {
                oldCurFlashWrap.IsEnable = false;
            }
            _curFlashWrap.IsEnable = true;
        }
    }

    private AvatarFlashWrap GetFlashWrap(int mainType, int type)
    {
        for (var i = 0; i < _flashWrapList.Count; i++)
        {
            var flashWrap = _flashWrapList[i];
            if (flashWrap.MainType == mainType && flashWrap.FlashType == type)
            {
                return flashWrap;
            }
        }
        return null;
    }

    private AvatarFlashWrap NewFlash(AvatarModel avatarModel, int mainType, int type, float duration, bool autoClear, object data)
    {
        var flashWrap = AvatarFlashManager.Get(mainType, type);
        if (flashWrap != null)
        {
            flashWrap.Awake(avatarModel, duration, autoClear, data);
        }
        return flashWrap;
    }

    public void ResumeCurFlash(AvatarModel avatarModel)
    {
        if (_isActive)
        {
            if (_curFlashWrap != null)
            {
                _curFlashWrap.Resume(avatarModel);
            }
        }
    }

    
}
