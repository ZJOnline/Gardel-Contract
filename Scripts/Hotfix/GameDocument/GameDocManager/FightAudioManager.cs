using ETHotfix;
using ETModel;
using System.Collections.Generic;
using UnityEngine;

public class FightAudioManager : GameDocManagerBase
{
    private ITimeSpace _timeSpace;
    private List<AudioSource> _skillAudioList = new List<AudioSource>();

    protected override void OnInit()
    {
        base.OnInit();
        EventManager.Regist(ETModel.EventId.PlayBgm, OnPlayBgm);
        EventManager.Regist(ETModel.EventId.PauseBgm, OnPauseBgm);
        EventManager.Regist(ETModel.EventId.PlaySound, OnPlaySound);
    }

    public override void Reset()
    {
        Clear();
    }

    public void SetTimeSpace(ITimeSpace timeSpace)
    {
        ClearTimeSpace();
        _timeSpace = timeSpace;
        _timeSpace.TimeScaleChange += OnTimeScaleChange;
    }

    private void ClearTimeSpace()
    {
        if (_timeSpace != null)
        {
            _timeSpace.TimeScaleChange -= OnTimeScaleChange;
            _timeSpace = null;
        }
    }

    private void ClearSkillAudio()
    {
        foreach (var audio in _skillAudioList)
        {
            if(audio != null)
            {
                audio.pitch = 1;
            }
        }
        _skillAudioList.Clear();
    }

    public void Clear()
    {
        ClearTimeSpace();
        ClearSkillAudio();
    }

    private void OnTimeScaleChange(float newScale, float oldScale)
    {
        foreach (var audio in _skillAudioList)
        {
            if(audio != null)
            {
                audio.pitch = newScale;
            }
        }
    }

    private void OnPlayBgm(object audioId)
    {
        AudioManager.PlayBGM((int)audioId);
    }

    private void OnPauseBgm()
    {
        AudioManager.PauseBGM();
    }

    private void OnPlaySound(object id, object isSkillAudio)
    {
        int audioId = (int)id;
        bool isSkill = (bool)isSkillAudio;
        if (audioId > 0)
        {
            AudioSource audio = AudioManager.PlaySound(audioId);
            if (audio == null)
                return;
            if (isSkill)
            {
                if (!_skillAudioList.Contains(audio))
                {
                    _skillAudioList.Add(audio);
                }
                audio.pitch = _timeSpace.TimeScale;
            }
            else
            {
                audio.pitch = 1;
            }
        }
    }
}
