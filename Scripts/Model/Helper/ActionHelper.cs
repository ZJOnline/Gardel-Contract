using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;

namespace ETModel
{
    public static class ActionHelper
    {
        private static Dictionary<Action<VideoPlayer>, VideoPlayer.EventHandler> _vpEventHandlerDic = new Dictionary<Action<VideoPlayer>, VideoPlayer.EventHandler>();
        public static void AddVideoStart(this VideoPlayer player, Action<VideoPlayer> action)
        {
            VideoPlayer.EventHandler handler = RegVpEventHandler(action);
            if (handler != null)
            {
                player.started += handler;
            }
        }

        public static void RemoveVideoStart(this VideoPlayer player, Action<VideoPlayer> action)
        {
            VideoPlayer.EventHandler handler = UnRegVpEventHandler(action);
            if (handler != null)
            {
                player.started -= handler;
            }
        }

        public static void AddVideoEnd(this VideoPlayer player, Action<VideoPlayer> action)
        {
            VideoPlayer.EventHandler handler = RegVpEventHandler(action);
            if (handler != null)
            {
                player.loopPointReached += (s) => action?.Invoke(s);
            }
        }

        public static void RemoveVideoEnd(this VideoPlayer player, Action<VideoPlayer> action)
        {
            VideoPlayer.EventHandler handler = UnRegVpEventHandler(action);
            if (handler != null)
            {
                player.loopPointReached -= (s) => action?.Invoke(s);
            }
        }

        public static void AddPrepareCompleted(this VideoPlayer player, Action<VideoPlayer> action)
        {
            VideoPlayer.EventHandler handler = RegVpEventHandler(action);
            if (handler != null)
            {
                player.prepareCompleted += (s) => action?.Invoke(s);
            }
        }

        public static void RemovePrepareCompleted(this VideoPlayer player, Action<VideoPlayer> action)
        {
            VideoPlayer.EventHandler handler = UnRegVpEventHandler(action);
            if (handler != null)
            {
                player.prepareCompleted -= (s) => action?.Invoke(s);
            }
        }

        private static VideoPlayer.EventHandler RegVpEventHandler(Action<VideoPlayer> action)
        {
            if (_vpEventHandlerDic.TryGetValue(action, out VideoPlayer.EventHandler handler))
            {
                Log.Error("VideoPlayer EventHandler 重复注册");
                return null;
            }
            else
            {
                handler = delegate (VideoPlayer s) { action?.Invoke(s); };
                _vpEventHandlerDic.Add(action, handler);
                return handler;
            }
        }

        private static VideoPlayer.EventHandler UnRegVpEventHandler(Action<VideoPlayer> action)
        {
            if (_vpEventHandlerDic.TryGetValue(action, out VideoPlayer.EventHandler handler))
            {
                _vpEventHandlerDic.Remove(action);
                return handler;
            }
            return null;
        }

        public static void AddPlayed(this PlayableDirector director, Action<PlayableDirector> action)
        {
            director.played += action;
        }
        public static void AddPaused(this PlayableDirector director, Action<PlayableDirector> action)
        {
            director.paused += action;
        }
        public static void RemovePlayed(this PlayableDirector director, Action<PlayableDirector> action)
        {
            director.played -= action;
        }
        public static void RemovePaused(this PlayableDirector director, Action<PlayableDirector> action)
        {
            director.paused -= action;
        }

        public static void Add(this Button.ButtonClickedEvent buttonClickedEvent, Action action)
        {
            buttonClickedEvent.AddListener(() => { action.Invoke(); });
        }
        /// <summary>
        /// 添加按钮事件,支持透传参数
        /// </summary>
        /// <param name="action">按钮回调</param>
        /// <param name="args">透传参数</param>
        public static void Add(this Button.ButtonClickedEvent buttonClickedEvent, Action<object[]> action, params object[] args)
        {
            buttonClickedEvent.AddListener(() => { action.Invoke(args); });
        }

        /// <summary>
        /// 添加一个一次性触发的委托,执行一次后移除
        /// </summary>
        /// <param name="buttonClickedEvent"></param>
        /// <param name="action"></param>
        public static void AddOnce(this Button.ButtonClickedEvent buttonClickedEvent, Action action)
        {
            UnityAction uAction = null;
            uAction = () =>
            {
                action.Invoke();
                buttonClickedEvent.RemoveListener(uAction);
            };
            buttonClickedEvent.AddListener(uAction);
        }

        public static void Add(this Toggle.ToggleEvent toggle, Action<bool> action)
        {
            toggle.AddListener((isOn) => { action(isOn); });
        }

        public static void Add(this InputField.OnChangeEvent inputOnChangeEvent, Action<string> action)
        {
            inputOnChangeEvent.AddListener((text) => { action(text); });
        }

        public static void Add(this Dropdown.DropdownEvent dropdownEvent, Action<int> action)
        {
            dropdownEvent.AddListener((index) => { action(index); });
        }

        public static void OnCompleteEx(this Tween tween, Action action)
        {
            tween.OnComplete(() => { action(); });
        }
        public static void OnCompleteEx(this Tweener tween, Action action)
        {
            tween.OnComplete(() => { action(); });
        }
        public static void OnCompleteEx(this Sequence tween, Action action)
        {
            tween.OnComplete(() => { action(); });
        }
        public static Tweener OnStepCompleteEx(this Tweener tweener, Action action)
        {
            return tweener.OnStepComplete(() => action.Invoke());
        }

        public static EventTrigger.Entry AddListener(this MonoBehaviour uiObject, EventTriggerType eventType, Action<BaseEventData> callBack)
        {
            var eventTrigger = uiObject.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null)
                eventTrigger = uiObject.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry entry = new EventTrigger.Entry()
            {
                eventID = eventType
            };
            entry.callback.AddListener(new UnityAction<BaseEventData>(callBack));
            eventTrigger.triggers.Add(entry);

            return entry;
        }

        public static void RemoveUIListener(this MonoBehaviour uiObject,EventTrigger.Entry entry)
        {
            var eventTrigger = uiObject.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null) return;

            eventTrigger.triggers.Remove(entry);
        }

        public static void RemoveListener(this MonoBehaviour uiObject, EventTrigger.Entry entity)
        {
            var eventTrigger = uiObject.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger != null)
            {
                eventTrigger.triggers.Remove(entity);
            }
        }

        public static void RemoveAllListener(this UIBehaviour uiObject)
        {
            var eventTrigger = uiObject.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger != null)
            {
                eventTrigger.triggers.Clear();
            }
        }
    }
}