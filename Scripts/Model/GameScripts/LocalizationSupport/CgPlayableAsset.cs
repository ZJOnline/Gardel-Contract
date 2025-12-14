using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

[System.Serializable]
public class CgPlayableAsset : PlayableAsset
{
    public System.Action<double> PlayEndAction;
    public System.Action AllPlayEnd;
    public bool isAllEnd;
    // Factory method that generates a playable based on this asset
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        var playable = ScriptPlayable<CgPlayableBehaviour>.Create(graph);
        playable.GetBehaviour().isAllEnd = isAllEnd;
        if (isAllEnd)
        {
            playable.GetBehaviour().AllPlayEndAction = () => AllPlayEnd?.Invoke();
        }
        else
        {
            playable.GetBehaviour().PlayEndAction = () => PlayEndAction?.Invoke(duration);
        }
        return playable;
    }
}
