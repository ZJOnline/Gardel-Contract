using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;

namespace ETHotfix
{
    public interface ILaoHuJiEffectItem
    {
        void ChoesItem(bool isChoes);
    }
    /// <summary>
    /// 老虎机特效工具
    /// </summary>
    public static class LaoHuJiEffectUtils
    {
        static List<int> invertedIndexs = new List<int>();
        static List<int> positiveIndex = new List<int>();
        private static ILaoHuJiEffectItem curChoesItem;
        private static Tweener animationTweenr;
        public static bool IsPlayEnd
        {
            get
            {
                return animationTweenr == null ? true : animationTweenr.IsComplete();
            }
        }


        /// <summary>
        ///  播放老虎机特效
        /// </summary>
        /// <param name="endIndex">最后停下的数组索引</param>
        /// <param name="list">老虎机数组</param>
        /// <param name="onfinsh">动画播放完回调事件</param>
        /// <param name="duration">动画时间</param>
        /// <param name="randomMin">最小随机数</param>
        /// <param name="randomMax">最大随机数</param>
        /// <returns></returns>
        public static void PlayEffect<T>(int endIndex, List<T> list, System.Action<T> onfinsh, Action<T> choes, float duration = 2, int randomMin = 3, int randomMax = 6) where T : ILaoHuJiEffectItem
        {
            if (animationTweenr != null && !animationTweenr.IsComplete())
                animationTweenr.Complete(true);
            curChoesItem = null;
            PlayEffect(endIndex, UnityEngine.Random.Range(randomMin, randomMax), list.Count, duration, (i) =>
            {
                choes?.Invoke(list[i]);
                ChoesIt(i, list);
            }, (it) =>
            {
                ChoesIt(it, list);
                onfinsh?.Invoke(list[it]);
            });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T">ILaoHuJiEffectItem</typeparam>
        /// <param name="endIndex"></param>
        /// <param name="list"></param>
        /// <param name="onfinsh"></param>
        /// <param name="choes"></param>
        /// <param name="duration"></param>
        /// <param name="randomMin"></param>
        /// <param name="randomMax"></param>
        public static void RandomPlayEffect<T>(int endIndex, List<T> list, System.Action<T> onfinsh, Action<T> choes, float duration = 2, int randomMin = 3, int randomMax = 6) where T : ILaoHuJiEffectItem
        {
            if (animationTweenr != null && !animationTweenr.IsComplete())
                animationTweenr.Complete(true);
            curChoesItem = null;
            RandomPlayEffect(endIndex, UnityEngine.Random.Range(randomMin, randomMax), list.Count, duration, (i) =>
            {
                choes?.Invoke(list[i]);
                ChoesIt(i, list);
            }, (it) =>
            {
                ChoesIt(it, list);
                onfinsh?.Invoke(list[it]);
            });
        }
        private static void ChoesIt<T>(int index, List<T> list) where T : ILaoHuJiEffectItem
        {
            if (curChoesItem != null)
            {
                curChoesItem.ChoesItem(false);
            }
            curChoesItem = list[index];
            if (curChoesItem != null)
                curChoesItem.ChoesItem(true);
        }
        /// <summary>
        /// 顺序
        /// </summary>
        /// <param name="endIndex"></param>
        /// <param name="surplusCount"></param>
        /// <param name="listCount"></param>
        /// <param name="duration"></param>
        /// <param name="choesAction"></param>
        /// <param name="finshAction"></param>
        /// <param name="ease"></param>
        private static void PlayEffect(int endIndex, int surplusCount, int listCount, float duration, Action<int> choesAction, Action<int> finshAction, Ease ease = Ease.OutCubic)
        {
            invertedIndexs.Clear();
            positiveIndex.Clear();
            if (listCount == 0)
            {
                Debug.Log("使用错误listCount至少大于0");
                return;
            }
            else if (listCount == 1)
            {
                choesAction?.Invoke(endIndex);
                finshAction?.Invoke(endIndex);
                return;
            }
            int maxIndex = listCount - 1;
            //Debug.Log("maxIndex==>>" + maxIndex);
            for (int i = 0; i < listCount + surplusCount; i++)
            {
                int n = (endIndex + 1) - i;
                while (n <= 0)
                {
                    n += maxIndex + 1;
                }
                invertedIndexs.Add(n);
            }

            //string str = "positiveIndexs ==>";
            for (int i = invertedIndexs.Count - 1; i >= 0; i--)
            {
                positiveIndex.Add(invertedIndexs[i] - 1);
                //str += invertedIndexs[i] - 1 + ",";
            }
            //Debug.Log(str);
            //Debug.Log("positiveIndex===>>>" + invertedIndexs.Count);
            //Debug.Log("end index===>>>" + endIndex);
            //Debug.Log("positive Last One===>>>" + positiveIndex[invertedIndexs.Count - 1]);
            int currentIndex = -1;
            animationTweenr = DG.Tweening.DOTween.To(() => 0, (number) =>
            {
                if (currentIndex != number)
                {
                    //Debug.Log("choes positiveIndex[number]=>>" + positiveIndex[number]);
                    choesAction?.Invoke(positiveIndex[number]);
                }
                currentIndex = number;
                //Debug.Log("number=>>" + number);
            }, positiveIndex.Count - 1, duration);
            animationTweenr.SetEase(ease);
            animationTweenr.OnCompleteEx(() =>
            {
                finshAction?.Invoke(endIndex);
                animationTweenr = null;
                //Debug.Log("Complete*****endIndex*********"+endIndex);

            });
        }
        /// <summary>
        /// 关闭特效
        /// </summary>
        public static void StopEffect(bool withCallBack)
        {
            if (animationTweenr != null && !animationTweenr.IsComplete())
                animationTweenr.Complete(withCallBack);
        }
        /// <summary>
        /// 乱序
        /// </summary>
        /// <param name="endIndex"></param>
        /// <param name="surplusCount"></param>
        /// <param name="listCount"></param>
        /// <param name="duration"></param>
        /// <param name="choesAction"></param>
        /// <param name="finshAction"></param>
        /// <param name="ease"></param>
        private static void RandomPlayEffect(int endIndex, int surplusCount, int listCount, float duration, Action<int> choesAction, Action<int> finshAction, Ease ease = Ease.OutCubic)
        {
            positiveIndex.Clear();
            if (listCount == 0)
            {
                //Debug.Log("使用错误listCount至少大于0");
                return;
            }
            else if (listCount == 1)
            {
                choesAction?.Invoke(endIndex);
                finshAction?.Invoke(endIndex);
                return;
            }
            int maxIndex = listCount - 1;
            //Debug.Log("maxIndex==>>" + maxIndex);
            int currentIndex = 0;
            for (int i = 0; i < listCount + surplusCount; i++)
            {
                currentIndex = (currentIndex + UnityEngine.Random.Range(1, maxIndex)) % listCount;
                positiveIndex.Add(currentIndex);
            }
            positiveIndex.Add(endIndex);
            animationTweenr = DG.Tweening.DOTween.To(() => 0, (number) =>
            {
                //Debug.Log("choes positiveIndex[number]=>>" + positiveIndex[number]);
                choesAction?.Invoke(positiveIndex[number]);
            }, positiveIndex.Count - 1, duration);
            animationTweenr.SetEase(ease);
            animationTweenr.OnCompleteEx(() =>
            {
                finshAction?.Invoke(endIndex);
                animationTweenr = null;
                //Debug.Log("Complete*****endIndex*********"+endIndex);

            });
        }
    }

}