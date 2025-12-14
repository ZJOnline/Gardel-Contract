using System;
using System.Threading;
using UnityEngine;

namespace GPCommon
{
    public static class MainThreadSynchronizer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            UnitySynchronizationContext = SynchronizationContext.Current;
            UnityThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        public static int UnityThreadId { get; private set; }

        public static SynchronizationContext UnitySynchronizationContext { get; private set; }

        public static void Dispatch(Action action)
        {
            if (SynchronizationContext.Current == UnitySynchronizationContext)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                    return;
#endif
                action();
            }
            else
            {
                UnitySynchronizationContext.Post(d =>
                {
#if UNITY_EDITOR
                    if (!Application.isPlaying)
                        return;
#endif
                    action();
                }, null);
            }
        }
    }
}