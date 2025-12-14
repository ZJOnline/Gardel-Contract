using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Linq;
using ETModel;

namespace ETHotfix
{
    /// <summary>
    /// 文本上漂特效
    /// </summary>
    public static class FlyTextUtils
    {
        static readonly List<float> upParameters = new List<float> { 50f, 0.5f, 0.1f, 0.5f, 0.2f };
        static Dictionary<GameObject, FlyTextPool> flyTextFactorys = new Dictionary<GameObject, FlyTextPool>();
        public static void StartFly(GameObject obj, string contetn, List<float> parameters=null)
        {
            if (parameters==null)
            {
                parameters = upParameters;
            }
            //Debug.Log(obj.name);
            StartFly(obj, (it) => it.SetText(contetn), parameters);
        }
        public static void StartFly(GameObject obj, Action<GameObject> setAction, List<float> parameters)
        {
            FlyTextPool flyTextFactory = null;
            if (flyTextFactorys.ContainsKey(obj))
            {
                flyTextFactory = flyTextFactorys[obj];
            }
            else
            {
                flyTextFactory = new FlyTextPool();
                flyTextFactorys.Add(obj, flyTextFactory);
            }
            flyTextFactory.StartFly(obj, parameters, setAction);
        }
        public static void Dispose(GameObject gameObject)
        {
            if (flyTextFactorys.ContainsKey(gameObject))
            {
                flyTextFactorys[gameObject].Dispose();
                flyTextFactorys.Remove(gameObject);
            }
        }
        public static void Stop(GameObject gameObject)
        {
            if (flyTextFactorys.ContainsKey(gameObject))
            {
                flyTextFactorys[gameObject].Stop();
            }
        }



        public class FlyTextPool
        {
            public List<FlyTextItem> activePool = new List<FlyTextItem>();
            public List<FlyTextItem> inActivePool = new List<FlyTextItem>();
            public bool isStop = false;
            public void StartFly(GameObject obj, List<float> parameters, System.Action<GameObject> setContent)
            {
                isStop = false;
                FlyTextItem item = null;
                if (inActivePool.Count > 0)
                {
                    item = inActivePool.First();
                    inActivePool.Remove(item);
                }
                else
                {
                    item = new FlyTextItem(obj, parameters);
                }
                activePool.Add(item);
                item.StartFly(setContent, OnFlyFinsh);
            }
            public void OnFlyFinsh(FlyTextItem it)
            {
                if (isStop)
                    return;
                activePool.Remove(it);
                inActivePool.Add(it);
            }
            public void Dispose()
            {
                isStop = true;
                foreach (var it in activePool)
                    it.Dispose();
                foreach (var it in inActivePool)
                    it.Dispose();
                activePool.Clear();
                inActivePool.Clear();
            }
            public void Stop()
            {
                isStop = true;
                foreach (var it in activePool)
                    it.Stop();
                foreach (var it in inActivePool)
                    it.Stop();
                inActivePool.AddRange(activePool);
                activePool.Clear();
            }
        }

        public class FlyTextItem
        {
            public GameObject gameObject;

            float moveDistance = 50f;
            float moveDuration = 0.5f;
            float showDuration = 0.1f;
            float hideDuration = 0.5f;
            float fadeDelay = 0.2f;
            Sequence CachelvlUpTeen;
            public Action<FlyTextItem> Onfinsh;
            System.Action<GameObject> SetContent;
            public bool isBreak = false;
            private CanvasGroup canvasGroup;
            public FlyTextItem(GameObject origin, List<float> parameters)
            {

                moveDistance = parameters[0];
                moveDuration = parameters[1];
                showDuration = parameters[2];
                hideDuration = parameters[3];
                fadeDelay = parameters[4];

                gameObject = GameObject.Instantiate(origin, origin.transform.position, origin.transform.rotation, origin.transform.parent);
                canvasGroup = gameObject.GetComponent<CanvasGroup>();
            }

            public void StartFly(System.Action<GameObject> setContent, Action<FlyTextItem> onfish)
            {
                SetContent = setContent;
                Onfinsh = onfish;
                DoLeveUpEffect();
            }
            void DoLeveUpEffect()
            {
                isBreak = false;
                if (CachelvlUpTeen != null)
                {
                    CachelvlUpTeen.Restart();
                    SetContent?.Invoke(gameObject);
                }
                else
                {
                    //Debug.Log("Sequence");
                    float endPos = gameObject.transform.localPosition.y + moveDistance;
                    Sequence mySequence = DOTween.Sequence();
                    mySequence.target = gameObject.transform.position.y;
                    mySequence.Append(canvasGroup.DOFade(1, showDuration).SetEase(Ease.OutQuad))              //显示 alpha 0->1
                        .AppendInterval(fadeDelay)                                                     //延时
                        .Append(canvasGroup.DOFade(0, hideDuration).SetEase(Ease.InOutQuad))                  //隐藏 alpha 1->0
                        .Join(gameObject.transform.DOLocalMoveY(endPos, moveDuration).SetEase(Ease.OutQuad)) //隐藏的时候同时移动
                        .OnCompleteEx(() =>
                        {
                            gameObject.transform.SetPosY((float)mySequence.target);                          //完成时目标复位
                            if (!isBreak)
                                Onfinsh?.Invoke(this);
                        });

                    mySequence.SetAutoKill(false);
                    CachelvlUpTeen = mySequence;
                    SetContent?.Invoke(gameObject);
                }
            }
            public void Dispose()
            {
                if (CachelvlUpTeen != null)
                {
                    CachelvlUpTeen.Kill(true);
                    CachelvlUpTeen = null;
                    isBreak = true;
                }
            }
            public void Stop()
            {
                if (CachelvlUpTeen != null)
                {
                    CachelvlUpTeen.Kill(true);
                    CachelvlUpTeen = null;
                    isBreak = true;
                }
            }
        }
    }
}