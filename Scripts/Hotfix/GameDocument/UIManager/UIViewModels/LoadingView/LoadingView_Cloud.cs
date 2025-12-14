using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections;
using UnityEditor.Graphs;

namespace ETHotfix
{
    public class LoadingView_Cloud : UIControllerBase, IUIUpdator, LoadingView.ILoadingStyle
    {
        [UIFieldInit("Animation")]
        public Animation AnimationSet;

        public LoadingView.EnumStyleState StyleState { get; private set; }


        public void OnUpdate()
        {
            var rect = (gameObject.transform as RectTransform).rect;

            AnimationSet.transform.localScale = new Vector3(rect.width / 1280f, rect.height / 720f, 1);
        }

        public IEnumerator StartAnimation(LoadingView.ViewSubStyle subStyle)
        {
            StyleState = LoadingView.EnumStyleState.Starting;

            AnimationSet.Rewind();
            AnimationSet.Play("ui_scene_dituqiehuan_01");

            yield return new WaitUntil(() => !AnimationSet.isPlaying);

            StyleState = LoadingView.EnumStyleState.Idle;
        }

        public IEnumerator EndAnimation()
        {
            StyleState = LoadingView.EnumStyleState.Ending;

            AnimationSet.Rewind();
            AnimationSet.Play("ui_scene_dituqiehuan_02");
            yield return new WaitUntil(() => !AnimationSet.isPlaying);
            StyleState = LoadingView.EnumStyleState.End;
        }
    }
}
